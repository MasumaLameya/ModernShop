document.addEventListener("submit", function (event) {
    const form = event.target;
    const message = form.getAttribute("data-confirm");
    if (message && !window.confirm(message)) {
        event.preventDefault();
    }
});

document.querySelectorAll(".toast").forEach((toast) => {
    window.setTimeout(() => toast.classList.add("hide"), 3500);
});
