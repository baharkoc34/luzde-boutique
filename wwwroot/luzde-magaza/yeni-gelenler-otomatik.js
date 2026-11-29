(() => {
    const bolum = document.querySelector("[data-yeni-gelenler]");
    const serit = bolum?.querySelector("[data-serit]");
    if (!serit || serit.children.length < 2) return;

    const urunler = Array.from(serit.children);
    const tampon = 9;
    let baslangic = 0;
    let tur = 0;
    let adim = 0;
    let konum = 0;
    let sonYazilan = 0;
    let sonZaman = 0;
    let dokunuyor = false;
    let elleKaydirmaSonu = 0;

    function kopyaOlustur(sira) {
        const kart = urunler[(sira % urunler.length + urunler.length) % urunler.length].cloneNode(true);
        kart.setAttribute("aria-hidden", "true");
        for (const oge of kart.querySelectorAll("a, button, [tabindex]")) {
            oge.tabIndex = -1;
        }
        return kart;
    }

    const onceki = Array.from({ length: tampon }, (_, i) => kopyaOlustur(i - tampon));
    const sonraki = Array.from({ length: tampon }, (_, i) => kopyaOlustur(i));
    serit.prepend(...onceki);
    serit.append(...sonraki);

    function konumaGit(x) {
        if (tur <= 0) return;
        const mesafe = x - baslangic;
        konum = baslangic + ((mesafe % tur) + tur) % tur;
        serit.scrollLeft = Math.round(konum);
        sonYazilan = serit.scrollLeft;
    }

    function olc() {
        const yeniTur = sonraki[0].offsetLeft - urunler[0].offsetLeft;
        if (!yeniTur) return;
        const oran = tur ? (konum - baslangic) / tur : 0;
        baslangic = urunler[0].offsetLeft - onceki[0].offsetLeft;
        tur = yeniTur;
        adim = urunler[1].offsetLeft - urunler[0].offsetLeft;
        konumaGit(baslangic + oran * tur);
    }

    function oynat(zaman) {
        const gecen = sonZaman ? Math.min(zaman - sonZaman, 40) : 0;
        sonZaman = zaman;

        if (serit.scrollLeft !== sonYazilan) {
            konum = sonYazilan = serit.scrollLeft;
        }
        if (tur && !dokunuyor && zaman >= elleKaydirmaSonu && serit.clientWidth > 0) {
            konumaGit(konum + gecen * adim / 2400);
        }
        requestAnimationFrame(oynat);
    }

    serit.addEventListener("touchstart", () => { dokunuyor = true; }, { passive: true });
    function dokunusuBitir(olay) {
        dokunuyor = olay.touches.length > 0;
        elleKaydirmaSonu = performance.now() + 150;
    }
    serit.addEventListener("touchend", dokunusuBitir, { passive: true });
    serit.addEventListener("touchcancel", dokunusuBitir, { passive: true });
    serit.addEventListener("wheel", () => {
        elleKaydirmaSonu = performance.now() + 120;
    }, { passive: true });

    for (const ok of bolum.querySelectorAll("[data-yon]")) {
        ok.disabled = false;
        ok.addEventListener("click", () => {
            konumaGit(serit.scrollLeft + Number(ok.dataset.yon) * adim);
        });
    }

    olc();
    new ResizeObserver(olc).observe(serit);
    requestAnimationFrame(oynat);
})();
