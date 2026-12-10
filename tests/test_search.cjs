const test = require("node:test");
const assert = require("node:assert/strict");
const { matches, normalize } = require("../site/search.js");

test("finds API terms and all query words regardless of order and case", () => {
  const index = normalize("StyledProperty für die Größe; SaveCommand in C#");
  assert.equal(matches(index, "GRÖSSE styledProperty"), true);
  assert.equal(matches(index, "C# SaveCommand"), true);
  assert.equal(matches(normalize("CSharp"), "C#"), false);
  assert.equal(matches(index, "StyledProperty ListBox"), false);
  assert.equal(matches(index, ""), true);
});
