import importlib.util
import json
from html.parser import HTMLParser
from html import unescape
import re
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
        self.assertEqual(len(contents(self.out)), 27)

    def test_root_is_the_full_english_homepage(self):
        html = (self.out / "index.html").read_text(encoding="utf-8")
        page = Page(self.out / "index.html")
        self.assertIn(("html", {"lang": "en"}), page.tags)
        self.assertIn("Avalonia, one UI case at a time.", html)
        self.assertEqual(html.count("<article>"), 4)
        self.assertIn(("link", {"rel": "stylesheet", "href": f"style.css?v={builder.STYLESHEET_VERSION}"}), page.tags)
        self.assertNotIn('<details class="language-switch"', html)
        self.assertIn(">Deutsch</a>", html)
        self.assertIn(("a", {"href": f"de/?v={builder.SITE_VERSION}", "lang": "de", "hreflang": "de"}), page.tags)

    def test_search_entry_and_index_for_both_languages(self):
        for relative, link in (("index.html", "en/search/"), ("de/index.html", "search/"),
                               ("de/controls/button/index.html", "../../search/")):
            with self.subTest(relative=relative):
                self.assertIn(("a", {"class": "search-link", "href": builder.current_release(link)}),
                              Page(self.out / relative).tags)
        for lang in ("de", "en"):
            page = Page(self.out / lang / "search/index.html")
            rows = [attrs["data-search-text"] for tag, attrs in page.tags if tag == "li" and "data-search-text" in attrs]
            self.assertEqual(len(rows), 7)
            self.assertTrue(any("StyledProperty" in text for text in rows))
            self.assertTrue(any("SaveCommand" in text for text in rows))
            self.assertTrue(any("UpdateSourceTrigger" in text and "NameViewModel" in text for text in rows))
            self.assertTrue(any("ColumnDefinitions" in text and "NotesPanel" in text for text in rows))
            self.assertIn(("script", {"src": f"../../search.js?v={builder.SEARCH_VERSION}", "defer": None}), page.tags)

    def test_reciprocal_switches_and_languages(self):
        for lang, other, url, label in (("en", "de", "../de/", "Deutsch"), ("de", "en", "../", "English")):
            with self.subTest(lang=lang):
                page = Page(self.out / lang / "index.html")
                self.assertIn(("html", {"lang": lang}), page.tags)
                switches = [attrs for tag, attrs in page.tags if tag == "a" and "hreflang" in attrs]
                self.assertEqual(switches, [{"href": f"{url}?v={builder.SITE_VERSION}", "lang": other, "hreflang": other}])
                self.assertIn(f">{label}</a>", (self.out / lang / "index.html").read_text(encoding="utf-8"))
                self.assertIn(("nav", {"class": "language-switch", "aria-label": "Language" if lang == "en" else "Sprache"}), page.tags)
                self.assertEqual(sum(tag == "h1" for tag, _ in page.tags), 1)

    def test_first_cases_are_linked_and_have_localized_counterparts(self):
        for lang, other in (("en", "de"), ("de", "en")):
            for path in ("controls/button", "foundations/property-system", "controls/listbox", "controls/templated-control", "foundations/binding", "foundations/layout"):
                page = Page(self.out / lang / path / "index.html")
                switches = [attrs for tag, attrs in page.tags if tag == "a" and "hreflang" in attrs]
                self.assertEqual(switches, [{"href": f"../../../{other}/{path}/?v={builder.SITE_VERSION}", "lang": other, "hreflang": other}])
                self.assertTrue(any(tag == "pre" for tag, _ in page.tags))
        root = Page(self.out / "index.html")
        self.assertIn(("a", {"href": f"en/controls/button/?v={builder.SITE_VERSION}"}), root.tags)

    def test_category_navigation_is_available_directly_on_each_homepage(self):
        for folder, label, prefix in (("", "Browse Casebook", "en/"), ("en", "Browse Casebook", ""), ("de", "Casebook durchsuchen", "")):
            with self.subTest(folder=folder):
                page = Page(self.out / folder / "index.html")
                self.assertIn(("aside", {"class": "article-sidebar"}), page.tags)
                self.assertIn(("details", {"class": "article-menu", "open": None}), page.tags)
                self.assertIn(("nav", {"aria-label": label}), page.tags)
                for path in ("controls/button", "foundations/property-system"):
                    self.assertIn(("a", {"href": f"{prefix}{path}/?v={builder.SITE_VERSION}"}), page.tags)
                self.assertFalse(any("aria-current" in attrs or attrs.get("href", "").startswith("#") for _, attrs in page.tags))

    def test_article_navigation_has_active_entry_and_section_targets(self):
        for lang in ("en", "de"):
            for path in ("controls/button", "foundations/property-system"):
                page = Page(self.out / lang / path / "index.html")
                self.assertIn(("aside", {"class": "article-sidebar"}), page.tags)
                self.assertIn(("details", {"class": "article-menu", "open": None}), page.tags)
                self.assertIn(("aside", {"class": "article-outline"}), page.tags)
                active = [data for tag, data in page.tags if tag == "a" and data.get("aria-current") == "page"]
                self.assertEqual([link["href"] for link in active], [f"../../{path}/?v={builder.SITE_VERSION}"] * 2)
                for section in ("example", "verification", "sources"):
                    self.assertEqual(sum(data.get("id") == section for _, data in page.tags), 1)
                    self.assertEqual(sum(data.get("href") == f"#{section}" for _, data in page.tags), 1)

    def test_project_page_uses_readme_and_language_paths(self):
        for lang, other, source in (("en", "de", "README.en.md"), ("de", "en", "README.md")):
            path = self.out / lang / "project" / "index.html"
            html = path.read_text(encoding="utf-8")
            readme = (ROOT / source).read_text(encoding="utf-8")
            rendered, anchors = builder.render_readme(lang, readme)
            self.assertIn(rendered, html)
            self.assertGreaterEqual(len(anchors), 5)
            self.assertIn(f'href="../../{other}/project/?v={builder.SITE_VERSION}"', html)
            self.assertIn("git clone ", unescape(re.sub(r"<[^>]+>", "", html)))
            path_svg = f"assets/casebook-flow-{lang}.svg"
            self.assertIn(f'src="{path_svg}"', html)
            self.assertEqual((path.parent / path_svg).read_bytes(), (ROOT / path_svg).read_bytes())
            self.assertIn(("a", {"href": f"project/?v={builder.SITE_VERSION}"}), Page(self.out / lang / "index.html").tags)

    def test_readme_raw_html_is_escaped(self):
        html, anchors = builder.render_readme("en", "## Repeat\n\n## Repeat\n\n<script>alert(1)</script>")
        self.assertNotIn("<script>", html)
        self.assertIn("&lt;script&gt;", html)
        self.assertEqual([anchor for anchor, _ in anchors], ["repeat", "repeat-2"])

    def test_share_is_present_in_static_html_with_clean_page_url(self):
        for path in self.out.rglob("*.html"):
            tags = Page(path).tags
            self.assertEqual(sum(tag == "script" and "share.js" in attrs.get("src", "") for tag, attrs in tags), 1)
            summaries = [attrs for tag, attrs in tags if tag == "summary" and attrs.get("class") == "share-button"]
            self.assertEqual(summaries, [{"class": "share-button"}])
            fields = [attrs for tag, attrs in tags if tag == "input" and attrs.get("class") == "share-url"]
            relative = path.parent.relative_to(self.out).as_posix()
            self.assertEqual(fields[0]["value"], builder.PUBLIC_BASE + (relative + "/" if relative != "." else ""))
            self.assertIn("readonly", fields[0])
            self.assertNotIn("hidden", fields[0])
            self.assertTrue(any(attrs.get("role") == "status" for _, attrs in tags))

    def test_examples_are_explained_and_render_the_exact_project_files(self):
        for lang in ("de", "en"):
            for relative in ("controls/button", "controls/listbox", "foundations/property-system", "controls/templated-control", "foundations/binding", "foundations/layout"):
                with self.subTest(lang=lang, relative=relative):
                    pages = json.loads((builder.HERE / "content" / f"{lang}.json").read_text(encoding="utf-8"))
                    entry = next(entry for entry in pages["entries"] if entry["path"] == relative)
                    project, names = builder.SAMPLES[entry["id"]]
                    page = self.out / lang / relative / "index.html"
                    html = page.read_text(encoding="utf-8")
                    code = re.findall(r"<pre><code>(.*?)</code></pre>", html, re.S)
                    self.assertEqual(len(code), len(names))
                    self.assertIn('id="expected-result"', html)
                    for block, name in zip(code, names):
                        self.assertIn(f"<figcaption>{name}</figcaption>", html)
                        self.assertIn(builder.escape(entry["part_notes"][name]), html)
                        self.assertIn('class="tok-', block)
                        self.assertEqual(unescape(re.sub(r"<[^>]+>", "", block)),
                                         (ROOT / "examples" / project / name).read_text(encoding="utf-8"))
                    guide = "README.de.md" if lang == "de" else "README.md"
                    self.assertIn(f'/blob/main/examples/{project}/{guide}', html)
                    self.assertTrue((ROOT / "examples" / project / guide).is_file())
                    self.assertIn(("script", {"src": f"../../../code-copy.js?v={builder.COPY_VERSION}", "defer": None}), Page(page).tags)
                    self.assertIn('<a class="search-link"', html)
                    self.assertIn('<svg aria-hidden="true"', html)

    def test_unknown_syntax_escapes_markup_and_project_guide_stays_colored(self):
        self.assertIn("&lt;script&gt;", builder.color_code("<script>", "unknown"))
        self.assertIn('class="tok-', (self.out / "de/project/index.html").read_text(encoding="utf-8"))

    def test_article_layout_has_one_reading_surface_and_collapsible_topic_groups(self):
        page = Page(self.out / "de/controls/button/index.html")
        self.assertEqual(sum(attrs.get("class") == "reading-surface has-outline" for _, attrs in page.tags), 1)
        groups = [attrs for tag, attrs in page.tags if tag == "details" and attrs.get("class") == "topic-group"]
        subgroups = [attrs for tag, attrs in page.tags if tag == "details" and attrs.get("class") == "topic-subgroup"]
        self.assertEqual(len(groups), 4)
        self.assertEqual(sum("open" in attrs for attrs in groups), 2)
        self.assertEqual(len(subgroups), 4)
        self.assertEqual(sum("open" in attrs for attrs in subgroups), 2)
        html = (self.out / "de/controls/button/index.html").read_text(encoding="utf-8")
        self.assertIn('open><summary>Eingabe &amp; Auswahl</summary>', html)
        self.assertNotIn('<summary>Praxisbeispiele</summary>', html)
        self.assertEqual(html.count('aria-current="page"'), 2)
        english = (self.out / "en/controls/templated-control/index.html").read_text(encoding="utf-8")
        self.assertIn('open><summary>Custom controls &amp; templates</summary>', english)
        self.assertNotIn('<summary>Practical examples</summary>', english)

    def test_links_resolve_under_a_project_subdirectory(self):
        for file in self.out.rglob("*.html"):
            for tag, attrs in Page(file).tags:
                if tag == "script":
                    self.assertRegex(attrs["src"], r"^(?:\.\./)*(?:share|search|code-copy)\.js\?v=[0-9a-f]{12}$")
                    self.assertIn("defer", attrs)
                if "href" not in attrs:
                    continue
                href = attrs["href"]
                url = urlsplit(href)
                if url.netloc:
                    self.assertEqual(url.scheme, "https")
                    self.assertIn(url.netloc, {"github.com", "docs.avaloniaui.net", "maikho.github.io", "modelcontextprotocol.io"})
                    self.assertEqual(tag, "a")
                    continue
                self.assertFalse(href.startswith("/"))
                path = (file.parent / url.path).resolve() if url.path else file
                self.assertTrue(path.is_relative_to(self.out))
                target = path / "index.html" if path.is_dir() else path
                self.assertTrue(target.is_file(), href)
                if url.fragment:
                    self.assertTrue(any(data.get("id") == url.fragment for _, data in Page(target).tags), href)

    def test_nonempty_output_is_never_overwritten(self):
        with self.assertRaises(ValueError):
            builder.build(self.out)


if __name__ == "__main__":
    unittest.main()
