document.addEventListener("DOMContentLoaded", function () {
    // 1. Mostrar/Ocultar contraseñas
    initPasswordToggle('toggle-password-1', 'reset-password', 'eye-icon-1');
    initPasswordToggle('toggle-password-2', 'reset-confirm-password', 'eye-icon-2');

    // 2. Medidor de fortaleza de contraseña
    initPasswordStrengthMeter({
        passwordInputId: 'reset-password',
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
