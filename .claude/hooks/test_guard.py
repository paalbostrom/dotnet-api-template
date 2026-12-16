import os
import tempfile
import unittest

from guard import check, find_comments


class FindCommentsTest(unittest.TestCase):
    def test_clean_code_has_no_comments(self):
        self.assertEqual(find_comments("namespace X;\n\nclass A;\n"), [])

    def test_line_comment_is_reported_with_line_number(self):
        self.assertEqual(find_comments("class A;\n// hello\n"), [(2, "// hello")])

    def test_block_comment_is_reported(self):
        self.assertEqual(find_comments("\n\n/* a\nb */\n"), [(3, "/* a")])

    def test_doc_comment_is_reported(self):
        self.assertEqual(find_comments("/// <summary>\n"), [(1, "/// <summary>")])

    def test_slashes_inside_strings_are_not_comments(self):
        src = (
            'a = "http://x"; b = @"c:\\ // ""q"" //"; c = \'/\'; d = "\\"//";\n'
            'e = """\n  "quoted" // raw\n  """;\n'
            'f = $"{g["//x"]} http://{{h}}"; i = $@"{j}//";\n'
        )
        self.assertEqual(find_comments(src), [])

    def test_comment_after_a_string_is_reported(self):
        self.assertEqual(find_comments('a = "x"; // why\n'), [(1, "// why")])

    def test_comment_inside_an_interpolation_hole_is_reported(self):
        self.assertEqual(find_comments('a = $"{b /* c */}";\n'), [(1, "/* c */")])


class CheckTest(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.root = self.tmp.name

    def tearDown(self):
        self.tmp.cleanup()

    def touch(self, rel, content=""):
        path = os.path.join(self.root, rel)
        os.makedirs(os.path.dirname(path), exist_ok=True)
        with open(path, "w") as f:
            f.write(content)

    def write(self, rel, content="class A;\n"):
        return {"tool_name": "Write", "tool_input": {"file_path": os.path.join(self.root, rel), "content": content}}

    def document(self, feature, text="## What\n\nDoes x.\n\n## Why\n\nBecause y.\n"):
        self.touch(f"docs/features/{feature}/README.md", text)

    def test_non_cs_files_are_allowed(self):
        self.assertIsNone(check(self.write("README.md", "// fine"), self.root))

    def test_comments_are_blocked(self):
        self.assertIn("comment", check(self.write("src/Api/Program.cs", "// no\n"), self.root).lower())

    def test_edit_new_string_is_checked(self):
        event = {"tool_name": "Edit", "tool_input": {"file_path": os.path.join(self.root, "src/Api/Program.cs"), "new_string": "b // c"}}
        self.assertIn("comment", check(event, self.root).lower())

    def test_multiedit_new_strings_are_checked(self):
        event = {"tool_name": "MultiEdit", "tool_input": {"file_path": os.path.join(self.root, "src/Api/Program.cs"), "edits": [{"new_string": "b"}, {"new_string": "/* d */"}]}}
        self.assertIn("comment", check(event, self.root).lower())

    def test_generated_and_migration_files_are_exempt(self):
        self.assertIsNone(check(self.write("src/Features/Orders/Migrations/Init.cs", "// x\n"), self.root))
        self.assertIsNone(check(self.write("src/Platform/A.g.cs", "// x\n"), self.root))

    def test_production_code_without_test_is_blocked(self):
        self.assertIn("tests/Platform.Tests", check(self.write("src/Platform/AppSettings.cs"), self.root))

    def test_production_code_with_test_in_mirrored_folder_is_allowed(self):
        self.document("Orders")
        self.touch("tests/Orders.Tests/Domain/OrderTests.cs")
        self.assertIsNone(check(self.write("src/Features/Orders/Domain/Order.cs"), self.root))

    def test_test_in_another_folder_does_not_count(self):
        self.document("Orders")
        self.touch("tests/Orders.Tests/Domain/OrderTests.cs")
        self.assertIn("UseCases", check(self.write("src/Features/Orders/UseCases/PlaceOrder.cs"), self.root))

    def test_entrypoint_does_not_require_tests(self):
        self.assertIsNone(check(self.write("src/Api/Program.cs"), self.root))

    def test_feature_test_without_feature_doc_is_blocked(self):
        reason = check(self.write("tests/Orders.Tests/Domain/OrderTests.cs"), self.root)
        self.assertIn("docs/features/Orders/README.md", reason)

    def test_shared_test_projects_need_no_feature_doc(self):
        self.assertIsNone(check(self.write("tests/Architecture.Tests/RuleTests.cs"), self.root))

    def test_missing_or_placeholder_why_is_blocked(self):
        for why in ("", "<!-- The problem -->"):
            self.document("Orders", f"## What\n\nDoes x.\n\n## Why\n\n{why}\n")
            self.assertIn("Why", check(self.write("tests/Orders.Tests/OrderTests.cs"), self.root))

    def test_missing_what_is_blocked(self):
        self.document("Orders", "## Why\n\nBecause y.\n")
        self.assertIn("What", check(self.write("tests/Orders.Tests/OrderTests.cs"), self.root))


if __name__ == "__main__":
    unittest.main()
