// @ts-check
(() => {
    const page = document.querySelector(".auth-page");
    if (!page) return;

    // Keep assistive technology in sync with server and unobtrusive validation.
    const updateValidity = element => {
        if (element instanceof HTMLInputElement) {
            element.setAttribute("aria-invalid", String(element.classList.contains("input-validation-error")));
        }
    };
    const validationObserver = new MutationObserver(records => {
        records.forEach(record => updateValidity(record.target));
    });
    page.querySelectorAll(".auth-input").forEach(element => {
        updateValidity(element);
        validationObserver.observe(element, { attributes: true, attributeFilter: ["class"] });
    });

    page.querySelectorAll("[data-password-toggle]").forEach(element => {
        if (!(element instanceof HTMLButtonElement)) return;
        const input = document.getElementById(element.dataset.passwordToggle ?? "");
        if (!(input instanceof HTMLInputElement)) return;
        element.hidden = false;
        element.addEventListener("click", () => {
            const showing = input.type === "password";
            input.type = showing ? "text" : "password";
            element.setAttribute("aria-pressed", String(showing));
            element.setAttribute("aria-label", showing ? "Hide password" : "Show password");
        });
    });

    // Keep the mobile hero visible and avoid opening the on-screen keyboard on page load.
    const firstInput = page.querySelector("[data-auth-autofocus]");
    if (window.matchMedia("(min-width: 768px) and (pointer: fine)").matches && firstInput instanceof HTMLInputElement) {
        firstInput.focus({ preventScroll: true });
    }
})();
