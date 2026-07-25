document.addEventListener("DOMContentLoaded", function () {
    // 1. Mostrar/Ocultar contraseñas
    initPasswordToggle('toggle-password-1', 'register-password', 'eye-icon-1');
    initPasswordToggle('toggle-password-2', 'register-confirm-password', 'eye-icon-2');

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
            } else {
                previewImg.src = "/uploads/profiles/default.png";
            }
        });
    }

    // 3. Medidor de fortaleza de contraseña
    initPasswordStrengthMeter({
        passwordInputId: 'register-password',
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
