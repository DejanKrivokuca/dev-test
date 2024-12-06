export function onLoad() {
    const togglePassword = document.getElementById('togglePassword');
    const passwordInput = document.getElementById('passwordInput');

    togglePassword.addEventListener('click', function () {
        // Check current status of input field
        const type = passwordInput.getAttribute('type') === 'password' ? 'text' : 'password';
        passwordInput.setAttribute('type', type);

        // Change icon
        this.classList.toggle('fa-eye');
        this.classList.toggle('fa-eye-slash');
    });

    const togglePasswordConfirmation = document.getElementById('togglePasswordConfirmation');
    const passwordInputConfirmation = document.getElementById('passwordInputConfirmation');

    togglePasswordConfirmation.addEventListener('click', function () {
        // Check current status of input field
        const type = passwordInputConfirmation.getAttribute('type') === 'password' ? 'text' : 'password';
        passwordInputConfirmation.setAttribute('type', type);

        // Change icon
        this.classList.toggle('fa-eye');
        this.classList.toggle('fa-eye-slash');
    });
}

export function onUpdate() {
}

export function onDispose() {
}
