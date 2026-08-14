const uploadButtons = document.querySelectorAll(".open-upload");

uploadButtons.forEach(button => {
    button.addEventListener("click", () => {
        window.location.href = "html/upload.html";
    });
});
