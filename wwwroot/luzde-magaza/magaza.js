const magazaBaslik = document.querySelector(".ana-sayfa .magaza-baslik");

if (magazaBaslik) {
    function basligiGuncelle() {
        magazaBaslik.classList.toggle("kaydirildi", window.scrollY > 24);
    }

    window.addEventListener("scroll", basligiGuncelle, { passive: true });
    basligiGuncelle();
}

for (const kaydirici of document.querySelectorAll("[data-kaydirici]")) {
    const serit = kaydirici.querySelector("[data-serit]");
    if (!serit) continue;

    const oklar = [...kaydirici.querySelectorAll("[data-yon]")];
    const noktalar = [...kaydirici.querySelectorAll("[data-sira]")];
    const hareket = window.matchMedia("(prefers-reduced-motion: reduce)");

    function durumuGuncelle() {
        const kalan = serit.scrollWidth - serit.clientWidth;
        for (const ok of oklar) {
            ok.hidden = kalan <= 1;
            ok.disabled = ok.dataset.yon === "-1" ? serit.scrollLeft <= 1 : serit.scrollLeft >= kalan - 1;
        }

        const aktif = Math.round(serit.scrollLeft / Math.max(serit.clientWidth, 1));
        for (const nokta of noktalar) {
            nokta.setAttribute("aria-current", String(Number(nokta.dataset.sira) === aktif));
        }
    }

    for (const ok of oklar) {
        ok.addEventListener("click", () => {
            serit.scrollBy({ left: Number(ok.dataset.yon) * serit.clientWidth,
                behavior: hareket.matches ? "instant" : "smooth" });
        });
    }

    for (const nokta of noktalar) {
        nokta.addEventListener("click", () => {
            serit.scrollTo({ left: Number(nokta.dataset.sira) * serit.clientWidth,
                behavior: hareket.matches ? "instant" : "smooth" });
        });
    }

    serit.addEventListener("scroll", durumuGuncelle, { passive: true });
    new ResizeObserver(durumuGuncelle).observe(serit);
    durumuGuncelle();
}

const katalog = document.querySelector("[data-katalog]");

if (katalog) {
    const izgara = katalog.querySelector("[data-izgara]");
    const urunler = [...izgara.querySelectorAll("[data-fiyat]")];
    const sirala = katalog.querySelector("[data-sirala]");
    const filtre = katalog.querySelector("dialog");
    const form = filtre.querySelector("form");
    const altFiyat = form.elements.enDusuk;
    const ustFiyat = form.elements.enYuksek;
    const sonuc = katalog.querySelector("[data-sonuc]");
    let enDusuk = 0;
    let enYuksek = Infinity;

    function listeyiGuncelle() {
        const sirali = [...urunler];
        if (sirala.value !== "yeni") {
            const yon = sirala.value === "artan" ? 1 : -1;
            sirali.sort((a, b) => yon * (Number(a.dataset.fiyat) - Number(b.dataset.fiyat)));
        }

        for (const urun of sirali) {
            const fiyat = Number(urun.dataset.fiyat);
            urun.hidden = fiyat < enDusuk || fiyat > enYuksek;
            izgara.append(urun);
        }

        sonuc.hidden = urunler.some(urun => !urun.hidden);
    }

    katalog.querySelector("[data-filtre-ac]").addEventListener("click", () => {
        altFiyat.value = enDusuk === 0 ? "" : enDusuk;
        ustFiyat.value = enYuksek === Infinity ? "" : enYuksek;
        ustFiyat.setCustomValidity("");
        filtre.showModal();
    });
    form.addEventListener("input", () => ustFiyat.setCustomValidity(""));
    form.addEventListener("reset", () => ustFiyat.setCustomValidity(""));
    form.addEventListener("submit", event => {
        if (event.submitter?.value !== "uygula") return;

        const yeniAlt = altFiyat.valueAsNumber;
        const yeniUst = ustFiyat.valueAsNumber;
        if (Number.isFinite(yeniAlt) && Number.isFinite(yeniUst) && yeniUst < yeniAlt) {
            event.preventDefault();
            ustFiyat.setCustomValidity("En yüksek fiyat, en düşük fiyattan küçük olamaz.");
            ustFiyat.reportValidity();
            return;
        }

        enDusuk = Number.isFinite(yeniAlt) ? yeniAlt : 0;
        enYuksek = Number.isFinite(yeniUst) ? yeniUst : Infinity;
        listeyiGuncelle();
    });
    sirala.addEventListener("change", listeyiGuncelle);

    const gorunumler = [...katalog.querySelectorAll("[data-sutun]")];
    for (const dugme of gorunumler) {
        dugme.addEventListener("click", () => {
            izgara.style.setProperty("--sutun", dugme.dataset.sutun);
            for (const secenek of gorunumler) {
                secenek.setAttribute("aria-pressed", String(secenek === dugme));
            }
        });
    }

    listeyiGuncelle();
}
