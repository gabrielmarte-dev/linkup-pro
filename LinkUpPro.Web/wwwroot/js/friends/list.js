document.addEventListener("DOMContentLoaded", function () {
    const modal = document.getElementById('remove-modal');
    const modalFriendId = document.getElementById('modal-friend-id');
    const modalUsername = document.getElementById('modal-username');
    const cancelBtn = modal ? modal.querySelector('button[type="button"]') : null;

    window.confirmRemoveFriend = function (id, username) {
        if (modalFriendId && modalUsername && modal) {
            modalFriendId.value = id;
            modalUsername.innerText = '@' + username;
            modal.classList.remove('hidden');
        }
    };

    window.closeRemoveModal = function () {
        if (modal) {
            modal.classList.add('hidden');
        }
    };

    if (cancelBtn) {
        cancelBtn.addEventListener('click', closeRemoveModal);
    }
});
