document.addEventListener("DOMContentLoaded", function () {
    // Control de seleccion multimedia en creacion y edicion
    const contentTypeSelect = document.getElementById("NewPostContentType") || document.getElementById("ContentType");
    const imageGroup = document.getElementById("image-upload-group");
    const videoGroup = document.getElementById("video-url-group");
    const imageInput = document.getElementById("NewPostImageFile") || document.getElementById("NewImageFile");
    const videoInput = document.getElementById("NewPostYouTubeUrl") || document.getElementById("YouTubeUrl");

    function toggleFields() {
        if (!contentTypeSelect) return;
        if (contentTypeSelect.value === "1") { // Image
            if (imageGroup) imageGroup.classList.remove("hidden");
            if (videoGroup) videoGroup.classList.add("hidden");
            if (videoInput) videoInput.value = "";
        } else if (contentTypeSelect.value === "2") { // Video
            if (imageGroup) imageGroup.classList.add("hidden");
            if (videoGroup) videoGroup.classList.remove("hidden");
            if (imageInput) imageInput.value = "";
        }
    }

    if (contentTypeSelect) {
        contentTypeSelect.addEventListener("change", toggleFields);
        toggleFields();
    }

    // Modal de eliminacion logica de publicacion
    const deleteModal = document.getElementById("delete-post-modal");
    const deleteForm = document.getElementById("delete-post-form");
    const cancelDeleteBtn = document.getElementById("cancel-delete-btn");

    window.confirmDeletePost = function (postId) {
        if (deleteModal && deleteForm) {
            deleteForm.action = "/Posts/Delete/" + postId;
            deleteModal.classList.remove("hidden");
        }
    };

    if (cancelDeleteBtn && deleteModal) {
        cancelDeleteBtn.addEventListener("click", function () {
            deleteModal.classList.add("hidden");
        });
    }
});
