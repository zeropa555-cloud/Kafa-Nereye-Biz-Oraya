// ============================================================================
// Kafa Nereye Biz Oraya · Yaris.cs
// Mekanik: Çift Yarışı modunu yönetir: iki çift ayrı odalarda aynı bölümü geri sayımla başlatır,
//          rakibin durumu üstte canlı görünür.
// Neden:   İki çiftin aynı anda yarışmasıyla sınıfta ve arkadaş grubunda rekabet yaratmak için.
// ============================================================================

// Çift Yarışı modunu yönetir: iki çift ayrı odalarda aynı bölümü geri sayımla başlatır, rakibin durumu üstte canlı görünür.
// Runs Pair Race mode: two pairs start the same level in separate rooms with a countdown and see the rival's status live at the top.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.UI;

namespace KafaNereye
{
    /// <summary>Ayrı yarış oturumu (Relay'siz, sadece veri); kazanan kendi ölçtüğü süresi kısa olan, saatler farklı olsa da adil — Data-only session; fair timing</summary>
    public class Yaris : MonoBehaviour
    {
        public static Yaris I { get; private set; }
        const string Tur = "kn_yaris";
        public const float GeriSayim = 5f;

        ISession oturum;
        bool islem;
        float sonYazma = -10f, sonYenile = -10f;
        string sonYazilan = "";
        int sonBaslatNo;
        long baslaUtc;          // Bekleyen başlangıç (Unix ms), 0: yok — Pending start (Unix ms), 0 = none
        bool basladik;
        bool bittik; float bitisSure; int bitisDusme;
        bool oncekiYarisAktif;

        Font bf, mf;
        GameObject kok, panel, dugme, serit;
        Text panelBaslik, panelDurum, rakipYazi, bizYazi, kodYazi, seritYazi;
        InputField kodGirdi;
        Button kurBtn, katilBtn, baslatBtn, ayrilBtn, kopyalaBtn;
        bool panelAcik;

        public bool Aktif => oturum != null;
        bool Kurucu => oturum != null && oturum.IsHost;

        public void Kur(Font baslikF, Font metinF)
        {
            I = this; bf = baslikF; mf = metinF;
            kok = new GameObject("Yaris_Canvas");
            kok.transform.SetParent(transform, false);
            var c = kok.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 80;
            var o = kok.AddComponent<CanvasScaler>();
            o.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            o.referenceResolution = new Vector2(1920, 1080);
            o.matchWidthOrHeight = 0.5f;
            kok.AddComponent<GraphicRaycaster>();

            dugme = Buton(kok.transform, "ÇİFT YARIŞI", new Vector2(1, 1), new Vector2(-150, -70), new Vector2(240, 64),
                new Color32(255, 138, 61, 255), () => { panelAcik = !panelAcik; }).gameObject;

            panel = Kutu(kok.transform, "Panel", new Color32(23, 24, 29, 245), new Vector2(1, 1), new Vector2(-290, -370), new Vector2(520, 420)).gameObject;
            var s = Kutu(panel.transform, "Serit", new Color32(255, 138, 61, 255), new Vector2(0.5f, 1), new Vector2(0, -3), new Vector2(520, 6));
            panelBaslik = Yazi(panel.transform, "ÇİFT YARIŞI", 30, Color.white, bf, TextAnchor.MiddleLeft, new Vector2(0.5f, 1), new Vector2(0, -38), new Vector2(470, 40));
            panelDurum = Yazi(panel.transform, "", 18, new Color32(169, 171, 179, 255), mf, TextAnchor.UpperLeft, new Vector2(0.5f, 1), new Vector2(0, -92), new Vector2(470, 64));
            panelDurum.horizontalOverflow = HorizontalWrapMode.Wrap;

            kurBtn = Buton(panel.transform, "YARIŞ KUR", new Vector2(0.5f, 1), new Vector2(0, -170), new Vector2(470, 52), new Color32(80, 214, 120, 255), YarisKur);
            kodGirdi = Girdi(panel.transform, "Yarış kodu", new Vector2(0.5f, 1), new Vector2(-70, -240), new Vector2(330, 50));
            katilBtn = Buton(panel.transform, "KATIL", new Vector2(0.5f, 1), new Vector2(170, -240), new Vector2(130, 50), new Color32(106, 162, 255, 255), () => YarisaKatil(kodGirdi.text));

            kodYazi = Yazi(panel.transform, "", 26, new Color32(255, 213, 74, 255), bf, TextAnchor.MiddleLeft, new Vector2(0.5f, 1), new Vector2(-60, -170), new Vector2(350, 44));
            kopyalaBtn = Buton(panel.transform, "KOPYALA", new Vector2(0.5f, 1), new Vector2(175, -170), new Vector2(120, 42), new Color(1, 1, 1, 0.12f),
                () => { if (oturum != null) GUIUtility.systemCopyBuffer = oturum.Code; });
            rakipYazi = Yazi(panel.transform, "", 20, Color.white, mf, TextAnchor.MiddleLeft, new Vector2(0.5f, 1), new Vector2(0, -222), new Vector2(470, 34));
            bizYazi = Yazi(panel.transform, "", 20, Color.white, mf, TextAnchor.MiddleLeft, new Vector2(0.5f, 1), new Vector2(0, -258), new Vector2(470, 34));
            baslatBtn = Buton(panel.transform, "YARIŞI BAŞLAT", new Vector2(0.5f, 1), new Vector2(-62, -330), new Vector2(346, 56), new Color32(255, 138, 61, 255), Baslat);
            ayrilBtn = Buton(panel.transform, "AYRIL", new Vector2(0.5f, 1), new Vector2(178, -330), new Vector2(114, 56), new Color(1, 1, 1, 0.12f), () => _ = Ayril());
            var not = Yazi(panel.transform, "Odayı kuranlar aynı yarış koduna girer. Başlatınca seçili bölüm iki odada aynı anda başlar.",
                15, new Color32(130, 132, 140, 255), mf, TextAnchor.UpperLeft, new Vector2(0.5f, 1), new Vector2(0, -384), new Vector2(470, 40));
            not.horizontalOverflow = HorizontalWrapMode.Wrap;

            var sr = Kutu(kok.transform, "Serit", new Color32(18, 19, 24, 225), new Vector2(0.5f, 1), new Vector2(0, -186), new Vector2(760, 44));
            serit = sr.gameObject;
            seritYazi = Yazi(sr.transform, "", 20, Color.white, bf, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(740, 40));
            seritYazi.supportRichText = true;

            panel.SetActive(false);
            serit.SetActive(false);
        }

        // Oturum — Session
        async void YarisKur()
        {
            if (islem || oturum != null) return;
            islem = true; panelDurum.text = "Yarış kuruluyor...";
            try
            {
                await Arkadaslar.ServisleriHazirla();
                oturum = await MultiplayerService.Instance.CreateSessionAsync(new SessionOptions { MaxPlayers = 2, IsPrivate = true, Type = Tur });
                Bagla();
                panelDurum.text = "Kodu rakip çiftin odasını kurana gönder.";
            }
            catch (Exception e) { Debug.LogException(e); panelDurum.text = "Yarış kurulamadı. İnternet ve Unity Cloud ayarını kontrol et."; oturum = null; }
            islem = false;
        }

        async void YarisaKatil(string kod)
        {
            kod = (kod ?? "").Trim().ToUpperInvariant();
            if (islem || oturum != null) return;
            if (kod.Length == 0) { panelDurum.text = "Önce yarış kodunu yaz."; return; }
            islem = true; panelDurum.text = "Yarışa bağlanılıyor...";
            try
            {
                await Arkadaslar.ServisleriHazirla();
                oturum = await MultiplayerService.Instance.JoinSessionByCodeAsync(kod, new JoinSessionOptions { Type = Tur });
                Bagla();
                panelDurum.text = "Yarışa girdin. Yarışı kuran başlatacak.";
            }
            catch (Exception e) { Debug.LogException(e); panelDurum.text = "Yarışa girilemedi. Kod doğru mu?"; oturum = null; }
            islem = false;
        }

        void Bagla()
        {
            sonYazilan = ""; sonYazma = -10f; sonBaslatNo = SayiOku(oturum, "n"); baslaUtc = 0; basladik = false; bittik = false;
            oturum.Changed += Degisti;
            oturum.RemovedFromSession += Koptu;
            oturum.Deleted += Koptu;
        }

        void Koptu()
        {
            if (oturum != null) { oturum.Changed -= Degisti; oturum.RemovedFromSession -= Koptu; oturum.Deleted -= Koptu; }
            oturum = null; baslaUtc = 0; basladik = false;
            if (panelDurum) panelDurum.text = "Yarış oturumu kapandı.";
        }

        async Task Ayril()
        {
            var s = oturum;
            Koptu();
            if (s != null) { try { await s.LeaveAsync(); } catch (Exception e) { Debug.LogWarning("Yarıştan çıkılamadı: " + e.Message); } }
            if (panelDurum) panelDurum.text = "";
        }

        void OnDestroy() { if (oturum != null) _ = Ayril(); if (I == this) I = null; }

        static int SayiOku(ISession s, string k) =>
            s != null && s.Properties != null && s.Properties.TryGetValue(k, out var p) && int.TryParse(p.Value, out int v) ? v : 0;

        void Degisti()
        {
            if (oturum == null) return;
            int n = SayiOku(oturum, "n");
            if (n != sonBaslatNo && n > 0)
            {
                sonBaslatNo = n;
                if (oturum.Properties.TryGetValue("t", out var tp) && long.TryParse(tp.Value, out long t)) baslaUtc = t;
                basladik = false; bittik = false;
            }
        }

        /// <summary>Rakibin son durumu: "durum|süre|düşme|ad" (B hazır değil, H hazır, O oynuyor, S bitti) — Rival status (B/H/O/S)</summary>
        string[] Rakip()
        {
            if (oturum == null || oturum.Players == null) return null;
            foreach (var p in oturum.Players)
            {
                if (oturum.CurrentPlayer != null && p.Id == oturum.CurrentPlayer.Id) continue;
                if (p.Properties != null && p.Properties.TryGetValue("d", out var d) && !string.IsNullOrEmpty(d.Value)) return d.Value.Split('|');
                return new[] { "B", "0", "0", "" };
            }
            return null;
        }

        static bool OdamHazir(OyunDurumu od) =>
            od != null && od.IsSpawned && od.IsServer &&
            (od.SunumModu.Value || (od.Faz == Asama.Lobi && od.KafaId.Value != OyunDurumu.Bos && od.BedenId.Value != OyunDurumu.Bos));

        string BenimDurum(OyunDurumu od)
        {
            string ad = od != null && od.IsSpawned ? Ortak(od) : "";
            if (bittik) return $"S|{bitisSure:F1}|{bitisDusme}|{ad}";
            if (od != null && od.IsSpawned && od.YarisModu.Value && od.Faz == Asama.Oyun) return $"O|{od.GecenSure:F0}|{od.Dusme.Value}|{ad}";
            return (OdamHazir(od) ? "H" : "B") + $"|0|0|{ad}";
        }

        static string Ortak(OyunDurumu od)
        {
            string h = od.HostAd.Value.ToString(), m = od.MisafirAd.Value.ToString();
            if (od.SunumModu.Value || string.IsNullOrWhiteSpace(m)) return string.IsNullOrWhiteSpace(h) ? "?" : h;
            return (string.IsNullOrWhiteSpace(h) ? "?" : h) + " & " + m;
        }

        async void Baslat()
        {
            var od = OyunDurumu.I;
            if (!Kurucu || islem) return;
            var r = Rakip();
            if (r == null) { panelDurum.text = "Rakip çift henüz yarışa girmedi."; return; }
            if (r[0] != "H") { panelDurum.text = "Rakip çiftin odası hazır değil."; return; }
            if (!OdamHazir(od)) { panelDurum.text = "Önce odanı kur, iki rol de dolsun (ya da sunum modunu aç)."; return; }
            islem = true;
            try
            {
                var h = oturum.AsHost();
                long t = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + (long)(GeriSayim * 1000);
                h.SetProperty("b", new SessionProperty(od.SeciliBolum.Value.ToString(), VisibilityPropertyOptions.Member));
                h.SetProperty("t", new SessionProperty(t.ToString(), VisibilityPropertyOptions.Member));
                h.SetProperty("n", new SessionProperty((sonBaslatNo + 1).ToString(), VisibilityPropertyOptions.Member));
                await h.SavePropertiesAsync();
                Degisti();
                panelAcik = false;
            }
            catch (Exception e) { Debug.LogException(e); panelDurum.text = "Yarış başlatılamadı."; }
            islem = false;
        }

        void Update()
        {
            var nm = NetworkManager.Singleton;
            var od = OyunDurumu.I;
            bool bagli = nm != null && nm.IsListening && od != null && od.IsSpawned;
            bool sunucu = bagli && nm.IsServer;
            bool oyunda = bagli && od.Faz != Asama.Lobi;

            // Bölüm sonu geldiyse süreyi sakla — Store time when the level ends
            if (sunucu && od.YarisModu.Value && od.Faz == Asama.BolumSonu && basladik && !bittik)
            {
                bittik = true; bitisSure = SonSure; bitisDusme = od.Dusme.Value;
            }
            if (sunucu && od.YarisModu.Value && od.Faz == Asama.Oyun) SonSure = od.GecenSure;
            if (sunucu && oncekiYarisAktif && !od.YarisModu.Value) basladik = false;
            oncekiYarisAktif = sunucu && od.YarisModu.Value;

            if (oturum != null)
            {
                if (baslaUtc > 0 && !basladik && DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() >= baslaUtc)
                {
                    basladik = true; baslaUtc = 0; bittik = false;
                    if (sunucu && OdamHazir(od) && int.TryParse(oturum.Properties.TryGetValue("b", out var bp) ? bp.Value : "0", out int b))
                        od.YarisBaslatRpc(b);
                    else if (panelDurum) panelDurum.text = "Yarış başladı ama odan hazır değildi.";
                }
                // Durumu değiştikçe yaz, en sık 1,5 sn'de bir — Write status on change, at most every 1.5 s
                string d = BenimDurum(od);
                if (d != sonYazilan && Time.unscaledTime - sonYazma > 1.5f && oturum.CurrentPlayer != null)
                {
                    sonYazilan = d; sonYazma = Time.unscaledTime;
                    oturum.CurrentPlayer.SetProperty("d", new PlayerProperty(d, VisibilityPropertyOptions.Member));
                    _ = Kaydet();
                }
                if (Time.unscaledTime - sonYenile > 4f) { sonYenile = Time.unscaledTime; _ = Yenile(); }
            }

            // Şerit metnini odayı kuran hesaplar, misafire ağdan gider — Host builds the strip text; sent to guest over network
            if (sunucu)
            {
                string yazi = SeritMetni();
                if (od.RakipYazi.Value.ToString() != yazi) od.RakipYazi.Value = yazi;
            }

            ArayuzGuncelle(bagli, oyunda, od);
        }

        float SonSure;

        async Task Kaydet() { try { await oturum.SaveCurrentPlayerDataAsync(); } catch (Exception e) { Debug.LogWarning("Yarış durumu yazılamadı: " + e.Message); } }
        async Task Yenile() { try { if (oturum != null) { await oturum.RefreshAsync(); Degisti(); } } catch { } }

        static string Sure(float s) { int t = Mathf.Max(0, Mathf.RoundToInt(s)); return $"{t / 60:00}:{t % 60:00}"; }

        string SeritMetni()
        {
            if (oturum == null) return "";
            if (baslaUtc > 0 && !basladik)
            {
                long kalan = baslaUtc - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                return $"<color=#FF8A3D>ÇİFT YARIŞI</color>   başlıyor:  <b>{Mathf.CeilToInt(Mathf.Max(0, kalan) / 1000f)}</b>";
            }
            var od = OyunDurumu.I;
            bool yarista = od != null && od.YarisModu.Value || bittik;
            if (!yarista) return "";
            var r = Rakip();
            if (r == null || r.Length < 4) return "<color=#FF8A3D>ÇİFT YARIŞI</color>   Rakip bekleniyor...";
            float.TryParse(r[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float rs);
            string rad = string.IsNullOrEmpty(r[3]) ? "Rakip" : r[3];
            if (bittik && r[0] == "S")
                return bitisSure <= rs
                    ? $"<color=#50D678>KAZANDINIZ!</color>   {Sure(bitisSure)}   ·   {rad} {Sure(rs)}"
                    : $"<color=#FF8A3D>RAKİP KAZANDI</color>   {rad} {Sure(rs)}   ·   siz {Sure(bitisSure)}";
            if (bittik) return $"<color=#FFD54A>BİTİRDİNİZ</color>  {Sure(bitisSure)}   ·   {rad} hâlâ oynuyor";
            if (r[0] == "S") return $"<color=#FF8A3D>RAKİP BİTİRDİ</color>  {Sure(rs)}   ·   acele edin!";
            return $"<color=#FF8A3D>ÇİFT YARIŞI</color>   {rad}:  {Sure(rs)}   ·   düşme {r[2]}";
        }

        void ArayuzGuncelle(bool bagli, bool oyunda, OyunDurumu od)
        {
            if (kok == null) return;
            bool menuVeLobi = !bagli || od.Faz == Asama.Lobi;
            bool duraklatildi = bagli && oyunda && YerelGirdi.ImlecSerbest;
            bool odaKurucu = !bagli || (NetworkManager.Singleton.IsServer);
            // Düğme: menü/lobide sadece odayı kurana; oyunda duraklatınca da (sunum için) — Button: host only in menu/lobby, also when paused
            bool dugmeGorunur = odaKurucu && (menuVeLobi || (duraklatildi && oturum != null)) && !Intro.Aktif;
            dugme.SetActive(dugmeGorunur);
            // Lobide sağ üstte AYRIL var: düğme onun soluna, panel altına — In lobby LEAVE is top-right: button goes left of it
            bool lobide = bagli && od.Faz == Asama.Lobi;
            ((RectTransform)dugme.transform).anchoredPosition = lobide ? new Vector2(-390, -70) : new Vector2(-150, -70);
            ((RectTransform)panel.transform).anchoredPosition = lobide ? new Vector2(-530, -370) : new Vector2(-290, -370);
            if (!dugmeGorunur) panelAcik = false;
            panel.SetActive(panelAcik);

            string sYazi = bagli ? od.RakipYazi.Value.ToString() : "";
            serit.SetActive(bagli && oyunda && sYazi.Length > 0);
            if (serit.activeSelf) seritYazi.text = sYazi;

            if (!panelAcik) return;
            bool varMi = oturum != null;
            kurBtn.gameObject.SetActive(!varMi);
            kodGirdi.gameObject.SetActive(!varMi);
            katilBtn.gameObject.SetActive(!varMi);
            kodYazi.gameObject.SetActive(varMi);
            kopyalaBtn.gameObject.SetActive(varMi);
            rakipYazi.gameObject.SetActive(varMi);
            bizYazi.gameObject.SetActive(varMi);
            baslatBtn.gameObject.SetActive(varMi && Kurucu);
            ayrilBtn.gameObject.SetActive(varMi);
            if (!varMi) return;
            if (bittik) panelDurum.text = SeritMetni();
            kodYazi.text = "Kod: " + oturum.Code;
            var r = Rakip();
            rakipYazi.text = r == null ? "Rakip çift: bekleniyor..."
                : "Rakip çift" + (string.IsNullOrEmpty(r[3]) ? "" : " (" + r[3] + ")") + ": " +
                  (r[0] == "H" ? "<color=#50D678>hazır</color>" : r[0] == "O" ? "oynuyor" : r[0] == "S" ? "bitirdi" : "<color=#FFD54A>odası hazır değil</color>");
            rakipYazi.supportRichText = true;
            bizYazi.supportRichText = true;
            bizYazi.text = "Sizin odanız: " + (OdamHazir(od) ? "<color=#50D678>hazır</color>" : "<color=#FFD54A>odayı kur, iki rol dolsun</color>");
        }

        // Küçük UI yardımcıları — Small UI helpers
        Image Kutu(Transform t, string ad, Color renk, Vector2 capa, Vector2 konum, Vector2 boyut)
        {
            var go = new GameObject(ad, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(t, false);
            var im = go.GetComponent<Image>();
            im.color = renk;
            if (Arayuz.YuvarlakOrtak != null && boyut.y > 8f) { im.sprite = Arayuz.YuvarlakOrtak; im.type = Image.Type.Sliced; }
            var rt = im.rectTransform;
            rt.anchorMin = rt.anchorMax = capa; rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = konum; rt.sizeDelta = boyut;
            return im;
        }

        Text Yazi(Transform t, string s, int boyut, Color renk, Font f, TextAnchor hiza, Vector2 capa, Vector2 konum, Vector2 alan)
        {
            var go = new GameObject("Yazi", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(t, false);
            var x = go.GetComponent<Text>();
            x.font = f; x.text = s; x.fontSize = boyut; x.color = renk; x.alignment = hiza; x.raycastTarget = false;
            x.supportRichText = true;
            var rt = x.rectTransform;
            rt.anchorMin = rt.anchorMax = capa; rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = konum; rt.sizeDelta = alan;
            return x;
        }

        Button Buton(Transform t, string s, Vector2 capa, Vector2 konum, Vector2 boyut, Color renk, UnityEngine.Events.UnityAction tik)
        {
            var im = Kutu(t, "Buton_" + s, renk, capa, konum, boyut);
            var b = im.gameObject.AddComponent<Button>();
            b.onClick.AddListener(tik);
            bool acik = renk.r + renk.g + renk.b > 1.6f;
            Yazi(im.transform, s, 24, acik ? (Color)new Color32(23, 24, 29, 255) : Color.white, bf, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Vector2.zero, boyut);
            return b;
        }

        InputField Girdi(Transform t, string yer, Vector2 capa, Vector2 konum, Vector2 boyut)
        {
            var im = Kutu(t, "Girdi", new Color(1, 1, 1, 0.95f), capa, konum, boyut);
            var g = im.gameObject.AddComponent<InputField>();
            var yz = Yazi(im.transform, "", 28, new Color32(23, 24, 29, 255), bf, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Vector2.zero, boyut);
            yz.supportRichText = false;
            var py = Yazi(im.transform, yer, 22, new Color(0.45f, 0.45f, 0.5f), mf, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Vector2.zero, boyut);
            g.textComponent = yz; g.placeholder = py; g.characterLimit = 12;
            g.onValidateInput = (metin, i, ch) => char.IsLetterOrDigit(ch) ? char.ToUpperInvariant(ch) : '\0';
            return g;
        }
    }
}
