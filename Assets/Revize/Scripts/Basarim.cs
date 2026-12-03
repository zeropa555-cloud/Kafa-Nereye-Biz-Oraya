// ============================================================================
// Kafa Nereye Biz Oraya · Basarim.cs
// Mekanik: Başarımları bu bilgisayarda saklar ve açılınca ekranın üstünde kısa bir bildirim
//          gösterir.
// Neden:   Farklı oynanışları ve keşfi ödüllendirmek için.
// ============================================================================

// Başarımları bu bilgisayarda saklar ve açılınca ekranın üstünde kısa bir bildirim gösterir.
// Stores the achievements locally and shows a short pop-up at the top when one unlocks.

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace KafaNereye
{
    /// <summary>Id'ler Steam başarım adı olur; SteameGonder'e SetAchievement + StoreStats bağla — Ids are Steam names; hook SetAchievement + StoreStats here</summary>
    public static class Basarim
    {
        public readonly struct Tanim
        {
            public readonly string Id, Ad, Aciklama;
            public Tanim(string id, string ad, string aciklama) { Id = id; Ad = ad; Aciklama = aciklama; }
        }

        public static readonly Tanim[] Hepsi =
        {
            new Tanim("bolum_1", "İlk adım", "1. bölümü bitir."),
            new Tanim("dunya_masa", "Masa başı", "Çalışma masasındaki bölümleri bitir."),
            new Tanim("dunya_mutfak", "Mutfak şefi", "Mutfaktaki bölümleri bitir."),
            new Tanim("dunya_cocuk", "Boya kalemi", "Çocuk odasındaki bölümleri bitir."),
            new Tanim("dunya_bahce", "Bahçıvan", "Bahçedeki bölümleri bitir."),
            new Tanim("son_sayfa", "Son sayfa", "Son sayfayı bitir."),
            new Tanim("dunya_banyo", "Islak kâğıt", "Banyodaki bölümleri bitir."),
            new Tanim("hic_dusme", "Kedi gibi", "Bir bölümü hiç düşmeden bitir."),
            new Tanim("uc_yildiz", "Kusursuz", "Bir bölümden 3 yıldız al."),
            new Tanim("yildiz_20", "Yıldız avcısı", "Toplam 20 yıldız topla."),
            new Tanim("yildiz_hepsi", "Altın defter", "Bütün bölümlerden 3 yıldız al."),
            new Tanim("hizli", "Hızlı kalem", "Bir bölümü hedef sürenin yarısında bitir."),
            new Tanim("cam", "Doğru cam", "Cam köprüyü hiç düşmeden geç."),
            new Tanim("ayna", "Işık köprüsü", "Ayna bölümünü bitir."),
            new Tanim("zaman", "Zamanı durduran", "Zaman bölümünü bitir."),
            new Tanim("miknatis", "Çekim alanı", "Mıknatıs bölümünü bitir."),
            new Tanim("karanlik", "Fener", "Karanlık sayfayı bitir."),
            new Tanim("fisilti", "Fısıltı", "Sessiz bölümü bekçiyi hiç uyandırmadan bitir."),
            new Tanim("son_bulusma", "Buluşma", "Buluşma sonunu gör."),
            new Tanim("son_birlesme", "Tek vücut", "Birleşme sonunu gör."),
            new Tanim("son_altin", "Altın son", "Altın sonu gör."),
            new Tanim("iki_rol", "İki dünya", "Hem KAFA hem BEDEN olarak bölüm bitir."),
            new Tanim("konuskan", "Konuşkan", "Toplam 100 işaret ya da hızlı mesaj gönder."),
            new Tanim("masal", "Masal saati", "Bir hikâye konuşmasını geçmeden sonuna kadar dinle."),
            new Tanim("gunluk", "Günün bulmacası", "İlk günlük bulmacanı bitir."),
            new Tanim("seri_3", "Üç gün üst üste", "3 gün üst üste günlük bulmaca bitir."),
            new Tanim("seri_7", "Bir hafta", "7 gün üst üste günlük bulmaca bitir."),
            new Tanim("mimar", "Mimar", "Atölyede bir bölüm kaydet."),
            new Tanim("ortak_yapim", "Ortak yapım", "Atölyedeki bir bölümü arkadaşınla bitir."),
            new Tanim("sik", "Şık", "Kostüm dükkânından bir şey al."),
            new Tanim("gardirop", "Gardırop", "Dükkândaki her şeyi aç."),
            new Tanim("zor_ilk", "Zorlu başlangıç", "Zor modda bir bölüm bitir."),
            new Tanim("zor_son", "Zor yoldan", "Son sayfayı zor modda bitir."),
            new Tanim("topluluk_ilk", "Sahne senin", "Topluluğa bir bölüm gönder."),
            new Tanim("topluluk_sevilen", "Sevilen mimar", "Gönderdiğin bölümler toplam 10 beğeni alsın."),
            new Tanim("defter_tamam", "Yırtık sayfalar", "Bütün bölümlerdeki gizli defter parçalarını bul."),
        };

        /// <summary>Steam bağlanınca buraya verilir (şimdilik boş) — Set when Steam is hooked up (empty for now)</summary>
        public static System.Action<string> SteameGonder;

        public static readonly Queue<Tanim> Yeniler = new Queue<Tanim>();

        public static bool Acik(string id) => PlayerPrefs.GetInt("kn_basarim_" + id, 0) == 1;

        public static int AcikSayisi
        {
            get { int n = 0; foreach (var t in Hepsi) if (Acik(t.Id)) n++; return n; }
        }

        public static void Ac(string id)
        {
            if (Acik(id)) return;
            int i = System.Array.FindIndex(Hepsi, t => t.Id == id);
            if (i < 0) return;
            PlayerPrefs.SetInt("kn_basarim_" + id, 1);
            PlayerPrefs.Save();
            Yeniler.Enqueue(Hepsi[i]);
            try { SteameGonder?.Invoke(id); } catch (System.Exception e) { Debug.LogWarning("Steam başarımı gönderilemedi: " + e.Message); }
        }

        /// <summary>Sayaçlı başarımlar (ör. 100 işaret) — Counter achievements (e.g. 100 marks)</summary>
        public static void Say(string id, int hedef)
        {
            if (Acik(id)) return;
            int n = PlayerPrefs.GetInt("kn_sayac_" + id, 0) + 1;
            PlayerPrefs.SetInt("kn_sayac_" + id, n);
            if (n >= hedef) Ac(id);
        }

        /// <summary>Normal bölüm bitti (yıldızlar kaydedildikten sonra çağrılır) — Normal level finished (call after saving stars)</summary>
        public static void BolumBitti(int no, float sure, int dusme, int yildiz, Rol rol)
        {
            Ac("bolum_1");
            if (no >= 3) Ac("dunya_masa");
            if (no == 6) Ac("dunya_mutfak");
            if (no == 9) Ac("dunya_cocuk");
            if (no == 12) Ac("dunya_bahce");
            if (no == Ayar.SonSayfa) Ac("son_sayfa");
            if (no == 17) Ac("dunya_banyo"); // Banyonun son bölümü (Minik Yazı) — Last bathroom level
            if (Zor.Aktif)
            {
                Ac("zor_ilk");
                if (no == Ayar.SonSayfa) Ac("zor_son");
            }
            if (dusme == 0) Ac("hic_dusme");
            if (yildiz >= 3) Ac("uc_yildiz");
            if (sure <= Ayar.HedefSure[Mathf.Clamp(no, 0, Ayar.HedefSure.Length - 1)] * 0.5f) Ac("hizli");
            if (no == 1 && dusme == 0) Ac("cam");
            if (no == 5) Ac("ayna");
            if (no == 9) Ac("zaman");
            if (no == 10) Ac("miknatis");
            if (no == 11) Ac("karanlik");
            if (no == 12 && Bolum.Get(12).UyanmaSayisi.Value == 0) Ac("fisilti");

            int toplam = 0, uc = 0;
            for (int i = 0; i < Bolum.Sayi; i++) { int y = Ayarlar.EnIyiYildiz(i); toplam += y; if (y >= 3) uc++; }
            if (toplam >= 20) Ac("yildiz_20");
            if (uc >= Bolum.Sayi) Ac("yildiz_hepsi");

            if (rol == Rol.Kafa || rol == Rol.Beden)
            {
                int bit = rol == Rol.Kafa ? 1 : 2;
                int roller = PlayerPrefs.GetInt("kn_roller", 0) | bit;
                PlayerPrefs.SetInt("kn_roller", roller);
                if (roller == 3) Ac("iki_rol");
            }
        }

        public static void Son(int kademe)
        {
            Ac("son_bulusma");
            if (kademe >= 1) Ac("son_birlesme");
            if (kademe >= 2) Ac("son_altin");
        }

        public static void GunlukBitti(int seri)
        {
            Ac("gunluk");
            if (seri >= 3) Ac("seri_3");
            if (seri >= 7) Ac("seri_7");
        }

        public static void DukkandanAlindi()
        {
            Ac("sik");
            foreach (var u in Dukkan.Urunler) if (!Dukkan.Acik(u.Tur, u.No)) return;
            Ac("gardirop");
        }
    }

    public class BasarimBildirimi : MonoBehaviour
    {
        GameObject kok;
        RectTransform kart;
        Text baslik, yazi;
        Image ikon;
        float bas = -10f;
        const float Sure = 3.6f;

        public void Kur(Font baslikF, Font metinF)
        {
            kok = new GameObject("Basarim_Canvas");
            kok.transform.SetParent(transform, false);
            var c = kok.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 90;
            var o = kok.AddComponent<CanvasScaler>();
            o.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            o.referenceResolution = new Vector2(1920, 1080);
            o.matchWidthOrHeight = 0.5f;

            var k = new GameObject("Kart", typeof(RectTransform), typeof(Image));
            k.transform.SetParent(kok.transform, false);
            k.GetComponent<Image>().color = new Color32(18, 19, 24, 242);
            kart = k.GetComponent<RectTransform>();
            // Sol ortada, yardım kutusunun altında: üstteki bölüm sayacının üstüne binmesin — Left middle, under the help box: don't cover the level counter at the top
            kart.anchorMin = kart.anchorMax = new Vector2(0f, 0.5f);
            kart.pivot = new Vector2(0f, 0.5f);
            kart.sizeDelta = new Vector2(680, 96);
            var serit = new GameObject("Serit", typeof(RectTransform), typeof(Image));
            serit.transform.SetParent(k.transform, false);
            serit.GetComponent<Image>().color = new Color32(255, 213, 74, 255);
            var sr = serit.GetComponent<RectTransform>();
            sr.anchorMin = new Vector2(0f, 0f); sr.anchorMax = new Vector2(0f, 1f); sr.pivot = new Vector2(0f, 0.5f);
            sr.sizeDelta = new Vector2(10f, 0f); sr.anchoredPosition = Vector2.zero;
            var ig = new GameObject("Ikon", typeof(RectTransform), typeof(Image));
            ig.transform.SetParent(k.transform, false);
            ikon = ig.GetComponent<Image>();
            ikon.color = new Color32(255, 213, 74, 255);
            ikon.preserveAspect = true;
            ikon.raycastTarget = false;
            var ir = ikon.rectTransform;
            ir.anchorMin = ir.anchorMax = new Vector2(0f, 0.5f);
            ir.sizeDelta = new Vector2(56f, 56f);
            ir.anchoredPosition = new Vector2(52f, 0f);
            baslik = Yazi(k.transform, baslikF, 26, new Color32(255, 213, 74, 255), new Vector2(40, -26));
            yazi = Yazi(k.transform, metinF, 20, Color.white, new Vector2(40, -64));
            kok.SetActive(false);
        }

        static Text Yazi(Transform t, Font f, int boyut, Color renk, Vector2 konum)
        {
            var go = new GameObject("Yazi", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(t, false);
            var x = go.GetComponent<Text>();
            x.font = f; x.fontSize = boyut; x.color = renk; x.alignment = TextAnchor.MiddleCenter; x.raycastTarget = false;
            x.horizontalOverflow = HorizontalWrapMode.Overflow;
            var r = x.rectTransform;
            r.anchorMin = r.anchorMax = new Vector2(0.5f, 1f);
            r.sizeDelta = new Vector2(600, 34);
            r.anchoredPosition = konum;
            return x;
        }

        void Update()
        {
            if (kok == null) return;
            float g = Time.unscaledTime - bas;
            if (g > Sure)
            {
                if (Basarim.Yeniler.Count == 0) { if (kok.activeSelf) kok.SetActive(false); return; }
                var t = Basarim.Yeniler.Dequeue();
                baslik.text = "BAŞARIM AÇILDI  ·  " + TrMetin.Buyuk(t.Ad);
                yazi.text = t.Aciklama;
                var doku = Resources.Load<Texture2D>("Basarim/" + t.Id);
                ikon.sprite = doku != null ? Sprite.Create(doku, new Rect(0, 0, doku.width, doku.height), new Vector2(0.5f, 0.5f)) : null;
                ikon.enabled = doku != null;
                bas = Time.unscaledTime;
                g = 0f;
                kok.SetActive(true);
                SesYonetici.Cal(Ses.Ping, 1.3f);
            }
            float a = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(g / 0.35f)) * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((Sure - g) / 0.35f));
            kart.anchoredPosition = new Vector2(Mathf.Lerp(-720f, 30f, a), -60f);   // Soldan kayarak girer — slides in from the left
        }
    }
}
