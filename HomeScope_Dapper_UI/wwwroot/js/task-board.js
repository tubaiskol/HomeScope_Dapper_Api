const taskPage = document.querySelector("[data-task-page]");
const taskBoard = taskPage?.querySelector("[data-task-board]");

if (taskBoard) {
    let draggedCard = null;
    let submitting = false;
    const columns = taskBoard.querySelectorAll("[data-task-column]");

    function clearDrag() {
        draggedCard?.classList.remove("opacity-50");
        columns.forEach(column => column.classList.remove("task-drop-target"));
        draggedCard = null;
    }

    taskPage.addEventListener("submit", event => {
        if (submitting || (event.target.matches("[data-task-delete]") && !window.confirm("Delete this task?"))) {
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
        if (!handle || !event.dataTransfer) {
            return;
        }

        draggedCard = handle.closest("[data-task-card]");
        event.dataTransfer.effectAllowed = "move";
        event.dataTransfer.setData("text/plain", "task");
        event.dataTransfer.setDragImage(draggedCard, 16, 16);
        draggedCard.classList.add("opacity-50");
    });
    taskBoard.addEventListener("dragend", clearDrag);

    columns.forEach(column => {
        column.addEventListener("dragover", event => {
            if (!draggedCard || column.dataset.taskColumn === draggedCard.dataset.taskStatus) {
                return;
            }

            event.preventDefault();
            event.dataTransfer.dropEffect = "move";
            column.classList.add("task-drop-target");
        });

        column.addEventListener("dragleave", event => {
            if (!column.contains(event.relatedTarget)) {
                column.classList.remove("task-drop-target");
            }
        });

        column.addEventListener("drop", event => {
            if (!draggedCard || column.dataset.taskColumn === draggedCard.dataset.taskStatus) {
                return;
            }

            event.preventDefault();
            const checkbox = draggedCard.querySelector("[data-task-checkbox]");
            checkbox.checked = column.dataset.taskColumn === "true";
            clearDrag();
            checkbox.form.requestSubmit();
        });
    });
}
