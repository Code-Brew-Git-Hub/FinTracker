const EYE_OPEN_SVG = `
    <svg viewBox="0 0 24 24" fill="none" aria-hidden="true">
        <path d="M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7S2 12 2 12Z" stroke="currentColor" stroke-width="2"/>
        <circle cx="12" cy="12" r="3" stroke="currentColor" stroke-width="2"/>
    </svg>`;

const EYE_CLOSED_SVG = `
    <svg viewBox="0 0 24 24" fill="none" aria-hidden="true">
        <path d="M3 3l18 18" stroke="currentColor" stroke-width="2" stroke-linecap="round"/>
        <path d="M10.58 10.58A3 3 0 0 0 12 15a3 3 0 0 0 2.42-4.42M9.9 4.24A10.9 10.9 0 0 1 12 4c6.5 0 10 7 10 7a18.2 18.2 0 0 1-4.07 5.18M6.11 6.11A18.2 18.2 0 0 0 2 12s3.5 7 10 7a10.9 10.9 0 0 0 2.76-.37" stroke="currentColor" stroke-width="2" stroke-linecap="round"/>
    </svg>`;

function initPasswordToggles() {
    document.querySelectorAll(".auth-form__toggle-password").forEach(button => {
        button.addEventListener("click", () => {
            const input = document.getElementById(button.dataset.target);
            if (!input) return;

            const isPassword = input.type === "password";
            input.type = isPassword ? "text" : "password";
            button.innerHTML = isPassword ? EYE_CLOSED_SVG : EYE_OPEN_SVG;
            button.setAttribute("aria-label", isPassword ? "Скрыть пароль" : "Показать пароль");
        });
    });
}

function setFieldError(input, errorEl, message) {
    if (message) {
        input.classList.add("auth-form__input--error");
        errorEl.textContent = message;
    } else {
        input.classList.remove("auth-form__input--error");
        errorEl.textContent = "";
    }
}

function isValidEmail(value) {
    return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value);
}

async function submitAccount(form, action, data, destination, label) {
    const button = form.querySelector(".auth-form__submit");
    const error = form.querySelector("#passwordError");
    try {
        const response = await fetch("/api/User/" + action, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(data)
        });
        if (response.ok) {
            window.location.assign(destination);
            return;
        }
        error.textContent = response.status === 429
            ? "Слишком много попыток. Попробуйте позже."
            : action === "login" ? "Не удалось войти. Проверьте email и пароль."
            : "Не удалось создать аккаунт. Проверьте данные регистрации.";
    } catch {
        error.textContent = "Нет связи с сервером. Попробуйте ещё раз.";
    }
    button.disabled = false;
    button.textContent = label;
}

function initRegisterForm() {
    const form = document.getElementById("registerForm");
    if (!form) return;

    const fields = {
        name: {
            input: form.querySelector("#name"),
            error: form.querySelector("#nameError"),
            validate: value => {
                if (!value.trim()) return "Введите имя";
                if (value.trim().length < 3 || value.trim().length > 15) return "Имя должно содержать от 3 до 15 символов";
                return "";
            }
        },
        email: {
            input: form.querySelector("#email"),
            error: form.querySelector("#emailError"),
            validate: value => {
                if (!value.trim()) return "Введите email";
                if (!isValidEmail(value.trim())) return "Некорректный email";
                return "";
            }
        },
        password: {
            input: form.querySelector("#password"),
            error: form.querySelector("#passwordError"),
            validate: value => {
                if (!value) return "Придумайте пароль";
                if (value.length < 8 || value.length > 32) return "Пароль должен содержать от 8 до 32 символов";
                return "";
            }
        },
        passwordConfirm: {
            input: form.querySelector("#passwordConfirm"),
            error: form.querySelector("#passwordConfirmError"),
            validate: value => {
                const password = form.querySelector("#password").value;
                if (!value) return "Повторите пароль";
                if (value !== password) return "Пароли не совпадают";
                return "";
            }
        }
    };

    const termsCheckbox = form.querySelector("#terms");
    const termsError = form.querySelector("#termsError");

    Object.values(fields).forEach(({ input, error, validate }) => {
        input.addEventListener("input", () => {
            setFieldError(input, error, validate(input.value));
        });

        input.addEventListener("blur", () => {
            setFieldError(input, error, validate(input.value));
        });
    });

    termsCheckbox.addEventListener("change", () => {
        termsError.textContent = termsCheckbox.checked ? "" : "Необходимо принять условия";
    });

    form.addEventListener("submit", async event => {
        event.preventDefault();

        let isValid = true;

        Object.values(fields).forEach(({ input, error, validate }) => {
            const message = validate(input.value);
            setFieldError(input, error, message);
            if (message) isValid = false;
        });

        if (!termsCheckbox.checked) {
            termsError.textContent = "Необходимо принять условия";
            isValid = false;
        } else {
            termsError.textContent = "";
        }

        if (!isValid) return;

        const submitBtn = form.querySelector(".auth-form__submit");
        submitBtn.disabled = true;
        submitBtn.textContent = "Создание…";

        await submitAccount(form, "register", {
            userName: fields.name.input.value.trim(),
            email: fields.email.input.value.trim(),
            password: fields.password.input.value
        }, "login.html", "Зарегистрироваться");
    });
}

function initLoginForm() {
    const form = document.getElementById("loginForm");
    if (!form) return;

    const emailInput = form.querySelector("#email");
    const passwordInput = form.querySelector("#password");
    const emailError = form.querySelector("#emailError");
    const passwordError = form.querySelector("#passwordError");

    form.addEventListener("submit", async event => {
        event.preventDefault();

        let isValid = true;

        if (!emailInput.value.trim()) {
            setFieldError(emailInput, emailError, "Введите email");
            isValid = false;
        } else if (!isValidEmail(emailInput.value.trim())) {
            setFieldError(emailInput, emailError, "Некорректный email");
            isValid = false;
        } else {
            setFieldError(emailInput, emailError, "");
        }

        if (!passwordInput.value) {
            setFieldError(passwordInput, passwordError, "Введите пароль");
            isValid = false;
        } else {
            setFieldError(passwordInput, passwordError, "");
        }

        if (!isValid) return;

        const submitBtn = form.querySelector(".auth-form__submit");
        submitBtn.disabled = true;
        submitBtn.textContent = "Вход…";

        await submitAccount(form, "login", {
            email: emailInput.value.trim(),
            password: passwordInput.value
        }, "../index.html", "Войти");
    });
}

initPasswordToggles();
initRegisterForm();
initLoginForm();
