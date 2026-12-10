import importlib.util
from html.parser import HTMLParser
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest
from urllib.parse import urlsplit

ROOT = Path(__file__).resolve().parents[1]
spec = importlib.util.spec_from_file_location("casebook_builder", ROOT / "site/build.py")
builder = importlib.util.module_from_spec(spec)
spec.loader.exec_module(builder)


class Page(HTMLParser):
    def __init__(self, path):
        super().__init__()
        self.tags = []
        self.feed(path.read_text(encoding="utf-8"))

    def handle_starttag(self, tag, attrs):
        self.tags.append((tag, dict(attrs)))


class BuildTests(unittest.TestCase):
    def setUp(self):
        temporary = TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        self.root = Path(temporary.name)
        self.out = self.root / "first"
        builder.build(self.out)

    def test_exact_repeatable_artifact_and_original_license(self):
        second = self.root / "second"
        builder.build(second)
        def contents(root):
            return {p.relative_to(root): p.read_bytes() for p in root.rglob("*") if p.is_file()}
        self.assertEqual(contents(self.out), contents(second))
        self.assertEqual((self.out / "LICENSE").read_bytes(), (ROOT / "LICENSE").read_bytes())
        self.assertEqual(len(contents(self.out)), 6)

    def test_root_is_the_full_english_homepage(self):
        html = (self.out / "index.html").read_text(encoding="utf-8")
        page = Page(self.out / "index.html")
        self.assertIn(("html", {"lang": "en"}), page.tags)
        self.assertIn("Avalonia, one UI case at a time.", html)
        self.assertEqual(html.count("<article>"), 4)
        self.assertIn(("link", {"rel": "stylesheet", "href": "style.css"}), page.tags)
        self.assertIn(("a", {"href": "de/", "lang": "de", "hreflang": "de", "aria-label": "Deutsch"}), page.tags)

    def test_reciprocal_switches_and_languages(self):
        for lang, other, url, label in (("en", "de", "../de/", "Deutsch"), ("de", "en", "../", "English")):
            with self.subTest(lang=lang):
                page = Page(self.out / lang / "index.html")
                self.assertIn(("html", {"lang": lang}), page.tags)
                self.assertIn(("a", {"href": url, "lang": other, "hreflang": other, "aria-label": label}), page.tags)
                current = [attrs for tag, attrs in page.tags if tag == "a" and attrs.get("aria-current") == "page"]
                self.assertEqual([x.get("lang") for x in current], [lang])
                self.assertIn(("nav", {"class": "language-switch", "aria-label": "Language" if lang == "en" else "Sprache"}), page.tags)
                self.assertEqual(sum(tag == "h1" for tag, _ in page.tags), 1)

    def test_links_resolve_under_a_project_subdirectory(self):
        for file in self.out.rglob("*.html"):
            for tag, attrs in Page(file).tags:
                self.assertNotEqual(tag, "script")
                if "href" not in attrs:
                    continue
                href = attrs["href"]
                url = urlsplit(href)
                if url.netloc:
                    self.assertEqual(url.scheme, "https")
                    self.assertEqual(url.netloc, "github.com")
                    self.assertEqual(tag, "a")
                    continue
                self.assertFalse(href.startswith("/"))
                path = (file.parent / href).resolve()
                self.assertTrue(path.is_relative_to(self.out))
                self.assertTrue((path / "index.html" if path.is_dir() else path).is_file(), href)

    def test_nonempty_output_is_never_overwritten(self):
        with self.assertRaises(ValueError):
            builder.build(self.out)


if __name__ == "__main__":
    unittest.main()
