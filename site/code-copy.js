"use strict";

async function copyCode(code, clipboard, selectCode, messages) {
  try {
    await clipboard.writeText(code.textContent);
    return messages.copied;
  } catch {
    selectCode(code);
    return messages.manual;
  }
}

if (typeof module !== "undefined") module.exports = { copyCode };
if (typeof document !== "undefined" && typeof document.querySelectorAll === "function") {
  const de = document.documentElement.lang === "de";
  const label = de ? "Code kopieren" : "Copy code";
  const messages = de
    ? { copied: "Code kopiert.", manual: "Code markiert. Bitte mit Strg+C oder ⌘C kopieren." }
    : { copied: "Code copied.", manual: "Code selected. Press Ctrl+C or ⌘C to copy." };
  const selectCode = (code) => {
    const selection = window.getSelection();
    if (!selection) return;
    const range = document.createRange();
    range.selectNodeContents(code);
    selection.removeAllRanges();
    selection.addRange(range);
  };
  document.querySelectorAll("main pre > code").forEach((code) => {
    const bar = document.createElement("div");
    bar.className = "code-toolbar";
    const button = document.createElement("button");
    button.type = "button";
    button.textContent = label;
    const status = document.createElement("span");
    status.setAttribute("role", "status");
    button.addEventListener("click", async () => {
      status.textContent = "";
      status.textContent = await copyCode(code, navigator.clipboard, selectCode, messages);
    });
    bar.append(button, status);
    code.parentElement.before(bar);
  });
}
