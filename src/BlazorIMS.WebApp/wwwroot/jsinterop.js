function PerventFormSubmission(formId) {
    const form = document.getElementById(formId);
    if (!form) {
        return;
    }

    form.addEventListener("keydown", function (event) {
        if (event.key === "Enter" && event.target.tagName === "INPUT") {
            event.preventDefault();
        }
    });
}