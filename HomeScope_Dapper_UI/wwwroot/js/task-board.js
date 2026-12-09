const taskPage = document.querySelector("[data-task-page]");
const taskBoard = taskPage?.querySelector("[data-task-board]");

if (taskBoard) {
    let draggedCard = null;
    let submitting = false;
    function clearDrag() {
        draggedCard?.classList.remove("opacity-50");
        taskBoard.querySelectorAll(".task-drop-target").forEach(column => column.classList.remove("task-drop-target"));
        draggedCard = null;
        taskBoard.removeAttribute("data-live-busy");
        taskBoard.dispatchEvent(new Event("live-region-ready"));
    }

    taskPage.addEventListener("submit", event => {
        if (submitting) {
            event.preventDefault();
            return;
        }

        submitting = true;
    });

    window.addEventListener("pageshow", () => {
        submitting = false;
        clearDrag();
    });

    taskBoard.addEventListener("change", event => {
        if (event.target.matches("[data-task-checkbox]")) {
            event.target.form.requestSubmit();
        }
    });

    taskBoard.addEventListener("dragstart", event => {
        const handle = event.target.closest("[data-task-drag-handle]");
        const card = handle?.closest("[data-task-card]");
        if (!card || !event.dataTransfer) {
            return;
        }

        draggedCard = card;
        taskBoard.setAttribute("data-live-busy", "");
        event.dataTransfer.effectAllowed = "move";
        event.dataTransfer.setData("text/plain", "task");
        event.dataTransfer.setDragImage(draggedCard, 16, 16);
        draggedCard.classList.add("opacity-50");
    });
    taskBoard.addEventListener("dragend", clearDrag);

    taskBoard.addEventListener("dragover", event => {
        const column = event.target.closest("[data-task-column]");
        if (!column || !draggedCard || column.dataset.taskColumn === draggedCard.dataset.taskStatus) {
            return;
        }

        event.preventDefault();
        event.dataTransfer.dropEffect = "move";
        column.classList.add("task-drop-target");
    });

    taskBoard.addEventListener("dragleave", event => {
        const column = event.target.closest("[data-task-column]");
        if (column && !column.contains(event.relatedTarget)) {
            column.classList.remove("task-drop-target");
        }
    });

    taskBoard.addEventListener("drop", event => {
        const column = event.target.closest("[data-task-column]");
        if (!column || !draggedCard || column.dataset.taskColumn === draggedCard.dataset.taskStatus) {
            return;
        }

        event.preventDefault();
        const checkbox = draggedCard.querySelector("[data-task-checkbox]");
        checkbox.checked = column.dataset.taskColumn === "true";
        clearDrag();
        checkbox.form.requestSubmit();
    });
}
