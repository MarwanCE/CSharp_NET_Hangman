document.addEventListener("keydown", function (e) {
    if (e.ctrlKey || e.metaKey) return;
    const button = document.querySelector('button[value="' + e.key.toUpperCase() + '"]');
    if (button) button.click();
});