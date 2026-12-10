const test = require("node:test");
const assert = require("node:assert/strict");
const { copyCode } = require("../site/code-copy.js");

const messages = {copied: "copied", manual: "selected"};

test("copies all source text, not the rendered markup", async () => {
  const code = { textContent: '  <Button />\n', innerHTML: '<span>wrong</span>' };
  const clipboard = { writeText: async (value) => assert.equal(value, code.textContent) };
  assert.equal(await copyCode(code, clipboard, () => assert.fail("unexpected fallback"), messages), "copied");
});

test("supports a denied and an unavailable clipboard", async () => {
  const code = {textContent: "source"};
  for (const clipboard of [undefined, {writeText: async () => { throw Error("denied"); }}]) {
    let calls = 0;
    const result = await copyCode(code, clipboard, (target) => { assert.equal(target, code); calls++; }, messages);
    assert.equal(result, "selected");
    assert.equal(calls, 1);
  }
});
