import { busy } from "./login.js";

for (const form of document.querySelectorAll("form[data-confirm], form[data-save-form]")) {
    form.addEventListener("submit", event => {
        if (form.dataset.confirm && !window.confirm(form.dataset.confirm)) { event.preventDefault(); return; }
        if (!form.checkValidity()) return;
        // Disable only buttons; posted fields, antiforgery and RequestId remain intact.
        busy(form, true);
    });
}
window.addEventListener("pageshow", () => document.querySelectorAll("form").forEach(form => busy(form, false)));
document.querySelector("[data-menu-toggle]")?.addEventListener("click", event => {
    const button = event.currentTarget;
    const open = document.getElementById("sidebar").classList.toggle("open");
    button.setAttribute("aria-expanded", String(open));
});
document.addEventListener("keydown", event => {
    if(event.key === "Escape") {document.getElementById("sidebar")?.classList.remove("open");document.querySelector("[data-menu-toggle]")?.setAttribute("aria-expanded", "false");}
});
document.querySelector("[data-print]")?.addEventListener("click", () => window.print());
const stockType = document.querySelector("[data-stock-type]");
function updateStockHelp() {
    if (!stockType) return;
    const input = document.querySelector("[data-stock-quantity]");
    input.min = stockType.value === "Set" ? "0" : "1";
    document.querySelector("[data-stock-help]").textContent = stockType.value === "Set"
        ? "Set replaces the current stock with this exact quantity. Zero is allowed."
        : stockType.value === "Add" ? "Add increases the current stock by this quantity." : "Subtract reduces the current stock by this quantity. Stock cannot become negative.";
}
stockType?.addEventListener("change", updateStockHelp); updateStockHelp();

const themeButtons = [...document.querySelectorAll("[data-theme-choice]")];
function applyTheme(value, persist = false) {
    const theme = value === "dark" ? "dark" : "light";
    document.documentElement.classList.toggle("theme-dark", theme === "dark");
    themeButtons.forEach(button => button.setAttribute("aria-pressed", String(button.dataset.themeChoice === theme)));
    if (persist) localStorage.setItem("solvix-web-theme", theme);
}
themeButtons.forEach(button => button.addEventListener("click", () => applyTheme(button.dataset.themeChoice, true)));
applyTheme(document.documentElement.classList.contains("theme-dark") ? "dark" : localStorage.getItem("solvix-web-theme") || "light");

document.querySelectorAll("[data-copy-link]").forEach(button => button.addEventListener("click", async () => {
    const input = document.querySelector(button.dataset.copyLink);
    const status = document.querySelector("[data-copy-status]");
    if (!(input instanceof HTMLInputElement) || !status) return;
    try {
        await navigator.clipboard.writeText(input.value);
        status.textContent = "Server link copied.";
    } catch {
        input.focus();
        input.select();
        status.textContent = "Copy was blocked by the browser. The link is selected so you can copy it manually.";
    }
}));
