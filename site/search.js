"use strict";

const normalize = (text) => text.toLowerCase().normalize("NFD").replace(/\p{M}/gu, "").replace(/ß/g, "ss");
const words = (query) => normalize(query.slice(0, 160)).match(/[\p{L}\p{N}]+(?:#|\+\+)?/gu) || [];
const matches = (index, query) => words(query).every((word) => index.includes(word));

if (typeof module !== "undefined") module.exports = { matches, normalize };
if (typeof document !== "undefined") {
  const panel = document.querySelector("[data-search-form]");
  if (panel) {
    const input = panel.querySelector("input");
    const noMatches = panel.querySelector("[data-search-empty]");
    const entries = Array.from(document.querySelectorAll("[data-search-text]"), (item) => ({
      item,
      index: normalize(item.querySelector("a").textContent + " " + item.dataset.searchText),
    }));
    const filter = () => {
      let found = false;
      for (const { item, index } of entries) {
        const match = matches(index, input.value);
        item.hidden = !match;
        found ||= match;
      }
      noMatches.hidden = found;
    };
    panel.hidden = false;
    input.addEventListener("input", filter);
    filter();
  }
}
