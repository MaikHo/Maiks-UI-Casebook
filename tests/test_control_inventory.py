import json
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "site"))
import build
from control_inventory import EXPORT, INPUT, VERSION, read_inventory


class InventoryTests(unittest.TestCase):
    def test_inventory_matches_curated_selection_and_keeps_real_test_boundaries(self):
        with TemporaryDirectory() as temp:
            out = Path(temp) / "build"
            build.build(out)
            static = json.loads((ROOT / INPUT).read_text(encoding="utf-8"))
            curated = json.loads((ROOT / "inventory" / f"selection-{VERSION}.json").read_text(encoding="utf-8"))
            published = json.loads((out / "catalog" / EXPORT).read_text(encoding="utf-8"))
            types = {x["name"]: x for x in published["types"]}
            self.assertEqual(len(types), len(published["types"]))
            self.assertEqual(types.keys(), {name for names in curated.values() for name in names})
            for row in static["types"]:
                actual = types[row["name"]]
                self.assertEqual(row, {k: actual[k] for k in row})
                self.assertTrue(actual["sourceUrl"].endswith(f'{row["sourcePath"]}#L{row["declarationLine"]}'))
                self.assertIn(static["sourceCommit"], actual["sourceUrl"])
                if actual["status"] == "inventoried":
                    self.assertNotIn("articles", actual)
                    self.assertNotIn("evidence", actual)
                else:
                    for path in actual["articles"].values():
                        self.assertTrue((out / path / "index.html").is_file())
            self.assertEqual(types["Button"]["status"], "tested")
            self.assertTrue(types["Button"]["evidence"])
            for name, issue, run in (
                ("Calendar", 101, 48945619832),
                ("DatePicker", 81, 48766192114),
                ("Expander", 79, 48747104579),
                ("CheckBox", 74, 48707693494),
                ("Label", 118, 49047010330),
                ("TimePicker", 83, 48780024169),
                ("TabControl", 87, 48822085498),
                ("TreeView", 89, 48844593081),
                ("RepeatButton", 103, 48959131710),
                ("NumericUpDown", 171, 49294113876),
                ("TableView", 176, 49311961583),
            ):
                self.assertEqual(types[name]["status"], "tested")
                self.assertIn("articles", types[name])
                evidence = types[name]["evidence"]
                self.assertTrue(any(f"/issues/{issue}#issuecomment-" in link for link in evidence))
                self.assertTrue(any(link.endswith(f"/actions/runs/{run}") for link in evidence))
            self.assertEqual(types["HyperlinkButton"]["baseType"], "Button")
            self.assertEqual(types["HyperlinkButton"]["status"], "tested")
            self.assertTrue(any("/issues/360#issuecomment-" in link
                                for link in types["HyperlinkButton"]["evidence"]))
            self.assertEqual(types["CalendarDatePicker"]["baseType"], "TemplatedControl")
            self.assertEqual(types["CalendarDatePicker"]["status"], "tested")
            self.assertTrue(any("/issues/390#issuecomment-" in link
                                for link in types["CalendarDatePicker"]["evidence"]))
            self.assertEqual(types["ToggleSplitButton"]["baseType"], "SplitButton")
            self.assertEqual(types["ToggleSplitButton"]["status"], "tested")
            self.assertTrue(any("/issues/402#issuecomment-" in link
                                for link in types["ToggleSplitButton"]["evidence"]))
            self.assertEqual(types["TableView"]["baseType"], "ListBox")
            self.assertNotIn("DataGrid", types)
            self.assertNotIn("TreeDataGrid", types)
            for lang, other in (("en", "de"), ("de", "en")):
                html = (out / lang / "inventory/index.html").read_text(encoding="utf-8")
                self.assertIn(f'../../{other}/inventory/?v=', html)
                self.assertIn(f'../../catalog/{EXPORT}', html)
                for name in types:
                    self.assertEqual(html.count(f"<code>{name}</code></th>") +
                                     html.count(f"<code>{name}</code> <small>"), 1)

    def test_documented_control_without_evidence_is_not_tested(self):
        entry = json.loads((ROOT / "catalog/articles/calendar.json").read_text(encoding="utf-8"))
        entry["catalog"]["verification"] = {"status": "documented", "evidence": []}
        inventory = read_inventory(ROOT, {"en": {"entries": [entry]}})
        calendar = next(row for row in inventory["types"] if row["name"] == "Calendar")
        self.assertEqual(calendar["status"], "documented")
        self.assertIn("articles", calendar)
        self.assertNotIn("evidence", calendar)
