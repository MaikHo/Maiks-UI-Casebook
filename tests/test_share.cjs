"use strict";

const assert = require("node:assert/strict");
const fs = require("node:fs");
const path = require("node:path");
const test = require("node:test");
const vm = require("node:vm");
const code = fs.readFileSync(path.join(__dirname, "../site/share.js"), "utf8");

function page(navigator) {
  let click;
  const button = {
    hidden: true,
    dataset: {copied: "Link copied.", manual: "Select to copy."},
    addEventListener(event, listener) { assert.equal(event, "click"); click = listener; },
  };
  const field = {hidden: true, focus() {this.focused = true;}, select() {this.selected = true;}};
  const status = {textContent: ""};
  const document = {title: "Casebook", querySelector: key => ({
    ".share-button": button, ".share-url": field, ".share-status": status,
  })[key]};
  vm.runInNewContext(code, {navigator, document, URL, location: {href: "https://example.test/de/project/?v=old#setup"}});
  assert.equal(button.hidden, false);
  return {click, field, status};
}

test("native share keeps the section but removes the build parameter", async () => {
  let shared;
  const {click} = page({share: async data => {shared = data;}});
  await click();
  assert.equal(shared.title, "Casebook");
  assert.equal(shared.url, "https://example.test/de/project/#setup");
});

test("copies the current page when native share is unavailable", async () => {
  let clipboard;
  const {click, status, field} = page({clipboard: {writeText: async value => {clipboard = value;}}});
  await click();
  assert.equal(clipboard, "https://example.test/de/project/#setup");
  assert.equal(status.textContent, "Link copied.");
  assert.equal(field.hidden, true);
});

test("provides a selected link when clipboard access fails", async () => {
  const {click, status, field} = page({});
  await click();
  assert.equal(field.hidden, false);
  assert.equal(field.selected, true);
  assert.equal(field.value, "https://example.test/de/project/#setup");
  assert.equal(status.textContent, "Select to copy.");
});

test("cancelling native share does not touch the clipboard", async () => {
  let copied = false;
  const {click, field} = page({share: async () => {throw Object.assign(new Error(), {name: "AbortError"});}, clipboard: {writeText: async () => {copied = true;}}});
  await click();
  assert.equal(copied, false);
  assert.equal(field.hidden, true);
});
