:root {
    --metin: #261d1a;
    --bordo: #6a2435;
    --cizgi: #e3ddd7;
    --serif: "Cormorant Garamond", Georgia, serif;
}

* { box-sizing: border-box; }
body { margin: 0; color: var(--metin); background: #fff; font: 1rem system-ui, sans-serif; }
a { color: inherit; text-decoration: none; }
a:focus-visible, button:focus-visible, [tabindex]:focus-visible { outline: 2px solid var(--bordo); outline-offset: 3px; }
button { font: inherit; cursor: pointer; }

.magaza-baslik {
    position: sticky;
    top: 0;
    z-index: 5;
    display: grid;
    grid-template-columns: 1fr auto 1fr;
    align-items: center;
    min-height: 76px;
    padding: 12px 4%;
    background: #fff;
    border-bottom: 1px solid var(--cizgi);
    transition: background-color .2s ease, color .2s ease;
}
.ana-sayfa .magaza-baslik { margin-bottom: -76px; }
.ana-sayfa .magaza-baslik:not(.kaydirildi):not(:hover):not(:focus-within) {
    color: #fff;
    background: linear-gradient(#251915a8, transparent);
    border-color: transparent;
}
.magaza-baslik .marka { grid-area: 1 / 2; text-align: center; }
.marka { display: inline-block; font: 2.55rem/1 var(--serif); letter-spacing: .16em; }
.marka span { display: block; margin-top: 7px; font: .62rem system-ui, sans-serif; letter-spacing: .34em; }
.menu { grid-area: 1 / 1; display: flex; flex-wrap: wrap; gap: 10px 18px; }
.menu a { font-size: .87rem; }
.menu a:hover, .menu [aria-current] { color: var(--bordo); text-decoration: underline; text-underline-offset: 5px; }

.sezon, .urun-kaydirici { position: relative; }
.sezon-seridi, .urun-seridi { display: flex; overflow-x: auto; scroll-snap-type: x mandatory; scrollbar-width: none; }
.sezon-seridi::-webkit-scrollbar, .urun-seridi::-webkit-scrollbar { display: none; }
.sezon-gorseli {
    flex: 0 0 100%;
    min-height: clamp(420px, 68svh, 680px);
    display: flex;
    align-items: center;
    padding: 96px 8% 45px;
    color: #fff;
    scroll-snap-align: start;
    background-color: #526680;
    background-size: cover;
    background-position: center;
}
.sezon-ana { background-image: linear-gradient(90deg, #1b110da8, transparent 78%), url("sezon_seckisi.png"); }
.sezon-kategoriler { background-image: linear-gradient(110deg, #26384d, #526680); }
.sezon-metin h1, .sezon-metin h2 { margin: 0 0 24px; font: clamp(2.2rem, 5.5vw, 5rem)/1 var(--serif); }
.sezon-metin a { display: inline-block; padding: 11px 20px; border: 1px solid currentColor; background: #21171555; }
.ok {
    position: absolute;
    z-index: 1;
    top: 50%;
    transform: translateY(-50%);
    width: 42px;
    height: 42px;
    padding: 0;
    border: 1px solid var(--cizgi);
    border-radius: 50%;
    color: var(--metin);
    background: #fffffff2;
    font: 1.65rem/1 system-ui, sans-serif;
}
.ok:disabled { opacity: .4; cursor: default; }
.ok.sol { left: 12px; }
.ok.sag { right: 12px; }
.noktalar { display: flex; position: absolute; bottom: 16px; left: 50%; transform: translateX(-50%); gap: 10px; }
.noktalar button { width: 14px; height: 14px; border-radius: 50%; border: 2px solid white; background: #fff; padding: 0; }
.noktalar [aria-current="true"] { background: var(--bordo); }

.kategoriler { display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 12px; margin: 18px 2% 0; }
.kategori {
    display: grid;
    place-items: center;
    min-height: 78px;
    padding: 14px 8px;
    text-align: center;
    border: 1px solid var(--cizgi);
    background: #f3f5f8;
}
.kategori:hover { background: #e8edf4; }
.kategori span { position: relative; z-index: 1; font: clamp(1.35rem, 3vw, 2.7rem)/1.1 var(--serif); }

.urunler { margin: 45px auto 64px; width: min(92%, 1120px); }
.urunler h1, .urunler h2 { display: flex; align-items: center; gap: 18px; margin: 0 0 22px; font: clamp(1.8rem, 3vw, 3rem)/1.12 var(--serif); }
.urunler h1::after, .urunler h2::after { content: ""; flex: 1; height: 1px; background: var(--cizgi); }
.urun-seridi { gap: 14px; }
.urun-karti { flex: 0 0 calc((100% - 42px) / 4); min-width: 0; scroll-snap-align: start; }
.urun-foto { display: grid; place-items: center; aspect-ratio: 4 / 5; background: #f4f0eb; color: #65564d; overflow: hidden; min-width: 0; }
.urun-foto img { display: block; width: 100%; height: 100%; min-height: 0; object-fit: contain; }
.urun-karti h3 { margin: 10px 0 4px; font: 1.06rem var(--serif); overflow-wrap: anywhere; }
.urun-karti p { margin: 0; color: var(--bordo); }
.urun-kaydirici .sol { left: -14px; }
.urun-kaydirici .sag { right: -14px; }
footer { border-top: 1px solid var(--cizgi); padding: 28px 5%; text-align: center; font: 1rem var(--serif); }
[hidden] { display: none !important; }

@media (max-width: 750px) {
    .magaza-baslik { grid-template-columns: 1fr; justify-items: center; gap: 10px; }
    .magaza-baslik .marka, .menu { grid-area: auto; }
    .menu { justify-content: center; }
    .ana-sayfa .magaza-baslik { margin-bottom: 0; }
    .ana-sayfa .magaza-baslik:not(.kaydirildi):not(:hover):not(:focus-within) { color: var(--metin); background: #fff; }
    .sezon-gorseli { min-height: 64svh; padding: 40px 16%; }
    .kategoriler { gap: 6px; margin-inline: 10px; }
    .kategori span { font-size: clamp(.9rem, 3.2vw, 1.5rem); }
    .urun-karti { flex-basis: calc((100% - 14px) / 2); }
    .urun-kaydirici .sol { left: 4px; }
    .urun-kaydirici .sag { right: 4px; }
}


footer nav { display: flex; justify-content: center; gap: 20px; margin-top: 12px; }

.sezon-seridi-baglanti {
    display: block;
    padding: 7px 12px;
    background: #101010;
    color: white;
    text-align: center;
    font-size: .78rem;
}
.kategori-listesi { padding: 0 clamp(14px, 1.6vw, 32px) 64px; }
.katalog-araclari, .katalog-kontrolleri, .katalog-gorunum, .katalog-urun-bilgi {
    display: flex;
    align-items: center;
    gap: 12px;
}
.katalog-araclari { justify-content: space-between; flex-wrap: wrap; padding: 14px 0 20px; }
.katalog-araclari h1 { margin: 0; font: 500 .95rem system-ui, sans-serif; }
.katalog-kontrolleri { flex-wrap: wrap; font-size: .83rem; }
.katalog-kontrolleri button, .katalog-kontrolleri select {
    background: white;
    border: 0;
    color: inherit;
    padding: 5px;
    font: inherit;
}
.katalog-gorunum { gap: 6px; border-left: 1px solid var(--cizgi); padding-left: 12px; }
.katalog-gorunum button[aria-pressed="true"] { text-decoration: underline; text-underline-offset: 4px; }
.katalog-izgara {
    display: grid;
    grid-template-columns: repeat(var(--sutun, 4), minmax(0, 1fr));
    gap: clamp(30px, 5vw, 88px) clamp(12px, 2.5vw, 48px);
}
.katalog-urun { min-width: 0; }
.katalog-urun .urun-foto { aspect-ratio: 15 / 19; background: #f2f2f2; overflow: hidden; }
.katalog-urun .urun-foto img { display: block; }
.katalog-urun-bilgi { justify-content: space-between; align-items: baseline; padding-top: 10px; flex-wrap: wrap; font-size: .83rem; }
.katalog-urun-bilgi h2 { margin: 0; font: inherit; overflow-wrap: anywhere; }
.katalog-urun-bilgi span { white-space: nowrap; }
.katalog-filtre { margin: 0 0 0 auto; width: min(100%, 390px); max-width: 100%; height: 100%; max-height: 100%; border: 0; padding: 24px; }
.katalog-filtre::backdrop { background: #0005; }
.katalog-filtre-baslik { display: flex; align-items: center; justify-content: space-between; }
.katalog-filtre h2 { margin: 0; font-size: 1.2rem; }
.katalog-filtre label { display: grid; gap: 6px; margin: 22px 0; }
.katalog-filtre input, .katalog-filtre button { padding: 8px; border: 1px solid var(--cizgi); background: #fff; font: inherit; }
.katalog-filtre button[value="uygula"] { background: #151515; color: white; border-color: #151515; }

@media (max-width: 750px) {
    .katalog-izgara { grid-template-columns: repeat(2, minmax(0, 1fr)); }
    .katalog-gorunum { display: none; }
}


/* Index.cshtml içindeki ilk vitrin kuralının ölçülerini günceller. */
html body.ana-sayfa .sezon-gorseli.sezon-ana {
    min-height: clamp(420px, 68svh, 680px);
    background-color: #526680;
    background-size: 100% 100%, auto 100%;
    background-position: center, right center;
    padding: 96px clamp(56px, 6vw, 120px) 48px;
}
html body.ana-sayfa .sezon-ana .sezon-metin h1 {
    margin: 0 0 20px;
    font-size: clamp(2.65rem, 5vw, 5rem);
}
.ana-sayfa .sezon-metin a {
    padding: 0 0 4px;
    border: 0;
    border-bottom: 1px solid currentColor;
    background: transparent;
}
.sezon .ok { width: 32px; height: 32px; }
@media (max-width: 750px) {
    html body.ana-sayfa .sezon-gorseli.sezon-ana {
        min-height: clamp(420px, 60svh, 560px);
        background-size: 100% 100%, 100% auto;
        background-position: center, center top;
        padding: 18px 13% 48px;
        align-items: end;
    }
    .ana-sayfa .sezon-kategoriler { min-height: clamp(420px, 60svh, 560px); }
}
