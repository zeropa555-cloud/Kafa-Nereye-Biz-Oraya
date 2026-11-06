// Kafa Nereye Biz Oraya — Topluluk bölümleri (Unity Cloud Code betiği, adı: topluluk)
// Community levels (Unity Cloud Code script, name: topluluk)
//
// Kurulum — Setup: Unity Cloud Dashboard > Cloud Code > Scripts > Create script
//   Ad / Name: topluluk   ·   Parametre / Parameter: istek (String, zorunlu / required)
//   Bu dosyanın tamamını yapıştır, Save, Publish. — Paste this whole file, Save, Publish.
//
// Veri — Data: bölümler tek bir özel kayıtta (oyuncular okuyamaz/yazamaz, sadece bu betik);
// her oyuncunun beğeni/şikayet listesi korumalı oyuncu verisinde (oyuncu okur ama değiştiremez).
// Levels live in one private custom item (only this script can touch it); each player's likes/reports
// are protected player data (readable by the player, not writable), so likes can't be faked.

const { DataApi } = require("@unity-services/cloud-save-1.4");
const { PlayerNamesApi } = require("@unity-services/player-names-1.0");

const KAYIT = "topluluk";          // özel kayıt kimliği — private custom item id
const ANAHTAR = "bolumler";        // bölüm listesi anahtarı — level list key
const EN_COK_TOPLAM = 300;         // listede en çok bölüm — max levels stored
const KISI_BASI = 3;               // oyuncu başı en çok bölüm — max levels per player
const SIKAYET_SINIRI = 3;          // bu kadar şikayette liste dışı — hidden after this many reports
const LISTE_BOY = 30;              // her sekmede en çok — max per tab

// Kısa küfür listesi (TR + EN); harf benzerleri düzeltilip aranır — Short profanity list; checked after normalising look-alikes
const KUFUR = ["amk", "aq", "orospu", "oç", "sik", "yarak", "piç", "göt", "pezevenk", "ibne", "kahpe", "fuck", "shit", "bitch", "dick", "cunt", "nigger", "fag"];

function normal(s) {
  return s.toLocaleLowerCase("tr-TR")
    .replace(/[0@]/g, "o").replace(/[1!|]/g, "i").replace(/3/g, "e").replace(/4/g, "a").replace(/[5$]/g, "s").replace(/7/g, "t")
    .replace(/[^a-zçğıöşü]/g, "");
}
function kufurlu(s) {
  const n = normal(s);
  const kelimeler = s.toLocaleLowerCase("tr-TR").split(/[^a-zçğıöşü0-9@!$|]+/).map(normal);
  return KUFUR.some(k => k.length <= 3 ? kelimeler.includes(k) : n.includes(k));
}

// Atölye kodu doğrulama: KN1- + base64url, sağlama baytı (C# AtolyeVeri.Coz ile aynı) — Validate workshop code (same checksum as C#)
function kodGecerli(kod) {
  if (typeof kod !== "string" || kod.length < 8 || kod.length > 500 || !kod.startsWith("KN1-")) return false;
  const govde = kod.substring(4);
  if (!/^[A-Za-z0-9_-]+$/.test(govde)) return false;
  const b = Buffer.from(govde, "base64url");
  if (b.length < 2 || (b[0] !== 1 && b[0] !== 2)) return false;
  let s = 0;
  for (let i = 0; i < b.length - 1; i++) s = (s * 31 + b[i]) & 255;
  return b[b.length - 1] === s;
}

function temizAd(ad) {
  if (typeof ad !== "string") return "";
  return ad.replace(/[<>\r\n\t]/g, "").replace(/\s+/g, " ").trim().substring(0, 24);
}

function disari(b) { return { i: b.i, a: b.a, k: b.k, y: b.y, b: b.b, t: b.t }; } // yapanın kimliği gönderilmez — creator id stays on the server

module.exports = async ({ params, context, logger }) => {
  const { projectId, playerId } = context;
  const api = new DataApi(context);
  let istek;
  try { istek = JSON.parse(params.istek || "{}"); } catch { return JSON.stringify({ hata: "bozuk" }); }
  const islem = istek.islem;

  async function listeOku() {
    const r = await api.getPrivateCustomItems(projectId, KAYIT, [ANAHTAR]);
    const kayit = (r.data.results || []).find(x => x.key === ANAHTAR);
    return { liste: kayit && Array.isArray(kayit.value) ? kayit.value : [], kilit: kayit ? kayit.writeLock : undefined };
  }
  async function listeYaz(liste, kilit) {
    const govde = { key: ANAHTAR, value: liste };
    if (kilit) govde.writeLock = kilit;
    await api.setPrivateCustomItem(projectId, KAYIT, govde);
  }
  // Aynı anda iki yazan olursa kilit çakışır: 4 kez yeniden dene — Concurrent writers conflict on the lock: retry 4 times
  async function degistir(fn) {
    for (let deneme = 0; deneme < 4; deneme++) {
      const { liste, kilit } = await listeOku();
      const sonuc = fn(liste);
      if (sonuc.hata || !sonuc.yaz) return sonuc;
      try { await listeYaz(liste, kilit); return sonuc; }
      catch (e) { if (deneme === 3) throw e; }
    }
  }
  async function oyuncuListesi(anahtar) {
    const r = await api.getProtectedItems(projectId, playerId, [anahtar]);
    const k = (r.data.results || []).find(x => x.key === anahtar);
    return k && Array.isArray(k.value) ? k.value : [];
  }
  async function oyuncuYaz(anahtar, deger) {
    await api.setProtectedItem(projectId, playerId, { key: anahtar, value: deger });
  }

  try {
    if (islem === "liste") {
      const { liste } = await listeOku();
      const gorunur = liste.filter(b => (b.s || 0) < SIKAYET_SINIRI);
      const enCok = [...gorunur].sort((a, b) => (b.b - a.b) || (b.t - a.t)).slice(0, LISTE_BOY).map(disari);
      const yeni = [...gorunur].sort((a, b) => b.t - a.t).slice(0, LISTE_BOY).map(disari);
      const benim = liste.filter(b => b.p === playerId);
      return JSON.stringify({
        enCok, yeni,
        begendiklerim: await oyuncuListesi("tb_begeni"),
        benimSayi: benim.length,
        benimBegeni: benim.reduce((t, b) => t + (b.b || 0), 0),
      });
    }

    if (islem === "gonder") {
      const ad = temizAd(istek.ad), kod = istek.kod;
      if (ad.length < 2) return JSON.stringify({ hata: "ad" });
      if (kufurlu(ad)) return JSON.stringify({ hata: "kufur" });
      if (!kodGecerli(kod)) return JSON.stringify({ hata: "kod" });
      let yapan = "Oyuncu";
      try {
        const n = await new PlayerNamesApi({ accessToken: context.accessToken }).getName(playerId);
        if (n.data && n.data.name) yapan = n.data.name.split("#")[0].substring(0, 20);
      } catch (e) { logger.warning("Oyuncu adı alınamadı: " + e.message); }
      const sonuc = await degistir(liste => {
        if (liste.some(b => b.k === kod)) return { hata: "ayni" };
        if (liste.filter(b => b.p === playerId).length >= KISI_BASI) return { hata: "sinir" };
        const id = Date.now().toString(36) + Math.floor(Math.random() * 1296).toString(36);
        liste.push({ i: id, a: ad, k: kod, y: yapan, p: playerId, b: 0, s: 0, t: Date.now() });
        // Doluysa en az beğenilen en eski bölüm çıkar — When full, drop the oldest least-liked level
        while (liste.length > EN_COK_TOPLAM) {
          let sil = 0;
          for (let i = 1; i < liste.length; i++)
            if (liste[i].b < liste[sil].b || (liste[i].b === liste[sil].b && liste[i].t < liste[sil].t)) sil = i;
          liste.splice(sil, 1);
        }
        return { yaz: true, tamam: true, id };
      });
      return JSON.stringify(sonuc);
    }

    if (islem === "begen" || islem === "sikayet") {
      const id = String(istek.id || "");
      const anahtar = islem === "begen" ? "tb_begeni" : "tb_sikayet";
      const onceki = await oyuncuListesi(anahtar);
      if (onceki.includes(id)) return JSON.stringify({ hata: "zaten" });
      const sonuc = await degistir(liste => {
        const b = liste.find(x => x.i === id);
        if (!b) return { hata: "yok" };
        if (b.p === playerId) return { hata: "kendi" };
        if (islem === "begen") b.b = (b.b || 0) + 1; else b.s = (b.s || 0) + 1;
        return { yaz: true, tamam: true, b: b.b };
      });
      if (sonuc.tamam) await oyuncuYaz(anahtar, [...onceki, id].slice(-500));
      return JSON.stringify(sonuc);
    }

    return JSON.stringify({ hata: "islem" });
  } catch (err) {
    logger.error("Topluluk hatası", { "error.message": err.message });
    return JSON.stringify({ hata: "sunucu" });
  }
};

module.exports.params = { istek: { type: "String", required: true } };
