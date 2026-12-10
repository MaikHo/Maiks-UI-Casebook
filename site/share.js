"use strict";

const shareButton = document.querySelector(".share-button");
if (shareButton) {
  const field = document.querySelector(".share-url");
  const status = document.querySelector(".share-status");
  shareButton.hidden = false;
  shareButton.addEventListener("click", async () => {
    const link = new URL(location.href);
    link.search = "";
    field.hidden = true;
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
      status.textContent = shareButton.dataset.copied;
    } catch {
      field.value = link.href;
      field.hidden = false;
      field.focus();
      field.select();
      status.textContent = shareButton.dataset.manual;
    }
  });
}
