"use strict";
// Server validation remains authoritative; only enhance focus and cancellation.
const errorSummary = document.querySelector("[data-focus-errors].validation-summary-errors, [data-focus-errors] .validation-summary-errors");
if (errorSummary) {
    const form = errorSummary.closest("form");
    const field = form?.querySelector("input.input-validation-error:not([type=hidden]), select.input-validation-error");
    (field || errorSummary).focus();
}
document.querySelectorAll("[data-cancel-baja]").forEach(button => {
    button.hidden = false;
    button.addEventListener("click", () => {
        const disclosure = button.closest("details");
        disclosure.open = false;
        disclosure.querySelector("summary").focus();
    });
});
document.querySelectorAll(".baja-confirmation").forEach(disclosure => {
    disclosure.addEventListener("keydown", event => {
        if (event.key === "Escape" && disclosure.open) {
            event.preventDefault();
            disclosure.open = false;
            disclosure.querySelector("summary").focus();
        }
    });
});
