// ============================================================================
// Kafa Nereye Biz Oraya · AtolyeArayuz.cs
// Mekanik: Atölyenin düzenleme ekranını kurar: üstte KAFA'nın sayfası, altta BEDEN'in odası, araç
//          paletleri, test ve kod paylaşma düğmeleri.
// Neden:   Bölüm editörünü iki rolün görüşünü birlikte gösterecek şekilde kurmak için.
// ============================================================================

// Atölyenin düzenleme ekranını kurar: üstte KAFA'nın sayfası, altta BEDEN'in odası, araç paletleri, test ve kod paylaşma düğmeleri.
// Builds the workshop editor screen: KAFA's page on top, BEDEN's room below, tool palettes, test and share-code buttons.
// PAYLAŞ paneli: bitirilen bölümü topluluğa gönderir (oynamak ana menüdeki TOPLULUK sayfasında). — SHARE panel: uploads a finished level (browsing is in the main menu).

using Unity.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace KafaNereye
{
    /// <summary>Herkes iki dünyayı görür ama kendi dünyasını düzenler; sol tık koy/boya, sağ tık sil, 1-4 araç — Each edits own world; LMB place/paint, RMB erase</summary>
    public class AtolyeArayuz : MonoBehaviour
    {
        public static AtolyeArayuz I { get; private set; }
        /// <summary>Düzenleme ekranı açık mı? (Kamera bu sırada buradan yönetilir) — Editor open? (camera is driven from here meanwhile)</summary>
        public static bool Duzenleniyor { get; private set; }

        [Header("Kameralar (oynarken editörden ayarlanabilir)")]
        public Vector3 Sayfa2DKamera = new Vector3(3725f, 4.1f, -17f);
        public Vector3 Oda3DKamera = new Vector3(3725f, 26f, 31f);
        public Vector3 Oda3DBakis = new Vector3(3725f, 0f, 50.5f);

        static readonly Rect UstAlan = new Rect(0f, 0.54f, 1f, 0.46f);
        static readonly Rect AltAlan = new Rect(0f, 0f, 1f, 0.46f);
        static readonly Color Panel = new Color32(18, 19, 24, 240);
        static readonly Color Hayalet = new Color32(255, 255, 255, 26);
        static readonly Color Yesil = new Color32(80, 214, 120, 255);
        static readonly Color Koyu = new Color32(23, 24, 29, 255);

        // Araç: ad, kod numarası, boyanabilir mi, açıklama — Tool: name, code id, paintable, description
        struct Arac
        {
            public string Ad, Aciklama; public byte Kod; public bool Boya;
            public Arac(string ad, byte kod, bool boya, string aciklama) { Ad = ad; Kod = kod; Boya = boya; Aciklama = aciklama; }
        }
        static readonly Arac[] SayfaAraclari =
        {
            new Arac("BLOK", 1, true, "Üstünde yürünen kâğıt zemin."),
            new Arac("SİLGİ", 2, true, "Değen KAFA başa döner."),
            new Arac("KIRMIZI DUVAR", 4, true, "Odadaki plakaya kutu konunca ya da hedef vurulunca kalkar."),
            new Arac("GİZLİ PLATFORM", 5, true, "Üstünde yürünür ama sadece BEDEN görür: KAFA'ya tarif etmeli."),
            new Arac("KALEM YASAK", 6, true, "Bu alana kalemle köprü çizilemez."),
            new Arac("ŞALTER", 7, false, "KAFA üstünde durdukça odadaki kapılar açılır."),
            new Arac("ZAMAN SİLGİSİ", 8, false, "İleri geri koşan silgi. Odadaki saat onu durdurur."),
            new Arac("ZAMAN PLATF.", 9, false, "İnip çıkan platform. Odadaki saat onu durdurur."),
            new Arac("DEMİR PLATF.", 10, false, "Odadaki mıknatıs arka duvara yaklaşınca peşinden kayar."),
            new Arac("BEKÇİ", 11, false, "Gürültü ölçeği dolarsa uyanır, KAFA başa döner. Fısıldaşın!"),
            new Arac("ÇIKIŞ", 3, false, "KAFA'nın çıkış kapısı."),
            new Arac("SİL", 0, true, "Tıkladığın şeyi kaldırır (sağ tık da siler)."),
        };
        static readonly Arac[] OdaAraclari =
        {
            new Arac("KUTU", 1, false, "Taşınır, fırlatılır. Arkadaki ışıklı şeritteyken gölgesi sayfaya düşer."),
            new Arac("DUVAR", 2, true, "Geçilmez engel."),
            new Arac("KAPI", 4, false, "KAFA sayfadaki şaltere bastıkça açılır."),
            new Arac("PLAKA", 5, false, "Üstüne kutu konunca sayfadaki kırmızı duvarlar kalkar."),
            new Arac("HEDEF", 6, false, "Kutuyla vurulunca sayfadaki kırmızı duvarlar kalkar."),
            new Arac("ÇUKUR", 7, true, "Zemin yok: düşen başa döner."),
            new Arac("CAM", 8, true, "Sağlam cam (çukurun üstüne köprü)."),
            new Arac("SAHTE CAM", 9, true, "Basınca kırılır. Sahteleri sadece KAFA görür."),
            new Arac("SAAT", 10, false, "Tıklayınca sayfada zaman 4 saniye durur."),
            new Arac("AYNA", 11, false, "Işığı sayfaya düşürür: ışığın düştüğü yer KAFA'nın köprüsü."),
            new Arac("MIKNATIS", 12, false, "Arka duvara yaklaşınca sayfadaki demir platformları çeker."),
            new Arac("ÇIKIŞ", 3, false, "BEDEN'in çıkış alanı."),
            new Arac("SİL", 0, true, "Tıkladığın şeyi kaldırır (sağ tık da siler)."),
        };

        // Yeni parçalar (#48): ayrı palet sayfası — New parts (#48): a separate palette page
        static readonly Arac[] SayfaYeni =
        {
            new Arac("BALON SEPETİ", 13, false, "Odadaki pompa balonu şişirdikçe yükselir. Fazla şişerse patlar."),
            new Arac("SAPAN", 14, false, "Önünde duran KAFA, odadaki dev sapan bırakılınca fırlar (en çok 2)."),
            new Arac("NOTA", 15, false, "Müzik kutusu çevrildikçe iner kalkar (en çok 4)."),
            new Arac("SLAYT: ORMAN", 16, false, "Sadece perdede orman varken katı (kütük)."),
            new Arac("SLAYT: DENİZ", 17, false, "Sadece perdede deniz varken katı (sal)."),
            new Arac("SLAYT: ŞEHİR", 18, false, "Sadece perdede şehir varken katı (çatı)."),
            new Arac("SİL", 0, true, "Tıkladığın şeyi kaldırır (sağ tık da siler)."),
        };
        static readonly Arac[] OdaYeni =
        {
            new Arac("POMPA", 13, false, "Sol tık basılı: balonu şişirir. Sayfaya BALON SEPETİ de koy."),
            new Arac("DEV SAPAN", 14, false, "Sol tık basılı ger, bırak: sayfadaki sapanın önündeki KAFA fırlar."),
            new Arac("ŞÖVALE", 15, false, "Tıklayınca defter döner: sayfada yer çekimi ters olur."),
            new Arac("MÜZİK KUTUSU", 16, false, "Sol tık basılı: sayfadaki notalar iner kalkar."),
            new Arac("SLAYT MAKİNESİ", 17, false, "Tıklayınca slayt ilerler: orman, deniz, şehir."),
            new Arac("SİL", 0, true, "Tıkladığın şeyi kaldırır (sağ tık da siler)."),
        };

        Font baslikFont, metinFont;
        GameObject kok;
        Text rolYazi, ustBilgi, altBilgi, ipucu, mesaj, testYazi, cikisYazi;
        GameObject liste;
        Button[] listeAc = new Button[AtolyeKayit.EnCok], listeSil = new Button[AtolyeKayit.EnCok];
        Text listeBos;
        /// <summary>Düzenlenen kayıtlı bölümün adı (yeni bölümse null) — Name of the saved level being edited (null if new)</summary>
        string aktifAd;
        Button[] sayfaBtn, odaBtn, sayfaYeniBtn, odaYeniBtn;
        Button sayfaGecis, odaGecis;
        bool yeniSayfa, yeniOda;
        int secSayfaYeni, secOdaYeni;
        Arac SayfaArac => yeniSayfa ? SayfaYeni[secSayfaYeni] : SayfaAraclari[secSayfa];
        Arac OdaArac => yeniOda ? OdaYeni[secOdaYeni] : OdaAraclari[secOda];
        Button karanlikBtn;
        GameObject sayfaPalet, odaPalet;
        int secSayfa, secOda;
        float mesajZamani = -10f;
        bool oncekiDuzen;
        int sonX = -1, sonY = -1, sonDunya = -1;
        byte sonArac = 255;

        public void Kur(Font baslikF, Font metinF)
        {
            I = this;
            baslikFont = baslikF;
            metinFont = metinF;
            TuvalKur();
        }

        Rol BenimRol()
        {
            var od = OyunDurumu.I;
            return od != null && od.IsSpawned ? od.YerelRol : Rol.Yok;
        }

        void Update()
        {
            var od = OyunDurumu.I;
            bool duzen = od != null && od.IsSpawned && od.Faz == Asama.Atolye && !Intro.Aktif;
            Duzenleniyor = duzen;
            if (kok != null) kok.SetActive(duzen);
            if (duzen != oncekiDuzen)
            {
                oncekiDuzen = duzen;
                if (Atolye.I != null) Atolye.I.IzgaraGoster(duzen);
                if (!duzen) KameralariBirak();
                else
                {
                    secSayfa = 0; secOda = 0; secSayfaYeni = 0; secOdaYeni = 0; yeniSayfa = false; yeniOda = false;
                    if (liste != null) liste.SetActive(false);
                    if (tPanel != null) tPanel.SetActive(false);
                    Mesaj(od.SunumModu.Value
                        ? "Atölye: iki dünyayı da sen kur, TEST ET ile Tab'a basarak iki karakteri oyna, sonra KAYDET."
                        : "Birlikte bir bölüm kurun ya da BÖLÜMLERİM'den kayıtlı bir bölüm açın, sonra BİRLİKTE OYNA'ya basın.");
                }
            }
            if (!duzen) return;

            Rol r = BenimRol();
            var kb = Keyboard.current;
            ArayuzGuncelle(od, r);
            FareIsle(od, r);
        }

        // Kameralar (KameraRig çağırır) — Cameras (called by KameraRig)
        public static void Kameralar(Camera ana, Camera ortak)
        {
            if (I == null) return;
            ana.rect = UstAlan;
            ana.cullingMask = (1 << 0) | Katman.Maske2D;
            ana.clearFlags = CameraClearFlags.SolidColor;
            ana.backgroundColor = Renkler.Kagit;
            ana.fieldOfView = 50f;
            ana.nearClipPlane = 0.3f;
            ana.farClipPlane = 60f;
            ana.transform.SetPositionAndRotation(I.Sayfa2DKamera, Quaternion.identity);

            ortak.enabled = true;
            ortak.rect = AltAlan;
            ortak.cullingMask = (1 << 0) | Katman.Maske3D;
            ortak.clearFlags = CameraClearFlags.Skybox;
            ortak.fieldOfView = 50f;
            ortak.nearClipPlane = 0.1f;
            ortak.farClipPlane = 500f;
            ortak.transform.SetPositionAndRotation(I.Oda3DKamera, Quaternion.LookRotation(I.Oda3DBakis - I.Oda3DKamera));
        }

        static void KameralariBirak()
        {
            if (KameraRig.Kamera != null) KameraRig.Kamera.rect = new Rect(0f, 0f, 1f, 1f);
            if (KameraRig.Ortak != null) { KameraRig.Ortak.rect = KameraRig.OrtakAlan; KameraRig.Ortak.enabled = false; }
        }

        void FareIsle(OyunDurumu od, Rol r)
        {
            var at = Atolye.I;
            var fare = Mouse.current;
            if (at == null || fare == null) return;
            Vector2 m = fare.position.ReadValue();
            Vector2 n = new Vector2(m.x / Mathf.Max(1, Screen.width), m.y / Mathf.Max(1, Screen.height));
            bool uiUstunde = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

            int dunya = -1, x = 0, y = 0;
            if (!uiUstunde && UstAlan.Contains(n) && KameraRig.Kamera != null)
            {
                Ray ray = KameraRig.Kamera.ScreenPointToRay(m);
                if (Mathf.Abs(ray.direction.z) > 1e-4f)
                {
                    Vector3 p = ray.GetPoint(-ray.origin.z / ray.direction.z);
                    if (at.SayfadanHucre(p, out x, out y)) dunya = 0;
                }
            }
            else if (!uiUstunde && AltAlan.Contains(n) && KameraRig.Ortak != null)
            {
                Ray ray = KameraRig.Ortak.ScreenPointToRay(m);
                if (ray.direction.y < -1e-4f)
                {
                    Vector3 p = ray.GetPoint(-ray.origin.y / ray.direction.y);
                    if (at.OdadanHucre(p, out x, out y)) dunya = 1;
                }
            }

            bool benim = (dunya == 0 && od.RolunVar(od.NetworkManager.LocalClientId, Rol.Kafa)) ||
                         (dunya == 1 && od.RolunVar(od.NetworkManager.LocalClientId, Rol.Beden));
            at.ImlecGoster(dunya == 0, dunya == 1, x, y);

            bool sol = fare.leftButton.isPressed, sag = fare.rightButton.isPressed;
            if (!sol && !sag) { sonX = -1; return; }
            if (dunya < 0) return;
            if (!benim)
            {
                if (fare.leftButton.wasPressedThisFrame || fare.rightButton.wasPressedThisFrame)
                    Mesaj(dunya == 0 ? "Sayfayı KAFA kurar. Sen odayı kur!" : "Odayı BEDEN kurar. Sen sayfayı kur!");
                return;
            }
            Arac a = dunya == 0 ? SayfaArac : OdaArac;
            byte kod = sag ? (byte)0 : a.Kod;
            // Hücreler basılı tutup boyanır; tek parça şeyler tek tıkla konur — Cells paint on drag; single objects place per click
            bool boya = sag || a.Boya;
            if (!boya && !fare.leftButton.wasPressedThisFrame) return;
            if (x == sonX && y == sonY && dunya == sonDunya && kod == sonArac) return;
            sonX = x; sonY = y; sonDunya = dunya; sonArac = kod;
            od.AtolyeDegistirRpc((byte)dunya, (byte)x, (byte)y, kod);
            SesYonetici.Cal(Ses.Tik, kod == 0 ? 0.8f : 1.1f);
        }

        void KoduKopyala()
        {
            var od = OyunDurumu.I;
            if (od == null) return;
            GUIUtility.systemCopyBuffer = od.AtolyeKod.Value.ToString();
            Mesaj("Bölüm kodu kopyalandı! Arkadaşına gönder, o da atölyede KOD YAPIŞTIR'a bassın.");
        }

        void KoduYapistir()
        {
            var od = OyunDurumu.I;
            if (od == null) return;
            string kod = (GUIUtility.systemCopyBuffer ?? "").Trim();
            var v = kod.Length < 500 ? AtolyeVeri.Coz(kod) : null;
            if (v == null) { Mesaj("Panoda geçerli bir bölüm kodu yok. Kod \"KN1-\" ile başlamalı."); return; }
            od.AtolyeKodRpc(new FixedString512Bytes(v.Kodla()));
            aktifAd = null;
            Mesaj("Bölüm yüklendi! Saklamak için KAYDET'e bas.");
        }

        void PaletBoya(Button[] dugmeler, int secili, Rol rol)
        {
            for (int i = 0; i < dugmeler.Length; i++)
            {
                bool s = i == secili;
                dugmeler[i].GetComponent<Image>().color = s ? Renkler.Of(rol) : new Color32(18, 19, 24, 225);
                dugmeler[i].GetComponentInChildren<Text>().color = s ? Koyu : Color.white;
            }
        }

        /// <summary>Sol kenarda iki palet: üstte sayfa, altta oda — Two palettes on the left: page above, room below</summary>
        void PaletKur()
        {
            sayfaPalet = new GameObject("SayfaPaleti", typeof(RectTransform));
            sayfaPalet.transform.SetParent(kok.transform, false);
            Yer(sayfaPalet.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(130, -60), new Vector2(240, 10));
            sayfaBtn = new Button[SayfaAraclari.Length];
            for (int i = 0; i < SayfaAraclari.Length; i++)
            {
                int k = i;
                sayfaBtn[i] = Dugme(sayfaPalet.transform, SayfaAraclari[i].Ad, Vector2.zero, new Vector2(116, 32), Hayalet, Color.white, () => secSayfa = k, 13);
                Yer(sayfaBtn[i].GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(i % 2 == 0 ? -60 : 60, -i / 2 * 36), new Vector2(116, 32));
            }
            int sira = (SayfaAraclari.Length + 1) / 2;
            karanlikBtn = Dugme(sayfaPalet.transform, "KARANLIK SAYFA: KAPALI", Vector2.zero, new Vector2(236, 32), Hayalet, Color.white,
                () => OyunDurumu.I.AtolyeDegistirRpc(0, 0, 0, 12), 13);
            Yer(karanlikBtn.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0, -sira * 36), new Vector2(236, 32));
            sayfaYeniBtn = YeniDugmeler(sayfaPalet.transform, SayfaYeni, k => secSayfaYeni = k);
            sayfaGecis = Dugme(sayfaPalet.transform, "YENİ PARÇALAR ▶", Vector2.zero, new Vector2(236, 32), new Color32(197, 139, 255, 255), Koyu,
                () => yeniSayfa = !yeniSayfa, 13);
            Yer(sayfaGecis.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0, -(sira + 1) * 36), new Vector2(236, 32));

            odaPalet = new GameObject("OdaPaleti", typeof(RectTransform));
            odaPalet.transform.SetParent(kok.transform, false);
            Yer(odaPalet.GetComponent<RectTransform>(), new Vector2(0f, 0.5f), new Vector2(130, -104), new Vector2(240, 10));
            odaBtn = new Button[OdaAraclari.Length];
            for (int i = 0; i < OdaAraclari.Length; i++)
            {
                int k = i;
                odaBtn[i] = Dugme(odaPalet.transform, OdaAraclari[i].Ad, Vector2.zero, new Vector2(116, 32), Hayalet, Color.white, () => secOda = k, 13);
                Yer(odaBtn[i].GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(i % 2 == 0 ? -60 : 60, -i / 2 * 36), new Vector2(116, 32));
            }
            odaYeniBtn = YeniDugmeler(odaPalet.transform, OdaYeni, k => secOdaYeni = k);
            odaGecis = Dugme(odaPalet.transform, "YENİ PARÇALAR ▶", Vector2.zero, new Vector2(236, 32), new Color32(197, 139, 255, 255), Koyu,
                () => yeniOda = !yeniOda, 13);
            Yer(odaGecis.GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(0, -((OdaAraclari.Length + 1) / 2) * 36), new Vector2(236, 32));
        }

        /// <summary>Yeni parçaların düğmeleri (eskilerle aynı yerde, sırayla biri görünür) — New part buttons (same spots as the old ones; one set shows at a time)</summary>
        Button[] YeniDugmeler(Transform ebeveyn, Arac[] araclar, System.Action<int> sec)
        {
            var d = new Button[araclar.Length];
            for (int i = 0; i < araclar.Length; i++)
            {
                int k = i;
                d[i] = Dugme(ebeveyn, araclar[i].Ad, Vector2.zero, new Vector2(116, 32), Hayalet, Color.white, () => sec(k), 12);
                Yer(d[i].GetComponent<RectTransform>(), new Vector2(0.5f, 1f), new Vector2(i % 2 == 0 ? -60 : 60, -i / 2 * 36), new Vector2(116, 32));
                d[i].gameObject.SetActive(false);
            }
            return d;
        }

        static void Goster(Button[] d, bool goster)
        {
            foreach (var b in d) if (b != null && b.gameObject.activeSelf != goster) b.gameObject.SetActive(goster);
        }

        void Kaydet()
        {
            var od = OyunDurumu.I;
            if (od == null) return;
            string ad = aktifAd ?? AtolyeKayit.YeniAd();
            if (AtolyeKayit.Kaydet(ad, od.AtolyeKod.Value.ToString()) < 0)
            {
                Mesaj($"En çok {AtolyeKayit.EnCok} bölüm kaydedilebilir. BÖLÜMLERİM'den birini sil.");
                return;
            }
            aktifAd = ad;
            Basarim.Ac("mimar");
            Mesaj($"Kaydedildi: {ad}. Arkadaşınla oynamak için lobide ATÖLYE > BÖLÜMLERİM'den aç.");
            if (liste != null && liste.activeSelf) ListeYenile();
        }

        void Yeni()
        {
            aktifAd = null;
            OyunDurumu.I.AtolyeSifirlaRpc();
            Mesaj("Yeni bölüm. Kurmaya başla!");
        }

        void Cik()
        {
            var od = OyunDurumu.I;
            if (od != null && od.SunumModu.Value) AgBaglanti.I.Ayril(); // Tek kişilik atölye: menüye dön — Solo workshop: back to menu
            else if (od != null) od.AtolyeKapatRpc();
        }

        void ListeAcKapa()
        {
            if (liste == null) return;
            liste.SetActive(!liste.activeSelf);
            if (liste.activeSelf) { ListeYenile(); if (tPanel != null) tPanel.SetActive(false); }
        }

        void ListeKur()
        {
            var panel = Resim(kok.transform, "Bolumlerim", Panel);
            Yer(panel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(346, 290), new Vector2(520, 46 + AtolyeKayit.EnCok * 44));
            liste = panel.gameObject;
            var bas = Yazi(panel.transform, "BÖLÜMLERİM  ·  bu bilgisayarda", 18, new Color32(170, 172, 180, 255), metinFont, TextAnchor.MiddleLeft);
            Yer(bas.rectTransform, new Vector2(0f, 1f), new Vector2(260, -22), new Vector2(480, 30));
            for (int i = 0; i < AtolyeKayit.EnCok; i++)
            {
                float y = -62 - i * 44;
                listeAc[i] = Dugme(panel.transform, "", new Vector2(0, 0), new Vector2(390, 38), Hayalet, Color.white, null, 18);
                Yer(listeAc[i].GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(215, y), new Vector2(390, 38));
                listeSil[i] = Dugme(panel.transform, "SİL", new Vector2(0, 0), new Vector2(90, 38), new Color32(181, 70, 52, 255), Color.white, null, 16);
                Yer(listeSil[i].GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(465, y), new Vector2(90, 38));
            }
            listeBos = Yazi(panel.transform, "Henüz kayıtlı bölüm yok. KAYDET'e bas.", 18, Color.white, metinFont, TextAnchor.MiddleCenter);
            Yer(listeBos.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -80), new Vector2(480, 30));
            liste.SetActive(false);
        }

        void ListeYenile()
        {
            int n = AtolyeKayit.Sayi;
            listeBos.gameObject.SetActive(n == 0);
            for (int i = 0; i < AtolyeKayit.EnCok; i++)
            {
                bool var_ = i < n;
                listeAc[i].gameObject.SetActive(var_);
                listeSil[i].gameObject.SetActive(var_);
                if (!var_) continue;
                int k = i;
                string ad = AtolyeKayit.Ad(i);
                listeAc[i].GetComponentInChildren<Text>().text = (ad == aktifAd ? "▶ " : "") + ad + "  ·  AÇ";
                listeAc[i].onClick.RemoveAllListeners();
                listeAc[i].onClick.AddListener(() => SesYonetici.Cal(Ses.Tik));
                listeAc[i].onClick.AddListener(() => KayitliAc(k));
                listeSil[i].onClick.RemoveAllListeners();
                listeSil[i].onClick.AddListener(() => SesYonetici.Cal(Ses.Tik));
                listeSil[i].onClick.AddListener(() => { if (AtolyeKayit.Ad(k) == aktifAd) aktifAd = null; AtolyeKayit.Sil(k); ListeYenile(); Mesaj("Bölüm silindi."); });
            }
        }

        void KayitliAc(int i)
        {
            var od = OyunDurumu.I;
            var v = AtolyeVeri.Coz(AtolyeKayit.Kod(i));
            if (od == null || v == null) { Mesaj("Bu kayıt bozuk, açılamadı."); return; }
            od.AtolyeKodRpc(new FixedString512Bytes(v.Kodla()));
            aktifAd = AtolyeKayit.Ad(i);
            liste.SetActive(false);
            Mesaj($"Açıldı: {aktifAd}" + (od.SunumModu.Value ? "" : ". Arkadaşının ekranına da geldi. BİRLİKTE OYNA'ya basın!"));
        }

        // ---------------------------------------------------------------- Topluluğa gönderme paneli — Upload-to-community panel
        // Bölümleri seçip oynamak ana menüdeki TOPLULUK sayfasında; burada sadece gönderilir — Browsing lives in the main menu; this only uploads
        GameObject tPanel;
        Text tDurum;
        InputField tAd;
        bool tMesgul;

        void ToplulukKur()
        {
            var panel = Resim(kok.transform, "ToplulugaGonder", Panel);
            Yer(panel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-250, 170), new Vector2(760, 230));
            tPanel = panel.gameObject;
            var bas = Yazi(panel.transform, "TOPLULUĞA GÖNDER", 20, Color.white, baslikFont, TextAnchor.MiddleLeft);
            Yer(bas.rectTransform, new Vector2(0f, 1f), new Vector2(190, -30), new Vector2(340, 34));
            var kapat = Dugme(panel.transform, "KAPAT", Vector2.zero, new Vector2(90, 36), Hayalet, Color.white, () => tPanel.SetActive(false), 14);
            Yer(kapat.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(700, -30), new Vector2(90, 36));
            var acik = Yazi(panel.transform, "Bitirdiğin bölümü adıyla gönder; herkes ana menüdeki TOPLULUK sayfasından oynayıp beğenebilir. Kişi başı en çok 3 bölüm.",
                16, new Color32(170, 172, 180, 255), metinFont, TextAnchor.UpperLeft);
            acik.horizontalOverflow = HorizontalWrapMode.Wrap;
            Yer(acik.rectTransform, new Vector2(0f, 1f), new Vector2(380, -82), new Vector2(720, 44));

            var kutu = Resim(panel.transform, "AdKutusu", new Color32(40, 42, 50, 255));
            Yer(kutu.rectTransform, new Vector2(0f, 1f), new Vector2(230, -142), new Vector2(420, 44));
            tAd = kutu.gameObject.AddComponent<InputField>();
            var giris = Yazi(kutu.transform, "", 18, Color.white, metinFont, TextAnchor.MiddleLeft);
            giris.supportRichText = false;
            Doldur(giris.rectTransform, 12);
            var ipucuYazi = Yazi(kutu.transform, "Bölüm adı", 18, new Color32(130, 132, 140, 255), metinFont, TextAnchor.MiddleLeft);
            ipucuYazi.fontStyle = FontStyle.Italic;
            Doldur(ipucuYazi.rectTransform, 12);
            tAd.textComponent = giris;
            tAd.placeholder = ipucuYazi;
            tAd.characterLimit = 24;
            var gonder = Dugme(panel.transform, "GÖNDER", Vector2.zero, new Vector2(280, 44), new Color32(197, 139, 255, 255), Koyu, ToplulugaGonder, 17);
            Yer(gonder.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(595, -142), new Vector2(280, 44));
            tDurum = Yazi(panel.transform, "", 16, new Color32(255, 213, 74, 255), metinFont, TextAnchor.MiddleCenter);
            Yer(tDurum.rectTransform, new Vector2(0f, 1f), new Vector2(380, -198), new Vector2(720, 30));
            tPanel.SetActive(false);
        }

        static void Doldur(RectTransform rt, float bosluk)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(bosluk, 0f); rt.offsetMax = new Vector2(-bosluk, 0f);
        }

        void ToplulukAcKapa()
        {
            if (tPanel == null) return;
            tPanel.SetActive(!tPanel.activeSelf);
            if (!tPanel.activeSelf) return;
            if (liste != null) liste.SetActive(false);
            if (tAd != null && string.IsNullOrEmpty(tAd.text) && aktifAd != null) tAd.text = aktifAd;
            var od = OyunDurumu.I;
            tDurum.text = od != null && Topluluk.BittiMi(od.AtolyeKod.Value.ToString()) ? "Bu bölüm bitirildi, gönderilebilir."
                        : od != null && od.SunumModu.Value ? "Önce bölümü TEST ET ile bir kez bitir." : "Önce bölümü BİRLİKTE OYNA ile bir kez bitirin.";
        }

        async void ToplulugaGonder()
        {
            var od = OyunDurumu.I;
            if (od == null || tMesgul) return;
            string kod = od.AtolyeKod.Value.ToString();
            string ad = (tAd.text ?? "").Trim();
            if (!Topluluk.BittiMi(kod))
            {
                tDurum.text = od.SunumModu.Value ? "Göndermeden önce bölümü TEST ET ile bir kez bitir." : "Göndermeden önce bölümü BİRLİKTE OYNA ile bir kez bitirin.";
                return;
            }
            if (ad.Length < 2) { tDurum.text = "Bölüme en az 2 harfli bir ad ver."; return; }
            tMesgul = true;
            tDurum.text = "Gönderiliyor...";
            string m = await Topluluk.Gonder(ad, kod);
            tMesgul = false;
            if (tPanel == null) return;
            tDurum.text = m;
        }

        void Mesaj(string s)
        {
            if (mesaj == null) return;
            mesaj.text = s;
            mesajZamani = Time.unscaledTime;
        }

        void ArayuzGuncelle(OyunDurumu od, Rol r)
        {
            bool tek = od.SunumModu.Value;
            ulong ben = od.NetworkManager.LocalClientId;
            bool sayfaBenim = od.RolunVar(ben, Rol.Kafa), odaBenim = od.RolunVar(ben, Rol.Beden);
            sayfaPalet.SetActive(sayfaBenim);
            odaPalet.SetActive(odaBenim);
            Goster(sayfaBtn, !yeniSayfa); Goster(sayfaYeniBtn, yeniSayfa);
            Goster(odaBtn, !yeniOda); Goster(odaYeniBtn, yeniOda);
            if (karanlikBtn.gameObject.activeSelf == yeniSayfa) karanlikBtn.gameObject.SetActive(!yeniSayfa);
            sayfaGecis.GetComponentInChildren<Text>().text = yeniSayfa ? "◀ İLK PARÇALAR" : "YENİ PARÇALAR ▶";
            odaGecis.GetComponentInChildren<Text>().text = yeniOda ? "◀ İLK PARÇALAR" : "YENİ PARÇALAR ▶";
            if (yeniSayfa) PaletBoya(sayfaYeniBtn, secSayfaYeni, Rol.Kafa); else PaletBoya(sayfaBtn, secSayfa, Rol.Kafa);
            if (yeniOda) PaletBoya(odaYeniBtn, secOdaYeni, Rol.Beden); else PaletBoya(odaBtn, secOda, Rol.Beden);
            var vk = Atolye.I != null ? Atolye.I.Veri : null;
            bool karanlik = vk != null && vk.Karanlik;
            karanlikBtn.GetComponentInChildren<Text>().text = karanlik ? "KARANLIK SAYFA: AÇIK" : "KARANLIK SAYFA: KAPALI";
            karanlikBtn.GetComponent<Image>().color = karanlik ? new Color32(60, 64, 96, 255) : Hayalet;
            rolYazi.text = tek ? $"<color={Renkler.Hex(Rol.Kafa)}>SAYFA</color> + <color={Renkler.Hex(Rol.Beden)}>ODA</color>\n<size=15>{aktifAd ?? "yeni bölüm"}</size>"
                         : r == Rol.Kafa ? $"<color={Renkler.Hex(Rol.Kafa)}>SEN: KAFA</color>  ·  sayfayı kur"
                         : r == Rol.Beden ? $"<color={Renkler.Hex(Rol.Beden)}>SEN: BEDEN</color>  ·  odayı kur"
                         : "İZLİYORSUN";
            var v = Atolye.I != null ? Atolye.I.Veri : null;
            ustBilgi.text = $"<color={Renkler.Hex(Rol.Kafa)}>SAYFA</color>{(tek ? "" : "  ·  KAFA kurar")}  ·  <b>{SayfaArac.Ad}</b>: {SayfaArac.Aciklama}";
            altBilgi.text = $"<color={Renkler.Hex(Rol.Beden)}>ODA</color>{(tek ? "" : "  ·  BEDEN kurar")}  ·  <b>{OdaArac.Ad}</b>: {OdaArac.Aciklama}" +
                            $"   <color=#AAACB4>(kutu {(v != null ? v.Kutular.Count : 0)}/{AtolyeVeri.EnCokKutu}, cam {(v != null ? v.CamSayisi() : 0)}/{AtolyeVeri.EnCokCam})</color>";
            ipucu.text = "Sol tık: yerleştir (basılı tutup boya)   ·   Sağ tık: sil" +
                         (tek ? "   ·   Testte Tab: karakter değiştir" : "");
            testYazi.text = tek ? "TEST ET" : "BİRLİKTE OYNA";
            cikisYazi.text = tek ? "MENÜ" : "LOBİ";
            float m = Time.unscaledTime - mesajZamani;
            mesaj.color = new Color(1f, 0.84f, 0.29f, Mathf.Clamp01(4.5f - m));
        }

        void TuvalKur()
        {
            kok = new GameObject("Atolye_Canvas");
            kok.transform.SetParent(transform, false);
            var c = kok.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 40;
            var olcek = kok.AddComponent<CanvasScaler>();
            olcek.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            olcek.referenceResolution = new Vector2(1920, 1080);
            olcek.matchWidthOrHeight = 0.5f;
            kok.AddComponent<GraphicRaycaster>();

            var cubuk = Resim(kok.transform, "Cubuk", Panel);
            Yer(cubuk.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1920, 86));
            var baslik = Yazi(cubuk.transform, "ATÖLYE", 34, Color.white, baslikFont, TextAnchor.MiddleLeft);
            Yer(baslik.rectTransform, new Vector2(0f, 0.5f), new Vector2(110, 0), new Vector2(180, 60));
            rolYazi = Yazi(cubuk.transform, "", 20, Color.white, metinFont, TextAnchor.MiddleLeft);
            Yer(rolYazi.rectTransform, new Vector2(0f, 0.5f), new Vector2(330, 0), new Vector2(250, 70));
            rolYazi.fontSize = 18;
            rolYazi.lineSpacing = 0.9f;
            PaletKur();
            testYazi = Dugme(cubuk.transform, "TEST ET", new Vector2(1018, 0), new Vector2(160, 62), Yesil, Koyu, () => OyunDurumu.I.AtolyeTestRpc(), 19).GetComponentInChildren<Text>();
            Dugme(cubuk.transform, "KAYDET", new Vector2(1166, 0), new Vector2(124, 58), Renkler.Beden, Koyu, Kaydet, 17);
            Dugme(cubuk.transform, "BÖLÜMLERİM", new Vector2(1306, 0), new Vector2(146, 58), Hayalet, Color.white, ListeAcKapa, 16);
            Dugme(cubuk.transform, "KODU KOPYALA", new Vector2(1458, 0), new Vector2(148, 58), Hayalet, Color.white, KoduKopyala, 15);
            Dugme(cubuk.transform, "KOD YAPIŞTIR", new Vector2(1612, 0), new Vector2(148, 58), Hayalet, Color.white, KoduYapistir, 15);
            Dugme(cubuk.transform, "YENİ", new Vector2(1740, 0), new Vector2(96, 58), Hayalet, Color.white, Yeni, 16);
            cikisYazi = Dugme(cubuk.transform, "LOBİ", new Vector2(1850, 0), new Vector2(112, 58), Hayalet, Color.white, Cik, 16).GetComponentInChildren<Text>();
            Dugme(cubuk.transform, "PAYLAŞ", new Vector2(858, 0), new Vector2(130, 58), new Color32(197, 139, 255, 255), Koyu, ToplulukAcKapa, 16);
            ListeKur();
            ToplulukKur();

            ustBilgi = Yazi(kok.transform, "", 20, Koyu, metinFont, TextAnchor.MiddleLeft);
            Yer(ustBilgi.rectTransform, new Vector2(0f, 1f), new Vector2(1010, -26), new Vector2(1480, 36));
            altBilgi = Yazi(kok.transform, "", 20, Color.white, metinFont, TextAnchor.MiddleLeft);
            Yer(altBilgi.rectTransform, new Vector2(0f, 0.5f), new Vector2(1240, -66), new Vector2(1920, 32));
            var altGolge = altBilgi.gameObject.AddComponent<Shadow>();
            altGolge.effectColor = new Color(0, 0, 0, 0.8f);
            ipucu = Yazi(kok.transform, "", 20, Color.white, metinFont, TextAnchor.MiddleCenter);
            Yer(ipucu.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 28), new Vector2(1400, 32));
            ipucu.gameObject.AddComponent<Shadow>().effectColor = new Color(0, 0, 0, 0.8f);
            mesaj = Yazi(kok.transform, "", 24, Color.white, baslikFont, TextAnchor.MiddleCenter);
            Yer(mesaj.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 66), new Vector2(1600, 36));
            mesaj.gameObject.AddComponent<Shadow>().effectColor = new Color(0, 0, 0, 0.9f);
            kok.SetActive(false);
        }

        static Image Resim(Transform ebeveyn, string ad, Color renk)
        {
            var go = new GameObject(ad, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(ebeveyn, false);
            var im = go.GetComponent<Image>();
            im.color = renk;
            return im;
        }

        static Text Yazi(Transform ebeveyn, string s, int boyut, Color renk, Font f, TextAnchor hiza)
        {
            var go = new GameObject("Yazi", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(ebeveyn, false);
            var t = go.GetComponent<Text>();
            t.text = s;
            t.font = f;
            t.fontSize = boyut;
            t.color = renk;
            t.alignment = hiza;
            t.supportRichText = true;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            return t;
        }

        Button Dugme(Transform ebeveyn, string s, Vector2 konum, Vector2 boyut, Color renk, Color yaziRenk, UnityEngine.Events.UnityAction tik, int yaziBoyut)
        {
            var im = Resim(ebeveyn, "Dugme_" + s, renk);
            Yer(im.rectTransform, new Vector2(0f, 0.5f), konum, boyut);
            var b = im.gameObject.AddComponent<Button>();
            b.onClick.AddListener(() => SesYonetici.Cal(Ses.Tik));
            if (tik != null) b.onClick.AddListener(tik);
            var t = Yazi(im.transform, s, yaziBoyut, yaziRenk, baslikFont, TextAnchor.MiddleCenter);
            var rt = t.rectTransform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            return b;
        }

        static void Yer(RectTransform rt, Vector2 capa, Vector2 konum, Vector2 boyut)
        {
            rt.anchorMin = rt.anchorMax = capa;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = konum;
            rt.sizeDelta = boyut;
        }
    }
}
