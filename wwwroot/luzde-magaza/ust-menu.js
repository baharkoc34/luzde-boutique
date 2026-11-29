(() => {
    const arama = document.getElementById("luzde-arama");
    document.getElementById("luzde-arama-ac")?.addEventListener("click", () => {
        if (!arama || arama.open) return;
        document.querySelectorAll("[data-magaza-menu] .ust-menu details[open]").forEach(menu => { menu.open = false; });
        arama.showModal();
    });

    document.querySelectorAll("[data-parola-goster]").forEach(dugme => {
        const parola = document.getElementById(dugme.getAttribute("aria-controls"));
        if (!parola) return;
        dugme.addEventListener("click", () => {
            const goster = parola.type === "password";
            parola.type = goster ? "text" : "password";
            dugme.setAttribute("aria-pressed", String(goster));
        });
    });
})();
