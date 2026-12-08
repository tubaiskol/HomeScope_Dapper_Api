(() => {
    const dialog = document.querySelector("[data-admin-delete-dialog]");
    const message = dialog.querySelector("[data-admin-delete-message]");
    let trigger = null;

    document.addEventListener("click", event => {
        if (!(event.target instanceof Element)) {
            return;
        }

        const button = event.target.closest("button[data-confirm-delete]");
        if (!button?.form || dialog.open) {
            return;
        }

        trigger = button;
        message.textContent = button.dataset.confirmDelete;
        dialog.showModal();
    });

    function closeConfirmation(confirmed) {
        const button = trigger;
        trigger = null;
        dialog.close();

        if (confirmed) {
            button?.form?.requestSubmit();
        } else {
            button?.focus();
        }
    }

    dialog.addEventListener("submit", event => {
        event.preventDefault();
        closeConfirmation(event.submitter?.value === "confirm");
    });

    dialog.addEventListener("cancel", event => {
        event.preventDefault();
        closeConfirmation(false);
    });
})();
