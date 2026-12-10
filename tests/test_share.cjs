"use strict";

const assert = require("node:assert/strict");
const fs = require("node:fs");
const path = require("node:path");
const test = require("node:test");
const vm = require("node:vm");
const code = fs.readFileSync(path.join(__dirname, "../site/share.js"), "utf8");

function page(navigator, open = false) {
  let listener;
  const trigger = {
    addEventListener(event, callback) { assert.equal(event, "click"); listener = callback; },
  };
  const field = {value: "https://example.test/de/project/", focus() {this.focused = true;}, select() {this.selected = true;}};
  const widget = {
    open,
    dataset: {copied: "Link copied.", manual: "Select to copy."},
    querySelector: key => ({"summary": trigger, ".share-url": field})[key],
  };
  const status = {textContent: ""};
  const document = {title: "Casebook", querySelector: key => ({
    ".share-details": widget, ".share-status": status,
  })[key]};
  vm.runInNewContext(code, {navigator, document, URL, location: {href: "https://example.test/de/project/?v=old#setup", hash: "#setup"}});
  const click = async () => {
    let prevented = false;
    await listener({preventDefault() { prevented = true; }});
    return prevented;
  };
  return {click, field, status, widget};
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
  const {click, status, widget} = page({clipboard: {writeText: async value => {clipboard = value;}}});
  await click();
  assert.equal(clipboard, "https://example.test/de/project/#setup");
  assert.equal(status.textContent, "Link copied.");
  assert.equal(widget.open, false);
});

test("provides a selected link when clipboard access fails", async () => {
  const {click, status, field, widget} = page({});
  await click();
  assert.equal(widget.open, true);
  assert.equal(field.selected, true);
  assert.equal(field.value, "https://example.test/de/project/#setup");
  assert.equal(status.textContent, "Select to copy.");
});

test("cancelling native share does not touch the clipboard", async () => {
  let copied = false;
  const {click, widget} = page({share: async () => {throw Object.assign(new Error(), {name: "AbortError"});}, clipboard: {writeText: async () => {copied = true;}}});
  await click();
  assert.equal(copied, false);
  assert.equal(widget.open, false);
});

test("an already open fallback can be closed normally", async () => {
  const {click} = page({}, true);
  assert.equal(await click(), false);
});
