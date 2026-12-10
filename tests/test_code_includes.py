from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "site"))
from code_includes import include


class IncludeTests(unittest.TestCase):
    def setUp(self):
        temp = TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name)
        self.project = self.root / "examples/demo"
        (self.project / "Views").mkdir(parents=True)

    def test_whole_file_and_named_xml_slice(self):
        source = '<Root>\n  <!-- casebook:begin button -->\n  <Button />\n  <!-- casebook:end button -->\n</Root>\n'
        (self.project / "Views/Home.axaml").write_text(source, encoding="utf-8")
        whole, ref, _ = include(self.root, "demo", '{{code path="Views/Home.axaml"}}')
        excerpt, ref2, _ = include(self.root, "demo", '{{code path="Views/Home.axaml" region="button"}}')
        self.assertEqual((whole[2], ref), (source, ("Views/Home.axaml", None)))
        self.assertEqual((excerpt, ref2), (("Views/Home.axaml · button", "xml", "  <Button />\n"), ("Views/Home.axaml", "button")))

    def test_invalid_paths_and_unexpected_arguments(self):
        for path in ("../Secret.cs", "/etc/demo.cs", "https://example.org/a.cs", "Views/../../Secret.cs", "Views/.env", "Views/x%2Fy.cs", "Views\\Home.axaml"):
            with self.subTest(path=path):
                with self.assertRaisesRegex(ValueError, "Invalid code include"):
                    include(self.root, "demo", '{{code path="' + path + '"}}')
        with self.assertRaisesRegex(ValueError, "Invalid code include"):
            include(self.root, "demo", '{{code path="Example.cs" lines="2-5"}}')

    def test_symbolic_link_does_not_read_another_example(self):
        folder = self.root / "examples/other"
        folder.mkdir()
        (folder / "Secret.cs").write_text("outside approved project", encoding="utf-8")
        (self.project / "Copy.cs").symlink_to(folder / "Secret.cs")
        with self.assertRaisesRegex(ValueError, "outside"):
            include(self.root, "demo", '{{code path="Copy.cs"}}')

    def test_rejects_nonexistent_malformed_and_duplicate_regions(self):
        path = self.project / "Demo.cs"
        good = "// casebook:begin chosen\nreturn 1;\n// casebook:end chosen\n"
        for code, error in (("return 1;\n", "unknown"), (good + good, "duplicate"),
                            (good.replace("end chosen", "end different"), "mismatched"),
                            (good.split("// casebook:end")[0], "unclosed"),
                            (good.replace("return 1;\n", ""), "empty"),
                            (good.replace("return 1;\n", "   \n"), "blank")):
            with self.subTest(error=error):
                path.write_text(code, encoding="utf-8")
                with self.assertRaisesRegex(ValueError, error):
                    include(self.root, "demo", '{{code path="Demo.cs" region="chosen"}}')
