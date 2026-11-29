(() => {
    const get = id => document.getElementById(id);
    const magaza = document.querySelector("main");
    const sepetLink = get("luzde-sepet-baglanti");
    const teslimat = get("luzde-teslimat");
    const duzenle = get("luzde-teslimat-duzenle");
    const servis = get("luzde-siparis-servisi");
    if (!magaza || !sepetLink || !teslimat || !duzenle || !servis) return;

    const sepetAnahtari = "luzde-butik-sepet-v1";
    const eskiSiparisOnEki = "luzde-butik-siparis-v1:";
    const asamalar = ["Sipariş alındı", "Hazırlanıyor", "Kargoya verildi", "Teslim edildi"];
    const ornek = { numara: "LUZDE-1001", durum: 2, firma: "Örnek Kargo", takipNo: "000123456789" };
    const para = new Intl.NumberFormat("tr-TR", { style: "currency", currency: "TRY" });
    const toplamYaz = (adet, kurus) => adet + " ürün · " + para.format(kurus / 100);
    const takip = get("kargom-nerede");
    const onay = get("siparis-alindi");
    const link = get("luzde-kargo-link");
    const numaraAlani = get("luzde-kargo-numara");
    const onayDugmesi = get("luzde-siparis-onayla");
    const kapat = get("luzde-teslimat-kapat");
    const onayHata = get("luzde-siparis-hata");
    const takipMesaji = get("luzde-kargo-mesaj");
    const takipSonucu = get("luzde-kargo-sonuc");
    let sonIstek;
    let kaydedilenSiparis;
    let ekranSirasi = 0;

    link.hidden = false;
    magaza.after(onay, takip);
    duzenle.before(onayDugmesi, onayHata);
    onayDugmesi.hidden = false;

    teslimat.addEventListener("cancel", olay => {
        if (onayDugmesi.disabled) olay.preventDefault();
    });
    teslimat.addEventListener("close", () => { onayHata.textContent = ""; });
    duzenle.addEventListener("click", () => { onayHata.textContent = ""; });

    function istekKimligiOlustur() {
        const baytlar = crypto.getRandomValues(new Uint8Array(16));
        // UUID v4 sürüm ve varyant bitleri.
        baytlar[6] = (baytlar[6] & 0x0f) | 0x40;
        baytlar[8] = (baytlar[8] & 0x3f) | 0x80;
        const hex = Array.from(baytlar, bayt => bayt.toString(16).padStart(2, "0")).join("");
        return [hex.slice(0, 8), hex.slice(8, 12), hex.slice(12, 16), hex.slice(16, 20), hex.slice(20)].join("-");
    }

    onayDugmesi.addEventListener("click", async () => {
        if (!teslimat.open || get("luzde-teslimat-ozet").hidden || onayDugmesi.disabled) return;
        onayHata.textContent = "";
        onayDugmesi.disabled = duzenle.disabled = kapat.disabled = true;
        onayDugmesi.textContent = "Sipariş kaydediliyor…";
        try {
            const sepetMetni = localStorage.getItem(sepetAnahtari);
            const kayit = JSON.parse(sepetMetni || "[]");
            if (!Array.isArray(kayit) || kayit.length === 0) {
                onayHata.textContent = "Sepetin boş. Sepetine dönüp ürün ekle.";
                return;
            }
            const kalemler = kayit.map(kalem => {
                const eslesme = /^(\d+)\|([^|]*)$/.exec(kalem?.kimlik || "");
                return eslesme && { urunId: Number(eslesme[1]), beden: eslesme[2] || null, adet: kalem.adet };
            });
            if (kalemler.some(kalem => !kalem)) {
                onayHata.textContent = "Sepetindeki ürünleri yeniden seçip siparişi tekrar onayla.";
                return;
            }
            const adet = kayit.reduce((toplam, kalem) => toplam + kalem.adet, 0);
            const tutar = kayit.reduce((toplam, kalem) => toplam + kalem.kurus * kalem.adet, 0);
            if (toplamYaz(adet, tutar) !== get("luzde-teslimat-toplam").textContent) {
                onayHata.textContent = "Sepet güncellendi. Sepetine dönüp toplamı kontrol et.";
                return;
            }

            const teslimatBilgileri = new FormData(get("luzde-teslimat-form"));
            const istek = {
                adSoyad: teslimatBilgileri.get("adSoyad"),
                telefon: teslimatBilgileri.get("telefon"),
                adres: teslimatBilgileri.get("adres"),
                beklenenToplamKurus: tutar,
                kalemler
            };
            const icerik = JSON.stringify(istek);
            if (sonIstek?.icerik !== icerik) sonIstek = { icerik, id: istekKimligiOlustur() };
            const yanit = await fetch(servis.dataset.olustur, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    "RequestVerificationToken": servis.querySelector("input").value
                },
                body: JSON.stringify({ ...istek, istekId: sonIstek.id })
            });
            const siparis = await yanit.json().catch(() => null);
            if (!yanit.ok || !siparis?.numara) {
                onayHata.textContent = siparis?.mesaj || (yanit.status === 400
                    ? "Sayfayı yenileyip siparişi yeniden onayla."
                    : "Sipariş kaydedilemedi. Yeniden deneyebilirsin.");
                return;
            }

            kaydedilenSiparis = siparis;
            sonIstek = null;
            try {
                if (localStorage.getItem(sepetAnahtari) === sepetMetni) {
                    localStorage.removeItem(sepetAnahtari);
                    window.dispatchEvent(new StorageEvent("storage", { key: sepetAnahtari }));
                }
            } catch {
                // Sipariş kaydedildi. Tarayıcı depolaması sonuç sayfasını engellemesin.
            }
            teslimat.close();
            location.hash = "siparis-alindi/" + siparis.numara;
        } catch {
            onayHata.textContent = "Sipariş kaydına ulaşılamadı. Yeniden deneyebilirsin.";
        } finally {
            onayDugmesi.disabled = duzenle.disabled = kapat.disabled = false;
            onayDugmesi.textContent = "Siparişi Onayla";
        }
    });

    async function siparisOku(numara) {
        if (numara === ornek.numara) return ornek;
        if (/^LUZDE-[0-9A-F]{8}$/.test(numara)) {
            try {
                const eski = JSON.parse(localStorage.getItem(eskiSiparisOnEki + numara) || "null");
                return eski?.numara === numara && Number.isInteger(eski.durum) && asamalar[eski.durum]
                    ? eski : null;
            } catch {
                return null;
            }
        }
        if (!/^LUZDE-[0-9A-F]{24}$/.test(numara)) return null;

        const adres = new URL(servis.dataset.takip, location.href);
        adres.searchParams.set("numara", numara);
        const yanit = await fetch(adres, { cache: "no-store" });
        if (yanit.status === 404) return null;
        if (!yanit.ok) throw new Error("Sipariş sorgulanamadı.");
        return await yanit.json();
    }

    function takipGoster(siparis) {
        takipSonucu.hidden = false;
        get("luzde-kargo-sonuc-numara").textContent = siparis.numara;
        get("luzde-kargo-durum").textContent = asamalar[siparis.durum];
        get("luzde-kargo-adimlar").replaceChildren(...asamalar.map((ad, sira) => {
            const adim = document.createElement("li");
            const nokta = document.createElement("span");
            adim.className = "luzde-kargo-adim";
            nokta.className = "luzde-kargo-nokta";
            nokta.setAttribute("aria-hidden", "true");
            if (sira < siparis.durum) {
                adim.classList.add("tamam");
                nokta.textContent = "✓";
            } else if (sira === siparis.durum) {
                adim.classList.add("aktif");
                adim.setAttribute("aria-current", "step");
                nokta.textContent = "●";
            }
            adim.append(nokta, ad);
            return adim;
        }));
        get("luzde-kargo-firma-bilgi").hidden = siparis.durum < 2 || !(siparis.firma || siparis.takipNo);
        get("luzde-kargo-firma").textContent = siparis.firma || "—";
        get("luzde-kargo-takip-no").textContent = siparis.takipNo || "—";
    }

    async function ekranGoster() {
        const sira = ++ekranSirasi;
        const [ekran, kod = ""] = location.hash.slice(1).split("/");
        const onayIstendi = ekran === "siparis-alindi";
        const takipIstendi = ekran === "kargom-nerede";
        const siparisSayfasi = onayIstendi || takipIstendi;
        document.body.classList.toggle("luzde-kargo-acik", siparisSayfasi);
        magaza.hidden = siparisSayfasi;
        onay.hidden = true;
        takip.hidden = !siparisSayfasi;
        takipSonucu.hidden = true;
        takipMesaji.textContent = "";
        link.removeAttribute("aria-current");
        if (!siparisSayfasi) return;

        let numara = "";
        try { numara = decodeURIComponent(kod).trim().toUpperCase(); } catch { /* Geçersiz bağlantı. */ }
        numaraAlani.value = numara;
        link.setAttribute("aria-current", "page");
        if (!numara) {
            if (onayIstendi) takipMesaji.textContent = "Sipariş numarasını girip sorgula.";
            get("luzde-kargo-baslik").focus();
            return;
        }

        takipMesaji.textContent = "Sipariş sorgulanıyor…";
        try {
            const siparis = onayIstendi && kaydedilenSiparis?.numara === numara
                ? kaydedilenSiparis
                : await siparisOku(numara);
            if (sira !== ekranSirasi) return;
            takipMesaji.textContent = siparis ? "" : "Bu numaraya ait sipariş bulunamadı.";
            if (siparis && onayIstendi) {
                takip.hidden = true;
                onay.hidden = false;
                link.removeAttribute("aria-current");
                get("luzde-siparis-numara").querySelector("strong").textContent = siparis.numara;
                get("luzde-siparis-toplam").textContent = siparis.ozet ||
                    (siparis.adet == null ? "" : toplamYaz(siparis.adet, siparis.toplamKurus));
                get("luzde-takibe-git").href = "#kargom-nerede/" + siparis.numara;
                get("luzde-siparis-baslik").focus();
            } else {
                if (siparis) takipGoster(siparis);
                get("luzde-kargo-baslik").focus();
            }
        } catch {
            if (sira === ekranSirasi) takipMesaji.textContent = "Sipariş sorgulanamadı. Yeniden deneyebilirsin.";
        }
    }

    get("luzde-kargo-form").addEventListener("submit", olay => {
        olay.preventDefault();
        const hedef = "#kargom-nerede/" + encodeURIComponent(numaraAlani.value.trim().toUpperCase());
        if (location.hash === hedef) ekranGoster();
        else location.hash = hedef;
    });
    window.addEventListener("hashchange", ekranGoster);
    ekranGoster();
})();
