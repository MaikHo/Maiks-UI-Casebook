"use strict";

const shareDetails = document.querySelector(".share-details");
if (shareDetails) {
  const trigger = shareDetails.querySelector("summary");
  const field = shareDetails.querySelector(".share-url");
  const status = document.querySelector(".share-status");
  const canonical = field.value;
  trigger.addEventListener("click", async (event) => {
    if (shareDetails.open) return;
    event.preventDefault();
    const link = new URL(canonical);
    link.hash = location.hash;
    field.value = link.href;
    status.textContent = "";
    if (typeof navigator.share === "function") {
      try {
        await navigator.share({ title: document.title, url: link.href });
        return;
      } catch (error) {
        if (error.name === "AbortError") return;
      }
    }
    try {
      await navigator.clipboard.writeText(link.href);
      status.textContent = shareDetails.dataset.copied;
    } catch {
      shareDetails.open = true;
      field.focus();
      field.select();
      status.textContent = shareDetails.dataset.manual;
    }
  });
}
