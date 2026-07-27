document.addEventListener("DOMContentLoaded", function () {
    // Alternar formulario de respuesta
    window.toggleReplyForm = function (commentId) {
        const form = document.getElementById("reply-form-" + commentId);
        if (form) {
            form.classList.toggle("hidden");
            const textarea = form.querySelector("textarea");
            if (textarea && !form.classList.contains("hidden")) {
                textarea.focus();
            }
        }
    };

    // Alternar formulario de edicion de comentario
    window.toggleEditForm = function (commentId) {
        const textDiv = document.getElementById("comment-text-" + commentId);
        const formDiv = document.getElementById("edit-form-" + commentId);
        if (textDiv && formDiv) {
            textDiv.classList.toggle("hidden");
            formDiv.classList.toggle("hidden");
            const textarea = formDiv.querySelector("textarea");
            if (textarea && !formDiv.classList.contains("hidden")) {
                textarea.focus();
            }
        }
    };
});
