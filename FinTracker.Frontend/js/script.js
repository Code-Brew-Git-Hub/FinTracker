const uploadButtons = document.querySelectorAll(".open-upload");

uploadButtons.forEach(button => {
    button.addEventListener("click", () => {
        window.location.href = "/html/upload.html";
    });
});

async function showAccountAction() {
    const profile = document.querySelector('a[href="html/login.html"]');
    if (!profile) return;
    const response = await fetch("/api/User/me");
    if (!response.ok) return;
    profile.textContent = "Выйти";
    profile.setAttribute("aria-label", "Выйти");
    profile.addEventListener("click", async event => {
        event.preventDefault();
        const result = await fetch("/api/User/logout", { method: "POST" });
        if (result.ok || result.status === 401) window.location.assign(profile.href);
        else alert("Не удалось выйти. Попробуйте ещё раз.");
    });
}
showAccountAction().catch(() => console.warn("Не удалось проверить сеанс."));
