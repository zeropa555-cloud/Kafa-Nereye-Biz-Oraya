// ============================================================================
// Kafa Nereye Biz Oraya · FotoModu.cs
// Mekanik: Fotoğraf modu (P): arayüz gizlenir, kamera serbest gezer; filtre, poz ve çerçeveyle kare
//          çekilip paylaşım kartı klasörüne kaydedilir.
// Neden:   Paylaşılabilir anlar yakalamak için.
// ============================================================================

// Fotoğraf modu (P): arayüz gizlenir, kamera serbest gezer; filtre, poz ve çerçeveyle kare çekilip paylaşım kartı klasörüne kaydedilir.
// Photo mode (P): hides the UI and frees the camera; take shots with filters, poses and a frame, saved next to the share cards.

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace KafaNereye
{
    /// <summary>Oyun durmaz (çok oyunculu): sadece çeken oyuncunun karakteri bekler, ortağına haber gider — Game keeps running; only the photographer's character waits</summary>
    public class FotoModu : MonoBehaviour
    {
        public static FotoModu I { get; private set; }
        public static bool Aktif { get; private set; }
        /// <summary>Poz: 0 yok, 1 selam, 2 zafer, 3 kucak — Pose: 0 none, 1 wave, 2 victory, 3 hug</summary>
        public static int Poz { get; private set; }
        /// <summary>Kapandığı kare: aynı karedeki Esc duraklatma menüsünü açmasın — Frame it closed on, so the same Esc doesn't open the pause menu</summary>
        public static int KapanisKaresi { get; private set; } = -1;

        static readonly string[] FiltreAdlari = { "Normal", "Siyah-beyaz", "Sepya", "Canlı" };
        static readonly string[] PozAdlari = { "Poz yok", "Selam", "Zafer", "Kucak" };

        Font baslikFont, metinFont;
        Canvas tuval;
        GameObject yardim, cerceve, flas;
        Text yardimYazi, cerceveYazi, notYazi;
        Image flasResim;
        Volume hacim;
        ColorAdjustments renk;
        Vignette vinyet;
        int filtre;
        bool cerceveAcik = true, cekiliyor, eskiPP;
        float yaw, pitch, fov, eskiFov, notZamani = -10f, flasZamani = -10f;
        Vector3 konum, baslangic;
        Camera kam;

        public void Kur(Font baslik, Font metin)
        {
            I = this;
            baslikFont = baslik; metinFont = metin;
            TuvalKur();
            FiltreKur();
        }

        void OnDestroy()
        {
            if (Aktif) Kapat();
            if (tuval) Destroy(tuval.gameObject);
            if (hacim) Destroy(hacim.gameObject);
            if (I == this) I = null;
        }

        // ---------------------------------------------------------------- arayüz
        void TuvalKur()
        {
            var go = new GameObject("FotoModu_Tuval", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            DontDestroyOnLoad(go);
            tuval = go.GetComponent<Canvas>();
            tuval.renderMode = RenderMode.ScreenSpaceOverlay;
            tuval.sortingOrder = 500;
            var cs = go.GetComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1920, 1080);
            cs.matchWidthOrHeight = 0.5f;

            // Çerçeve: paylaşım kartıyla aynı dil (beyaz kenar + alt şerit) — Frame matching the share card
            cerceve = Bos(go.transform, "Cerceve");
            Tam(cerceve.GetComponent<RectTransform>());
            foreach (var (capa, boy) in new[] { (new Vector2(0.5f, 1f), new Vector2(0f, 26f)), (new Vector2(0.5f, 0f), new Vector2(0f, 26f)),
                                                (new Vector2(0f, 0.5f), new Vector2(26f, 0f)), (new Vector2(1f, 0.5f), new Vector2(26f, 0f)) })
            {
                var k = Resim(cerceve.transform, new Color(0.97f, 0.96f, 0.92f, 1f));
                var rt = k.rectTransform;
                rt.anchorMin = new Vector2(capa.x == 0.5f ? 0f : capa.x, capa.y == 0.5f ? 0f : capa.y);
                rt.anchorMax = new Vector2(capa.x == 0.5f ? 1f : capa.x, capa.y == 0.5f ? 1f : capa.y);
                rt.pivot = capa; rt.anchoredPosition = Vector2.zero; rt.sizeDelta = boy;
            }
            var serit = Resim(cerceve.transform, new Color(0.09f, 0.09f, 0.11f, 0.78f));
            Yerlestir(serit.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 26f + 36f), new Vector2(1868f, 72f));
            cerceveYazi = Yazi(serit.transform, "", 30, Color.white, baslikFont, TextAnchor.MiddleCenter);
            Tam(cerceveYazi.rectTransform);
            cerceveYazi.supportRichText = true;

            // Yardım (fotoğrafta görünmez) — Help (hidden in the shot)
            yardim = Bos(go.transform, "Yardim");
            var ya = Resim(yardim.transform, new Color(0.09f, 0.09f, 0.11f, 0.82f));
            Yerlestir(ya.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -70f), new Vector2(1500f, 92f));
            yardimYazi = Yazi(ya.transform, "", 22, Color.white, metinFont, TextAnchor.MiddleCenter);
            Tam(yardimYazi.rectTransform);
            yardimYazi.supportRichText = true;
            notYazi = Yazi(yardim.transform, "", 26, new Color32(255, 213, 74, 255), baslikFont, TextAnchor.MiddleCenter);
            notYazi.supportRichText = true;
            Yerlestir(notYazi.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -150f), new Vector2(1200f, 40f));

            flas = Bos(go.transform, "Flas");
            flasResim = Resim(flas.transform, Color.white);
            Tam(flasResim.rectTransform);
            flas.SetActive(false);
            tuval.gameObject.SetActive(false);
        }

        static GameObject Bos(Transform t, string ad)
        {
            var g = new GameObject(ad, typeof(RectTransform));
            g.transform.SetParent(t, false);
            return g;
        }

        static Image Resim(Transform t, Color c)
        {
            var g = new GameObject("Resim", typeof(RectTransform), typeof(Image));
            g.transform.SetParent(t, false);
            var im = g.GetComponent<Image>();
            im.color = c; im.raycastTarget = false;
            return im;
        }

        static Text Yazi(Transform t, string s, int boy, Color c, Font f, TextAnchor hiza)
        {
            var g = new GameObject("Yazi", typeof(RectTransform), typeof(Text));
            g.transform.SetParent(t, false);
            var y = g.GetComponent<Text>();
            y.text = s; y.fontSize = boy; y.color = c; y.font = f; y.alignment = hiza; y.raycastTarget = false;
            y.horizontalOverflow = HorizontalWrapMode.Wrap; y.verticalOverflow = VerticalWrapMode.Overflow;
            return y;
        }

        static void Tam(RectTransform rt) { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero; }

        static void Yerlestir(RectTransform rt, Vector2 capa, Vector2 konum, Vector2 boyut)
        {
            rt.anchorMin = rt.anchorMax = capa; rt.pivot = new Vector2(0.5f, 0.5f); rt.anchoredPosition = konum; rt.sizeDelta = boyut;
        }

        // ---------------------------------------------------------------- filtre (URP renk ayarı)
        void FiltreKur()
        {
            var go = new GameObject("FotoModu_Filtre");
            DontDestroyOnLoad(go);
            hacim = go.AddComponent<Volume>();
            hacim.isGlobal = true;
            hacim.priority = 100f;
            hacim.weight = 0f;
            var profil = ScriptableObject.CreateInstance<VolumeProfile>();
            renk = profil.Add<ColorAdjustments>(true);
            vinyet = profil.Add<Vignette>(true);
            hacim.sharedProfile = profil;
            FiltreUygula();
        }

        void FiltreUygula()
        {
            if (renk == null) return;
            hacim.weight = filtre == 0 ? 0f : 1f;
            switch (filtre)
            {
                case 1: renk.saturation.Override(-100f); renk.contrast.Override(18f); renk.colorFilter.Override(Color.white); vinyet.intensity.Override(0.3f); break;
                case 2: renk.saturation.Override(-100f); renk.contrast.Override(8f); renk.colorFilter.Override(new Color(1f, 0.86f, 0.66f)); vinyet.intensity.Override(0.4f); break;
                case 3: renk.saturation.Override(40f); renk.contrast.Override(22f); renk.colorFilter.Override(Color.white); vinyet.intensity.Override(0.15f); break;
                default: renk.saturation.Override(0f); renk.contrast.Override(0f); renk.colorFilter.Override(Color.white); vinyet.intensity.Override(0f); break;
            }
        }

        // ---------------------------------------------------------------- akış
        static bool Uygun()
        {
            var od = OyunDurumu.I;
            return od != null && od.IsSpawned && od.OyunAktif && !od.AraSahnede && !AraSahne.Aktif && !Bitis.Aktif && !Intro.Aktif
                   && !AtolyeArayuz.Duzenleniyor && YerelGirdi.AktifRol != Rol.Yok && KameraRig.Kamera != null;
        }

        void Update()
        {
            var kb = Keyboard.current;
            var gp = Gamepad.current;
            if (!Aktif)
            {
                if (kb != null && kb.pKey.wasPressedThisFrame && Uygun() && !YerelGirdi.ImlecSerbest) Ac();
                return;
            }
            if (!Uygun()) { Kapat(); return; }
            if (cekiliyor) return;

            bool cik = (kb != null && (kb.pKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame)) || (gp != null && gp.buttonEast.wasPressedThisFrame);
            if (cik) { Kapat(); return; }

            if (kb != null)
            {
                int f = kb.digit1Key.wasPressedThisFrame ? 0 : kb.digit2Key.wasPressedThisFrame ? 1 : kb.digit3Key.wasPressedThisFrame ? 2 : kb.digit4Key.wasPressedThisFrame ? 3 : -1;
                if (f >= 0) FiltreSec(f);
                if (kb.rKey.wasPressedThisFrame) PozSec((Poz + 1) % PozAdlari.Length);
                if (kb.cKey.wasPressedThisFrame) { cerceveAcik = !cerceveAcik; Not(cerceveAcik ? "Çerçeve açık" : "Çerçeve kapalı"); }
                if (kb.spaceKey.wasPressedThisFrame) StartCoroutine(Cek());
            }
            if (gp != null)
            {
                if (gp.buttonNorth.wasPressedThisFrame) FiltreSec((filtre + 1) % FiltreAdlari.Length);
                if (gp.buttonWest.wasPressedThisFrame) PozSec((Poz + 1) % PozAdlari.Length);
                if (gp.selectButton.wasPressedThisFrame) cerceveAcik = !cerceveAcik;
                if (gp.buttonSouth.wasPressedThisFrame) StartCoroutine(Cek());
            }
            Hareket(kb, gp);
            YazilariGuncelle();
        }

        void Ac()
        {
            kam = KameraRig.Kamera;
            Aktif = true;
            Poz = 0;
            var t = kam.transform;
            konum = baslangic = t.position;
            var e = t.rotation.eulerAngles;
            yaw = e.y; pitch = e.x > 180f ? e.x - 360f : e.x;
            fov = eskiFov = kam.fieldOfView;
            var veri = kam.GetUniversalAdditionalCameraData();
            if (veri != null) { eskiPP = veri.renderPostProcessing; veri.renderPostProcessing = true; }
            FiltreUygula();
            tuval.gameObject.SetActive(true);
            yardim.SetActive(true);
            Not("FOTOĞRAF MODU");
            SesYonetici.Cal(Ses.Tik);
            var od = OyunDurumu.I;
            if (od != null && !od.SunumModu.Value) od.FotoBildirRpc((byte)YerelGirdi.AktifRol, true);
        }

        void Kapat()
        {
            Aktif = false;
            Poz = 0;
            KapanisKaresi = Time.frameCount;
            StopAllCoroutines();
            cekiliyor = false;
            if (kam != null)
            {
                kam.fieldOfView = eskiFov;
                var veri = kam.GetUniversalAdditionalCameraData();
                if (veri != null) veri.renderPostProcessing = eskiPP;
            }
            if (hacim) hacim.weight = 0f;
            if (tuval) tuval.gameObject.SetActive(false);
            var od = OyunDurumu.I;
            if (od != null && od.IsSpawned && !od.SunumModu.Value) od.FotoBildirRpc((byte)YerelGirdi.AktifRol, false);
        }

        void FiltreSec(int f) { filtre = f; FiltreUygula(); Not("Filtre: <b>" + FiltreAdlari[f] + "</b>"); SesYonetici.Cal(Ses.Tik); }
        void PozSec(int p) { Poz = p; Not(PozAdlari[p]); SesYonetici.Cal(Ses.Tik); }
        void Not(string s) { if (notYazi) notYazi.text = s; notZamani = Time.unscaledTime; }

        void Hareket(Keyboard kb, Gamepad gp)
        {
            float dt = Time.unscaledDeltaTime;
            Vector2 bak = Vector2.zero, git = Vector2.zero;
            float dikey = 0f, zoom = 0f;
            bool hizli = false;
            var fare = Mouse.current;
            if (fare != null) { bak += fare.delta.ReadValue() * 0.12f; zoom -= fare.scroll.ReadValue().y * 0.02f; }
            if (kb != null)
            {
                git.x = (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
                git.y = (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f);
                dikey = (kb.eKey.isPressed ? 1f : 0f) - (kb.qKey.isPressed ? 1f : 0f);
                hizli = kb.leftShiftKey.isPressed;
            }
            if (gp != null)
            {
                bak += gp.rightStick.ReadValue() * 140f * dt;
                git += gp.leftStick.ReadValue();
                dikey += (gp.rightShoulder.isPressed ? 1f : 0f) - (gp.leftShoulder.isPressed ? 1f : 0f);
                zoom += (gp.leftTrigger.ReadValue() - gp.rightTrigger.ReadValue()) * 40f * dt;
            }
            yaw += bak.x;
            pitch = Mathf.Clamp(pitch - bak.y, -85f, 85f);
            fov = Mathf.Clamp(fov + zoom, 15f, 80f);
            Quaternion don = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 v = don * new Vector3(git.x, 0f, git.y) + Vector3.up * dikey;
            konum += v * (hizli ? 14f : 5f) * dt;
            // Dünyanın dışına çıkılmasın: başladığı yere en çok 25 m — Stay within 25 m of the start
            Vector3 fark = konum - baslangic;
            if (fark.magnitude > 25f) konum = baslangic + fark.normalized * 25f;
        }

        /// <summary>KameraRig her kare çağırır (fotoğraf modu kamerayı yönetir) — Called by KameraRig each frame</summary>
        public void KameraUygula(Camera c)
        {
            c.transform.SetPositionAndRotation(konum, Quaternion.Euler(pitch, yaw, 0f));
            c.fieldOfView = fov;
        }

        void YazilariGuncelle()
        {
            yardimYazi.text =
                "<b>FOTOĞRAF MODU</b>   ·   <b>WASD</b> + fare gez   ·   <b>Q/E</b> alçal/yüksel   ·   <b>Tekerlek</b> yakınlaş   ·   <b>Shift</b> hızlı\n" +
                $"<b>1-4</b> filtre: <b>{FiltreAdlari[filtre]}</b>   ·   <b>R</b> poz: <b>{PozAdlari[Poz]}</b>   ·   <b>C</b> çerçeve   ·   <b>Boşluk</b> çek   ·   <b>P</b> çık";
            notYazi.gameObject.SetActive(Time.unscaledTime - notZamani < 1.6f);
            cerceve.SetActive(cerceveAcik);
            if (cerceveAcik)
            {
                var od = OyunDurumu.I;
                string adlar = "";
                if (od != null)
                {
                    string h = od.HostAd.Value.ToString(), m = od.MisafirAd.Value.ToString();
                    adlar = h;
                    if (!string.IsNullOrWhiteSpace(m) && !od.SunumModu.Value) adlar += (adlar.Length > 0 ? " & " : "") + m;
                }
                var b = od != null ? Bolum.Get(od.BolumNo.Value) : null;
                cerceveYazi.text = "<b>KAFA NEREYE BİZ ORAYA</b>" + (b != null ? "   ·   " + TrMetin.Buyuk(b.Ad) : "") +
                                   (adlar.Length > 0 ? "   ·   " + adlar : "") + "   ·   " + System.DateTime.Now.ToString("dd.MM.yyyy");
            }
            float f = Time.unscaledTime - flasZamani;
            bool flasVar = f < 0.35f;
            if (flas.activeSelf != flasVar) flas.SetActive(flasVar);
            if (flasVar) flasResim.color = new Color(1f, 1f, 1f, 0.85f * (1f - f / 0.35f));
        }

        System.Collections.IEnumerator Cek()
        {
            cekiliyor = true;
            yardim.SetActive(false);
            flas.SetActive(false);
            yield return null;
            yield return new WaitForEndOfFrame();
            var ekran = ScreenCapture.CaptureScreenshotAsTexture();
            yardim.SetActive(true);
            cekiliyor = false;
            if (ekran == null) yield break;
            try
            {
                var png = ekran.EncodeToPNG();
                System.IO.Directory.CreateDirectory(Arayuz.KartKlasoru);
                string ad = "foto_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(Arayuz.KartKlasoru, ad), png);
                Not("Fotoğraf kaydedildi: Resimler › Kafa Nereye Kartlar  ·  F9 aç");
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("Fotoğraf kaydedilemedi: " + e.Message);
                Not("Fotoğraf kaydedilemedi.");
            }
            Destroy(ekran);
            flasZamani = Time.unscaledTime;
            SesYonetici.Cal(Ses.Ping);
        }
    }
}
