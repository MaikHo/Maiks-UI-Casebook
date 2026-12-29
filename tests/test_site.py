import shutil
import sys
import json
from html.parser import HTMLParser
from html import unescape
import re
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest
from urllib.parse import urlsplit

ROOT = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / "site"))
import build as builder
from content import load_catalogs


def editorial_entries(lang):
    # Erwartung aus den eingecheckten Dateien, nicht aus load_catalogs oder dem Build.
    folder = ROOT / "docs" / lang / "articles"
    entries = []
    for path in sorted(folder.glob("*.md")):
        entry = json.loads((ROOT / "catalog" / "articles" / f"{path.stem}.json").read_text(encoding="utf-8"))
        entry["references"] = re.findall(r'^\{\{code path="([^"]+)"(?: region="([^"]+)")?\}\}$',
                                         path.read_text(encoding="utf-8"), re.M)
        entries.append(entry)
    return entries


class Page(HTMLParser):
    def __init__(self, path):
        super().__init__()
        self.tags = []
        self.search_links = []
        self._search_row = False
        self.feed(path.read_text(encoding="utf-8"))

    def handle_starttag(self, tag, attrs):
        data = dict(attrs)
        self.tags.append((tag, data))
        if tag == "li":
            self._search_row = "data-search-text" in data
        elif tag == "a" and self._search_row:
            self.search_links.append(data["href"])

    def handle_endtag(self, tag):
        if tag == "li":
            self._search_row = False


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
        expected = {Path(p) for p in ("index.html", "LICENSE", "schema/entry-v1.json",
                                       "style.css", "share.js", "search.js", "code-copy.js", "catalog/index-v1.json", "catalog/controls-12.2.1.json")}
        for lang in ("de", "en"):
            expected |= {Path(lang, p) for p in ("index.html", "search/index.html", "project/index.html", "inventory/index.html", "software/index.html",
                                                  f"project/assets/casebook-flow-{lang}.svg")}
            expected |= {Path(lang, entry["path"], "index.html") for entry in editorial_entries(lang)}
        self.assertEqual(set(contents(self.out)), expected)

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

    def test_homepage_reports_article_count_without_claiming_test_status(self):
        for lang, phrase in (("de", "Artikel in dieser Sprache"), ("en", "Articles in this language")):
            html = (self.out / lang / "index.html").read_text(encoding="utf-8")
            self.assertIn(f"{phrase}: {len(editorial_entries(lang))}.", html)
            self.assertNotIn("Four cases", html)
            self.assertNotIn("Vier Fälle", html)

    def test_search_entry_and_index_for_both_languages(self):
        for relative, link in (("index.html", "en/search/"), ("de/index.html", "search/"),
                               ("de/controls/button/index.html", "../../search/")):
            with self.subTest(relative=relative):
                self.assertIn(("a", {"class": "search-link", "href": builder.current_release(link)}),
                              Page(self.out / relative).tags)
        for lang in ("de", "en"):
            page = Page(self.out / lang / "search/index.html")
            rows = [attrs["data-search-text"] for tag, attrs in page.tags if tag == "li" and "data-search-text" in attrs]
            expected = {e["path"] for e in editorial_entries(lang)} | {"project", "software"}
            targets = page.search_links
            self.assertEqual(len(targets), len(expected))
            self.assertEqual({urlsplit(link).path.removeprefix("../").rstrip("/") for link in targets}, expected)
            self.assertEqual(len(rows), len(expected))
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
            one = {(e["id"], e["path"]) for e in editorial_entries(lang)}
            another = {(e["id"], e["path"]) for e in editorial_entries(other)}
            self.assertEqual(one, another)
            self.assertEqual(len(one), len(editorial_entries(lang)))
            for _, path in sorted(one):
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
                for entry in editorial_entries(folder or "en"):
                    path = entry["path"]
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

    def test_rotation_center_section_is_linked_in_both_languages(self):
        for lang in ("de", "en"):
            page = Page(self.out / lang / "foundations/layout/index.html")
            section = "rotate-center-changed"
            self.assertEqual(sum(data.get("id") == section for _, data in page.tags), 1)
            self.assertEqual(sum(data.get("href") == f"#{section}" for _, data in page.tags), 1)
            filename = "README.de.md" if lang == "de" else "README.md"
            link = f"https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/rotate-center/{filename}"
            self.assertTrue(any(tag == "a" and data.get("href") == link for tag, data in page.tags))

    def test_border_color_parse_section_is_linked_in_both_languages(self):
        for lang in ("de", "en"):
            page = Page(self.out / lang / "controls/border/index.html")
            section = "border-color-parse"
            self.assertEqual(sum(data.get("id") == section for _, data in page.tags), 1)
            self.assertEqual(sum(data.get("href") == f"#{section}" for _, data in page.tags), 1)
            filename = "README.de.md" if lang == "de" else "README.md"
            link = f"https://github.com/MaikHo/Maiks-UI-Casebook/blob/main/tests/color-parse/{filename}"
            self.assertTrue(any(tag == "a" and data.get("href") == link for tag, data in page.tags))

    def test_software_catalog_navigation_anchors_and_search(self):
        for lang, other, title in (("de", "en", "NuGets und Software"), ("en", "de", "NuGet packages and software")):
            with self.subTest(lang=lang):
                page = Page(self.out / lang / "software" / "index.html")
                self.assertIn(("html", {"lang": lang}), page.tags)
                self.assertIn(("a", {"href": builder.current_release(f"../../{other}/software/"),
                                      "lang": other, "hreflang": other}), page.tags)
                self.assertIn(("a", {"href": builder.current_release("../software/"),
                                      "aria-current": "page"}), page.tags)
                for anchor in ("avalonia", "solitaire", "changelog-generator", "avalonia-labs-notifications"):
                    self.assertIn(("h2", {"id": anchor}), page.tags)
                    self.assertIn(("a", {"href": f"#{anchor}"}), page.tags)
                self.assertIn(("a", {"href": "https://www.nuget.org/packages/Avalonia/12.2.1"}), page.tags)
                self.assertIn(("a", {"href": "https://github.com/AvaloniaUI/Solitaire"}), page.tags)
                self.assertIn(("a", {"href": "https://www.nuget.org/packages/Avalonia.Labs.Notifications/12.2.0"}), page.tags)
                self.assertIn(("a", {"href": "https://api.nuget.org/v3-flatcontainer/avalonia.labs.notifications/12.2.0/avalonia.labs.notifications.nuspec"}), page.tags)
                self.assertIn(("a", {"href": "https://github.com/grokys/changelog-generator"}), page.tags)
                self.assertIn(("a", {"href": "https://github.com/grokys/changelog-generator/blob/a27a78f4184a95cf8875c5b989b55d764031521c/changelog-generator.cs"}), page.tags)
                search = Page(self.out / lang / "search" / "index.html")
                self.assertIn(builder.current_release("../software/"), search.search_links)
                html = (self.out / lang / "software" / "index.html").read_text(encoding="utf-8")
                self.assertIn(f"<h1>{title}</h1>", html)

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
            for entry in editorial_entries(lang):
                relative = entry["path"]
                with self.subTest(lang=lang, relative=relative):
                    page = self.out / lang / relative / "index.html"
                    html = page.read_text(encoding="utf-8")
                    guide = "README.de.md" if lang == "de" else "README.md"
                    link = re.search(r'/blob/main/examples/([a-z0-9-]+)/'+re.escape(guide)+r'"', html)
                    self.assertIsNotNone(link, "Vollständiges Beispielprojekt muss verlinkt sein")
                    project = link.group(1)
                    code = re.findall(r"<pre><code>(.*?)</code></pre>", html, re.S)
                    names = [unescape(caption) for caption in re.findall(r"<figcaption>(.*?)</figcaption>", html)]
                    self.assertEqual(len(code), len(names))
                    refs = entry["references"]
                    self.assertEqual(names, [f"{name} · {region}" if region else name for name, region in refs])
                    self.assertEqual(len(names), len(set(names)))
                    self.assertIn('id="expected-result"', html)
                    for block, name, (file, region) in zip(code, names, refs):
                        self.assertRegex(html, re.escape(f"<figcaption>{name}</figcaption>") + r"<p>[^<]+</p>")
                        self.assertIn('class="tok-', block)
                        source = (ROOT / "examples" / project / file).read_text(encoding="utf-8")
                        if region:
                            lines = source.splitlines(keepends=True)
                            def marker(kind):
                                body = f"casebook:{kind} {region}"
                                return f"<!-- {body} -->" if file.endswith(".axaml") else f"// {body}"
                            start = next(i for i, line in enumerate(lines) if line.strip() == marker("begin"))
                            end = next(i for i, line in enumerate(lines) if line.strip() == marker("end"))
                            source = "".join(lines[start + 1:end])
                            self.assertNotIn("casebook:", block)
                            self.assertNotIn("namespace", block)
                        self.assertEqual(unescape(re.sub(r"<[^>]+>", "", block)), source)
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
        # Jeweils die aktive Gruppe in Desktop- und Mobilnavigation, unabhängig von weiteren Gruppen.
        self.assertEqual(sum("open" in attrs for attrs in groups), 2)
        self.assertEqual(sum("open" in attrs for attrs in subgroups), 2)
        html = (self.out / "de/controls/button/index.html").read_text(encoding="utf-8")
        self.assertIn('open><summary>Eingabe &amp; Auswahl</summary>', html)
        self.assertEqual('<summary>Praxisbeispiele</summary>' in html,
                         any(entry['path'].startswith('examples/') for entry in editorial_entries('de')))
        self.assertNotIn('open><summary>Praxisbeispiele</summary>', html)
        self.assertEqual(html.count('aria-current="page"'), 2)
        english = (self.out / "en/controls/templated-control/index.html").read_text(encoding="utf-8")
        self.assertIn('open><summary>Custom controls &amp; templates</summary>', english)
        self.assertEqual('<summary>Practical examples</summary>' in english,
                         any(entry['path'].startswith('examples/') for entry in editorial_entries('en')))
        self.assertNotIn('open><summary>Practical examples</summary>', english)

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
                    # Explicit public source references for the notification release comparison.
                    # Do not broaden the allowed host set to arbitrary paths or active content.
                    extra_references = {
                        "https://developer.apple.com/documentation/UserNotifications/UNUserNotificationCenter",
                        "https://learn.microsoft.com/en-us/uwp/api/windows.ui.notifications.toastnotification.expirationtime",
                        "https://api.nuget.org/v3-flatcontainer/avalonia.labs.notifications/12.2.0/avalonia.labs.notifications.nuspec",
                    }
                    if href not in extra_references:
                        self.assertIn(url.netloc, {"github.com", "docs.avaloniaui.net", "maikho.github.io", "modelcontextprotocol.io", "www.nuget.org", "pypi.org"})
                    if url.netloc == "pypi.org":
                        # Only a pinned, public package reference; not a script or an arbitrary PyPI route.
                        self.assertRegex(url.path, r"^/project/[A-Za-z0-9._-]+/[A-Za-z0-9._+-]+/$")
                        self.assertFalse(url.query or url.fragment)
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



class EditorialSourceTests(unittest.TestCase):
    def setUp(self):
        temporary = TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        self.root = Path(temporary.name)
        for folder in ("catalog", "docs", "examples"):
            shutil.copytree(ROOT / folder, self.root / folder)
        self.button = self.root / "catalog/articles/button.json"
        self.en = self.root / "docs/en/articles/button.md"

    def load(self):
        return load_catalogs(self.root, builder.LABELS, builder.MARKDOWN, builder.code_example, builder.REPO)[0]

    def append_article(self, meta_change):
        data = json.loads(self.button.read_text(encoding="utf-8"))
        data.update(meta_change)
        (self.button.parent / f'{data["id"]}.json').write_text(json.dumps(data), encoding="utf-8")
        for lang in ("de", "en"):
            origin = self.root / "docs" / lang / "articles" / "button.md"
            (origin.parent / f'{data["id"]}.md').write_text(origin.read_text(encoding="utf-8"), encoding="utf-8")

    def test_discovers_new_language_pair_without_changing_builder(self):
        self.append_article(dict(id="new-button", path="controls/new-button", order=1))
        catalogs = self.load()
        for lang in ("de", "en"):
            entries = catalogs[lang]["entries"]
            self.assertEqual(entries[0]["id"], "new-button")
            self.assertIn("controls/new-button/", builder.catalog_navigation(catalogs[lang], "", "Project", "Software"))
            self.assertIn("../controls/new-button/", builder.search_page(lang, builder.LABELS[lang], catalogs[lang]))

    def test_rejects_missing_partner_and_orphan_translation(self):
        original = self.en.read_text(encoding="utf-8")
        self.en.unlink()
        with self.assertRaisesRegex(ValueError, "article pair mismatch; missing.*button"):
            self.load()
        self.en.write_text(original, encoding="utf-8")
        self.en.with_name("orphan.md").write_text(original, encoding="utf-8")
        with self.assertRaisesRegex(ValueError, "article pair mismatch; missing.*extra.*orphan"):
            self.load()

    def test_rejects_duplicate_and_unsafe_routes(self):
        for route in ("controls/button", "../button"):
            with self.subTest(route=route):
                self.append_article(dict(id="new-button", path=route))
                with self.assertRaisesRegex(ValueError, "Duplicate or invalid article path"):
                    self.load()

    def test_rejects_missing_example_file(self):
        data = json.loads(self.button.read_text(encoding="utf-8"))
        (self.root / "examples" / data["project"] / "SaveViewModel.cs").unlink()
        with self.assertRaisesRegex(ValueError, "missing file"):
            self.load()

    def test_language_pair_must_share_exact_code_includes(self):
        old = self.en.read_text(encoding="utf-8")
        self.en.write_text(old.replace('path="SaveViewModel.cs"', 'path="NameViewModel.cs"', 1), encoding="utf-8")
        with self.assertRaisesRegex(ValueError, "include the same code"):
            self.load()

    def test_requires_matching_unique_section_anchors(self):
        text = self.en.read_text(encoding="utf-8")
        for new, error in (("alternative", "same section anchors"), ("event-order", "duplicate section anchor")):
            with self.subTest(new=new):
                self.en.write_text(text.replace("<!-- casebook:type-and-api -->", "<!-- casebook:" + new + " -->"), encoding="utf-8")
                with self.assertRaisesRegex(ValueError, error):
                    self.load()

    def test_editorial_anchors_are_not_visible_in_markdown_preview(self):
        from markdown_it import MarkdownIt

        class Preview(HTMLParser):
            def handle_data(self, data):
                self.seen.append(data)

        parser = Preview()
        parser.seen = []
        preview = MarkdownIt("commonmark", {"html": True})
        files = sorted(self.root.glob("docs/*/articles/*.md"))
        self.assertTrue(files)
        for file in files:
            parser.feed(preview.render(file.read_text(encoding="utf-8")))
        self.assertNotIn("casebook:", "".join(parser.seen))
        self.assertNotIn("{#", "".join(parser.seen))

    def test_renders_article_markdown_without_enabling_raw_html(self):
        text = self.en.read_text(encoding="utf-8")
        self.en.write_text(text.replace("<!-- casebook:type-and-api -->\n", "<!-- casebook:type-and-api -->\n\n- **Retained** `inline` text.\n\n<script>demo</script>\n"), encoding="utf-8")
        entry = next(x for x in self.load()["en"]["entries"] if x["id"] == "button")
        self.assertIn("<strong>Retained</strong> <code>inline</code>", entry["html"])
        self.assertIn("Retained inline", entry["search_detail"])
        self.assertNotIn("<script>", entry["html"])


if __name__ == "__main__":
    unittest.main()
