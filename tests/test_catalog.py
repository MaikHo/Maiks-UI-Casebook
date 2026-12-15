from hashlib import sha256
import json
from pathlib import Path
import subprocess
import sys
from tempfile import TemporaryDirectory
import unittest

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "site"))
import build
from catalog_export import catalog_fields, render_catalog


class CatalogTests(unittest.TestCase):
    def setUp(self):
        temp = TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.out = Path(temp.name) / "dist"
        self.revision = "a" * 40
        build.build(self.out, revision=self.revision)
        self.catalog = self.out / "catalog/index-v1.json"

    def run_search(self, *args):
        return subprocess.run([sys.executable, str(ROOT / "catalog/search.py"), "--catalog", str(self.catalog), *args],
                              encoding="utf-8", capture_output=True, check=True).stdout

    def test_artifact_has_every_language_path_source_digest_and_pinned_link(self):
        rows = json.loads(self.catalog.read_text(encoding="utf-8"))
        schema = json.loads((ROOT / "catalog/entry-v1.schema.json").read_text(encoding="utf-8"))
        expected = sorted(f.stem for f in (ROOT / "catalog/articles").glob("*.json"))
        self.assertEqual([e["id"] for e in rows], expected)
        for e in rows:
            self.assertRegex(e["id"], schema["properties"]["id"]["pattern"])
            for lang in ("de", "en"):
                t = e["translations"][lang]
                self.assertTrue(t["publicPath"].startswith(lang + "/"))
                self.assertTrue((self.out / t["publicPath"] / "index.html").is_file())
                self.assertEqual(t["sourceSha256"], sha256((ROOT / t["path"]).read_bytes()).hexdigest())
                self.assertEqual(t["sourceUrl"], f"{build.REPO}/blob/{self.revision}/{t['path']}")
            self.assertTrue(all((ROOT / f).is_file() for f in e["files"]))

    def test_search_filters_intersect_and_text_uses_active_language(self):
        args = ("--kind", "control-reference", "--base", "contentcontrol", "--namespace", "Avalonia.Controls",
                "--avalonia", "12.2.1", "--dotnet", "10.0", "--license", "MIT", "--verification", "test-verified")
        rows = json.loads(self.run_search("SaveCommand", *args, "--format", "json"))
        self.assertEqual([e["id"] for e in rows], ["button"])
        self.assertIn("de/controls/button/", self.run_search("--id", "button", "--lang", "de"))
        self.assertEqual(self.run_search("--base", "unknown", "--format", "json").strip(), "[]")
        self.assertEqual(self.run_search("erwartetes nicht vorhandenes Ergebnis", "--lang", "de").strip(), "Keine Treffer.")

    def test_documented_work_queue_search_reads_only_one_article_and_three_code_files(self):
        filters = ("--id", "work-queue", "--kind", "snippet", "--avalonia", "12.2.1",
                   "--dotnet", "10.0", "--verification", "test-verified", "--format", "json")
        for lang in ("en", "de"):
            with self.subTest(language=lang):
                hits = json.loads(self.run_search(*filters, "--lang", lang, "--license", "MIT"))
                self.assertEqual(len(hits), 1)
                hit = hits[0]
                self.assertEqual(hit["translations"][lang]["path"], f"docs/{lang}/articles/work-queue.md")
                self.assertEqual(hit["files"], ["examples/control-basics/WorkQueueViewModel.cs",
                                                "examples/control-basics/WorkQueueView.axaml.cs",
                                                "examples/control-basics/WorkQueueView.axaml"])
                self.assertEqual(hit["verification"]["status"], "test-verified")
                self.assertTrue(hit["verification"]["evidence"])
                self.assertEqual(json.loads(self.run_search(*filters, "--lang", lang,
                                                            "--license", "Apache-2.0")), [])

    def test_dialog_edit_retains_historical_headless_evidence(self):
        rows = json.loads(self.catalog.read_text(encoding="utf-8"))
        dialog = next(row for row in rows if row["id"] == "dialog-edit")
        self.assertEqual(dialog["verification"], {
            "status": "test-verified",
            "evidence": [
                "https://github.com/MaikHo/Maiks-UI-Casebook/issues/145#issuecomment-7678684429",
                "https://github.com/MaikHo/Maiks-UI-Casebook/actions/runs/49146744621",
            ],
        })
        for lang in ("de", "en"):
            with self.subTest(language=lang):
                self.assertEqual(dialog["translations"][lang]["publicPath"],
                                 f"{lang}/examples/dialog-edit/")

    def test_slider_progressbar_and_radio_button_keep_historical_headless_evidence(self):
        rows = json.loads(self.catalog.read_text(encoding="utf-8"))
        expected = {
            "slider": [
                "https://github.com/MaikHo/Maiks-UI-Casebook/issues/67#issuecomment-7605013539",
                "https://github.com/MaikHo/Maiks-UI-Casebook/actions/runs/48674815048",
            ],
            "progressbar": [
                "https://github.com/MaikHo/Maiks-UI-Casebook/issues/72#issuecomment-7607373054",
                "https://github.com/MaikHo/Maiks-UI-Casebook/actions/runs/48692182770",
            ],
            "radio-button": [
                "https://github.com/MaikHo/Maiks-UI-Casebook/issues/76#issuecomment-7613025178",
                "https://github.com/MaikHo/Maiks-UI-Casebook/actions/runs/48730255931",
            ],
        }
        for control, evidence in expected.items():
            with self.subTest(control=control):
                row = next(item for item in rows if item["id"] == control)
                self.assertEqual(row["verification"], {"status": "test-verified", "evidence": evidence})
                for lang in ("de", "en"):
                    self.assertEqual(row["translations"][lang]["publicPath"], f"{lang}/controls/{control}/")

    def test_display_name_validation_links_to_the_historical_headless_run(self):
        rows = json.loads(self.catalog.read_text(encoding="utf-8"))
        example = next(row for row in rows if row["id"] == "display-name-validation")
        self.assertEqual(example["verification"], {
            "status": "test-verified",
            "evidence": [
                "https://github.com/MaikHo/Maiks-UI-Casebook/issues/66",
                "https://github.com/MaikHo/Maiks-UI-Casebook/pull/68",
                "https://github.com/MaikHo/Maiks-UI-Casebook/actions/runs/48667619624",
            ],
        })
        for lang in ("de", "en"):
            with self.subTest(language=lang):
                target = f"{lang}/examples/display-name-validation/"
                self.assertEqual(example["translations"][lang]["publicPath"], target)
                self.assertTrue((self.out / target / "index.html").is_file())

    def test_async_preview_and_profile_selection_link_historical_headless_runs(self):
        rows = json.loads(self.catalog.read_text(encoding="utf-8"))
        expected = {
            "async-preview": [
                "https://github.com/MaikHo/Maiks-UI-Casebook/issues/70",
                "https://github.com/MaikHo/Maiks-UI-Casebook/pull/71",
                "https://github.com/MaikHo/Maiks-UI-Casebook/actions/runs/48680884567",
            ],
            "profile-selection": [
                "https://github.com/MaikHo/Maiks-UI-Casebook/issues/50",
                "https://github.com/MaikHo/Maiks-UI-Casebook/pull/51",
                "https://github.com/MaikHo/Maiks-UI-Casebook/actions/runs/48593509994",
            ],
        }
        for example, evidence in expected.items():
            row = next(item for item in rows if item["id"] == example)
            with self.subTest(example=example):
                self.assertEqual(row["verification"], {"status": "test-verified", "evidence": evidence})
                for lang in ("de", "en"):
                    target = f"{lang}/examples/{example}/"
                    self.assertEqual(row["translations"][lang]["publicPath"], target)
                    self.assertTrue((self.out / target / "index.html").is_file())

    def test_text_box_links_historical_headless_run(self):
        rows = json.loads(self.catalog.read_text(encoding="utf-8"))
        text_box = next(row for row in rows if row["id"] == "text-box")
        self.assertEqual(text_box["verification"], {
            "status": "test-verified",
            "evidence": [
                "https://github.com/MaikHo/Maiks-UI-Casebook/issues/120",
                "https://github.com/MaikHo/Maiks-UI-Casebook/pull/121",
                "https://github.com/MaikHo/Maiks-UI-Casebook/actions/runs/49057662234",
            ],
        })
        inventory = json.loads((self.out / "catalog/controls-12.2.1.json").read_text(encoding="utf-8"))
        inventory_row = next(row for row in inventory["types"] if row["name"] == "TextBox")
        self.assertEqual(inventory_row["status"], "tested")
        for lang in ("de", "en"):
            with self.subTest(language=lang):
                target = f"{lang}/controls/text-box/"
                self.assertEqual(text_box["translations"][lang]["publicPath"], target)
                self.assertTrue((self.out / target / "index.html").is_file())

    def test_row_action_retains_historical_headless_evidence(self):
        rows = json.loads(self.catalog.read_text(encoding="utf-8"))
        row_action = next(row for row in rows if row["id"] == "row-action")
        self.assertEqual(row_action["verification"], {
            "status": "test-verified",
            "evidence": [
                "https://github.com/MaikHo/Maiks-UI-Casebook/issues/178#issuecomment-7704927498",
                "https://github.com/MaikHo/Maiks-UI-Casebook/actions/runs/49320663391",
            ],
        })
        for lang in ("de", "en"):
            with self.subTest(language=lang):
                target = f"{lang}/examples/row-action/"
                self.assertEqual(row_action["translations"][lang]["publicPath"], target)
                self.assertTrue((self.out / target / "index.html").is_file())

    def test_unknown_revision_and_unproven_status_are_rejected(self):
        with self.assertRaisesRegex(ValueError, "full lowercase"):
            render_catalog(build.CATALOGS, ROOT, build.REPO, "main")
        row = json.loads((ROOT / "catalog/articles/button.json").read_text(encoding="utf-8"))
        row["catalog"]["verification"]["evidence"] = []
        with self.assertRaisesRegex(ValueError, "missing evidence"):
            catalog_fields(row)

    def test_missing_catalog_reports_clear_error(self):
        self.catalog.unlink()
        with self.assertRaises(subprocess.CalledProcessError) as error:
            self.run_search("--id", "button")
        self.assertEqual(error.exception.returncode, 2)
        self.assertIn("index-v1.json", error.exception.stderr)
