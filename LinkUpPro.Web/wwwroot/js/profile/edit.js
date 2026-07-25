document.addEventListener("DOMContentLoaded", function () {
    // 1. Mostrar/Ocultar contraseñas
    initPasswordToggle('toggle-current-password', 'profile-current-password', 'icon-current-password');
    initPasswordToggle('toggle-new-password', 'profile-new-password', 'icon-new-password');
    initPasswordToggle('toggle-confirm-password', 'profile-confirm-password', 'icon-confirm-password');

    // 2. Vista previa de imagen de perfil
    const fileInput = document.getElementById('profile-pic-input');
    const previewImg = document.getElementById('image-preview');

    if (fileInput && previewImg) {
        fileInput.addEventListener('change', function () {
            const file = this.files[0];
            if (file) {
                const reader = new FileReader();
                reader.onload = function (e) {
                    previewImg.src = e.target.result;
                }
                reader.readAsDataURL(file);
            }
        });
    }

    // 3. Medidor de fortaleza de nueva contraseña
    initPasswordStrengthMeter({
        passwordInputId: 'profile-new-password',
        strengthLabelId: 'strength-label',
        barIds: ['strength-bar-1', 'strength-bar-2', 'strength-bar-3'],
        reqIds: {
            length: 'req-length',
            upper: 'req-upper',
            lower: 'req-lower',
            number: 'req-number',
            special: 'req-special'
        }
    });
});
