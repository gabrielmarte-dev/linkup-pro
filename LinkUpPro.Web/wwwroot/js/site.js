function initPasswordToggle(toggleButtonId, passwordInputId, eyeIconId) {
    const toggleBtn = document.getElementById(toggleButtonId);
    const passwordInput = document.getElementById(passwordInputId);
    const icon = document.getElementById(eyeIconId);

    if (toggleBtn && passwordInput && icon) {
        toggleBtn.addEventListener('click', function () {
            if (passwordInput.type === 'password') {
                passwordInput.type = 'text';
                icon.classList.remove('ph-eye');
                icon.classList.add('ph-eye-slash');
            } else {
                passwordInput.type = 'password';
                icon.classList.remove('ph-eye-slash');
                icon.classList.add('ph-eye');
            }
        });
    }
}

function initPasswordStrengthMeter(config) {
    const passInput = document.getElementById(config.passwordInputId);
    const strengthLabel = document.getElementById(config.strengthLabelId);
    const bar1 = document.getElementById(config.barIds[0]);
    const bar2 = document.getElementById(config.barIds[1]);
    const bar3 = document.getElementById(config.barIds[2]);

    const reqLength = document.getElementById(config.reqIds.length);
    const reqUpper = document.getElementById(config.reqIds.upper);
    const reqLower = document.getElementById(config.reqIds.lower);
    const reqNumber = document.getElementById(config.reqIds.number);
    const reqSpecial = document.getElementById(config.reqIds.special);

    if (passInput && strengthLabel && bar1 && bar2 && bar3) {
        passInput.addEventListener('input', function () {
            const val = this.value;
            
            const checks = {
                length: val.length >= 8,
                upper: /[A-Z]/.test(val),
                lower: /[a-z]/.test(val),
                number: /\d/.test(val),
                special: /[^\da-zA-Z]/.test(val)
            };

            updateCheckUI(reqLength, checks.length);
            updateCheckUI(reqUpper, checks.upper);
            updateCheckUI(reqLower, checks.lower);
            updateCheckUI(reqNumber, checks.number);
            updateCheckUI(reqSpecial, checks.special);

            const score = Object.values(checks).filter(Boolean).length;

            bar1.className = "h-full w-1/3 bg-slate-200 transition-colors duration-300";
            bar2.className = "h-full w-1/3 bg-slate-200 transition-colors duration-300";
            bar3.className = "h-full w-1/3 bg-slate-200 transition-colors duration-300";

            if (val.length === 0) {
                strengthLabel.innerText = "Ninguna";
                strengthLabel.className = "font-bold text-slate-400";
            } else if (score <= 2) {
                strengthLabel.innerText = "Débil";
                strengthLabel.className = "font-bold text-red-500";
                bar1.classList.add("bg-red-500");
                bar1.classList.remove("bg-slate-200");
            } else if (score <= 4) {
                strengthLabel.innerText = "Media";
                strengthLabel.className = "font-bold text-amber-500";
                bar1.classList.add("bg-amber-500");
                bar1.classList.remove("bg-slate-200");
                bar2.classList.add("bg-amber-500");
                bar2.classList.remove("bg-slate-200");
            } else {
                strengthLabel.innerText = "Fuerte";
                strengthLabel.className = "font-bold text-emerald-500";
                bar1.classList.add("bg-emerald-500");
                bar1.classList.remove("bg-slate-200");
                bar2.classList.add("bg-emerald-500");
                bar2.classList.remove("bg-slate-200");
                bar3.classList.add("bg-emerald-500");
                bar3.classList.remove("bg-slate-200");
            }
        });
    }

    function updateCheckUI(element, met) {
        if (!element) return;
        const icon = element.querySelector('i');
        if (!icon) return;

        if (met) {
            element.className = "flex items-center gap-1 text-emerald-600 font-medium transition-colors";
            icon.className = "ph-bold ph-check text-[10px]";
        } else {
            element.className = "flex items-center gap-1 text-slate-400 transition-colors";
            icon.className = "ph-bold ph-circle text-[8px]";
        }
    }
}
