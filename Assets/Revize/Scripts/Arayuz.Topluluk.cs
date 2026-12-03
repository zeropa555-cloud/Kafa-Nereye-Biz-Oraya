// ============================================================================
// Kafa Nereye Biz Oraya · Arayuz.Topluluk.cs
// Mekanik: Arayüzün topluluk kısmı: ana menüdeki TOPLULUK sayfası, lobideki topluluk seçicisi ve
//          duygu ifadesi bildirimi.
// Neden:   Topluluk özelliklerini ana arayüzden ayırıp okunur tutmak için (partial class).
// ============================================================================

// Arayüzün topluluk kısmı: ana menüdeki TOPLULUK sayfası, lobideki topluluk seçicisi ve duygu ifadesi bildirimi.
// Community part of the UI: the main-menu COMMUNITY page, the lobby picker and the emote toast.

using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace KafaNereye
{
    public partial class Arayuz
    {
        /// <summary>Tekrar kullanılan liste: sekmeler, satırlar, sayfa düğmeleri — Reusable list: tabs, rows, paging</summary>
        class TListe
        {
            public Button[] Sekme = new Button[3];
            public Image[] Arka;
            public Text[] Bilgi;
            public Button[] Eylem, Begen, Sikayet;
            public Text Durum, SayfaYazi;
            public int SekmeNo, Sayfa, Satir;
            public bool Mesgul;
            public Action<Topluluk.Kayit> EylemFn;
            public Topluluk.Kayit[] Liste => SekmeNo == 0 ? Topluluk.EnCok : SekmeNo == 1 ? Topluluk.Yeni : Topluluk.Editor;
        }

        static readonly Color ToplulukMor = new Color32(197, 139, 255, 255);

        GameObject sTopluluk, lobiTopluluk;
        TListe menuListe, lobiListe;
        Text tSecili;
        Button tTek, tArkadas, lobiToplulukBtn;
        Text lobiToplulukYazi;
        Image ifadeArka, ifadeIkon;
        Text ifadeYazi;
        float ifadeZamani = -10f;

        // ---------------------------------------------------------------- liste — list
        TListe ListeKur(Transform t, float x0, float y0, int satir, string eylemAdi, Action<Topluluk.Kayit> eylem)
        {
            var l = new TListe { Satir = satir, EylemFn = eylem };
            string[] sekmeler = { "EN BEĞENİLEN", "EN YENİ", "EDİTÖRÜN SEÇİMİ" };
            for (int i = 0; i < 3; i++)
            {
                int k = i;
                l.Sekme[i] = Buton(t, sekmeler[i], new Vector2(x0 + 125 + i * 260, y0 - 30), new Vector2(250, 52), Hayalet, Color.white,
                    () => { l.SekmeNo = k; l.Sayfa = 0; l.Durum.text = ""; ListeYaz(l); }, 20);
            }
            Buton(t, "YENİLE", new Vector2(x0 + 895, y0 - 30), new Vector2(190, 52), Hayalet, Color.white, () => ListeYenile(l), 20);

            l.Arka = new Image[satir]; l.Bilgi = new Text[satir];
            l.Eylem = new Button[satir]; l.Begen = new Button[satir]; l.Sikayet = new Button[satir];
            for (int i = 0; i < satir; i++)
            {
                int k = i;
                float y = y0 - 95 - i * 50;
                l.Arka[i] = Kutu(t, "Satir", new Color(1f, 1f, 1f, 0.035f));
                l.Arka[i].raycastTarget = false;
                Yerlestir(l.Arka[i].rectTransform, new Vector2(0, 1), new Vector2(x0 + 495, y), new Vector2(990, 44));
                l.Bilgi[i] = Yazi(t, "", 20, Color.white, metinFont, TextAnchor.MiddleLeft);
                l.Bilgi[i].horizontalOverflow = HorizontalWrapMode.Overflow;
                Yerlestir(l.Bilgi[i].rectTransform, new Vector2(0, 1), new Vector2(x0 + 300, y), new Vector2(570, 40));
                l.Eylem[i] = Buton(t, eylemAdi, new Vector2(x0 + 660, y), new Vector2(130, 40), new Color32(80, 214, 120, 255), Koyu, () => ListeEylem(l, k), 18);
                l.Begen[i] = Buton(t, "BEĞEN", new Vector2(x0 + 805, y), new Vector2(150, 40), Renkler.Kafa, Koyu, () => ListeOyla(l, k, true), 16);
                l.Sikayet[i] = Buton(t, "ŞİKAYET", new Vector2(x0 + 935, y), new Vector2(100, 40), Hayalet, Soluk, () => ListeOyla(l, k, false), 14);
            }
            float fy = y0 - 95 - satir * 50 - 6;
            Buton(t, "<", new Vector2(x0 + 30, fy), new Vector2(60, 46), Hayalet, Color.white, () => { l.Sayfa = Mathf.Max(0, l.Sayfa - 1); ListeYaz(l); }, 24);
            l.SayfaYazi = Yazi(t, "1/1", 20, Soluk, metinFont, TextAnchor.MiddleCenter);
            Yerlestir(l.SayfaYazi.rectTransform, new Vector2(0, 1), new Vector2(x0 + 105, fy), new Vector2(90, 46));
            Buton(t, ">", new Vector2(x0 + 180, fy), new Vector2(60, 46), Hayalet, Color.white, () => { l.Sayfa++; ListeYaz(l); }, 24);
            l.Durum = Yazi(t, "", 20, Sari, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(l.Durum.rectTransform, new Vector2(0, 1), new Vector2(x0 + 620, fy), new Vector2(740, 46));
            return l;
        }

        void ListeYaz(TListe l)
        {
            if (l == null) return;
            for (int i = 0; i < 3; i++)
            {
                bool s = i == l.SekmeNo;
                l.Sekme[i].GetComponent<Image>().color = s ? ToplulukMor : Hayalet;
                l.Sekme[i].GetComponentInChildren<Text>().color = s ? Koyu : Color.white;
            }
            var liste = l.Liste;
            int sayfaSayisi = Mathf.Max(1, (liste.Length + l.Satir - 1) / l.Satir);
            l.Sayfa = Mathf.Clamp(l.Sayfa, 0, sayfaSayisi - 1);
            l.SayfaYazi.text = $"{l.Sayfa + 1}/{sayfaSayisi}";
            for (int i = 0; i < l.Satir; i++)
            {
                int n = l.Sayfa * l.Satir + i;
                var k = n < liste.Length ? liste[n] : null;
                bool var_ = k != null, ed = var_ && k.Editor;
                l.Bilgi[i].gameObject.SetActive(var_);
                l.Eylem[i].gameObject.SetActive(var_);
                l.Begen[i].gameObject.SetActive(var_ && !ed);
                l.Sikayet[i].gameObject.SetActive(var_ && !ed);
                bool secili = var_ && Topluluk.Secili != null && Topluluk.Secili.k == k.k;
                l.Arka[i].color = secili ? (Color)new Color32(197, 139, 255, 60) : new Color(1f, 1f, 1f, var_ ? 0.035f : 0f);
                if (!var_) continue;
                bool bitti = Topluluk.BittiMi(k.k);
                l.Bilgi[i].text = $"<b>{k.a}</b>  <color=#AAACB4>· {k.y}</color>" +
                                  (ed ? "" : $"  <color=#FF8A3D>{k.b} beğeni</color>") +
                                  (bitti ? "  <color=#50D678>BİTTİ</color>" : "");
                if (ed) continue;
                bool begendi = Topluluk.Begenilen.Contains(k.i);
                l.Begen[i].interactable = bitti && !begendi;
                l.Begen[i].GetComponent<Image>().color = begendi ? (Color)new Color32(60, 62, 70, 255) : bitti ? Renkler.Kafa : Hayalet;
                var bt = l.Begen[i].GetComponentInChildren<Text>();
                bt.text = begendi ? "BEĞENDİN" : bitti ? "BEĞEN" : "BİTİR, BEĞEN";
                bt.color = bitti && !begendi ? Koyu : Soluk;
            }
            if (liste.Length == 0 && string.IsNullOrEmpty(l.Durum.text) && l.SekmeNo != 2)
                l.Durum.text = Topluluk.Yuklendi ? "Henüz bölüm yok. Atölyede kurup ilk sen gönder!" : "";
        }

        async void ListeYenile(TListe l)
        {
            if (l == null || l.Mesgul) return;
            l.Mesgul = true;
            l.Durum.text = "Topluluk yükleniyor...";
            string hata = await Topluluk.Yenile();
            if (this == null) return;
            l.Mesgul = false;
            if (hata != null && !Topluluk.Yuklendi) l.SekmeNo = 2; // İnternet yok: editörün seçimi — Offline: editor's picks
            l.Durum.text = hata ?? "";
            ListeYaz(l);
        }

        void ListeEylem(TListe l, int satir)
        {
            var liste = l.Liste;
            int n = l.Sayfa * l.Satir + satir;
            if (n >= liste.Length) return;
            l.EylemFn?.Invoke(liste[n]);
            ListeYaz(l);
        }

        async void ListeOyla(TListe l, int satir, bool begen)
        {
            var liste = l.Liste;
            int n = l.Sayfa * l.Satir + satir;
            if (l.Mesgul || n >= liste.Length) return;
            l.Mesgul = true;
            l.Durum.text = begen ? "Beğeni gönderiliyor..." : "Şikayet gönderiliyor...";
            string m = await Topluluk.Oyla(liste[n], begen);
            if (this == null) return;
            l.Mesgul = false;
            l.Durum.text = m ?? "";
            ListeYaz(l);
        }

        // ---------------------------------------------------------------- ana menü sayfası — main menu page
        void ToplulukSayfasiKur(float x)
        {
            sTopluluk = Sayfa("Topluluk");
            SayfaBasligi(sTopluluk.transform, "TOPLULUK", "Oyuncuların atölyede kurduğu bölümler. Seç, tek başına ya da arkadaşınla oyna.", x);
            menuListe = ListeKur(sTopluluk.transform, 90f, -545f, 5, "SEÇ", k => { Topluluk.Secili = k; SeciliYaz(); });
            GeriButonu(sTopluluk.transform, x, -985);
            tSecili = Yazi(sTopluluk.transform, "", 20, Color.white, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(tSecili.rectTransform, new Vector2(0, 1), new Vector2(530, -985), new Vector2(340, 62));
            tTek = Buton(sTopluluk.transform, "TEK BAŞINA OYNA", new Vector2(820, -985), new Vector2(220, 62), Sari, Koyu, ToplulukTekOyna, 19);
            tArkadas = Buton(sTopluluk.transform, "ARKADAŞLA OYNA", new Vector2(1050, -985), new Vector2(220, 62), Renkler.Kafa, Koyu, ToplulukArkadasla, 19);
        }

        void ToplulukSayfasiAcildi()
        {
            SeciliYaz();
            ListeYaz(menuListe);
            ListeYenile(menuListe);
        }

        void SeciliYaz()
        {
            if (tSecili == null) return;
            var k = Topluluk.Secili;
            tSecili.text = k == null ? "<color=#AAACB4>Listeden bir bölüm SEÇ.</color>" : $"<color=#AAACB4>Seçili:</color> <b>{k.a}</b>";
            tTek.interactable = tArkadas.interactable = k != null;
            tTek.GetComponent<Image>().color = k != null ? Sari : Hayalet;
            tArkadas.GetComponent<Image>().color = k != null ? Renkler.Kafa : Hayalet;
            ListeYaz(menuListe);
        }

        void ToplulukTekOyna()
        {
            var k = Topluluk.Secili;
            if (k == null || AgBaglanti.I == null) return;
            AgBaglanti.I.ToplulukBaslat(k.k, k.a);
        }

        void ToplulukArkadasla()
        {
            if (Topluluk.Secili == null) return;
            Sayfa(sOnline);
            Durum("ODA KUR'a bas, arkadaşını davet et. Lobide TOPLULUK'tan bölümü başlatın.");
        }

        /// <summary>Tek kişilik topluluk bölümü bitti: menüdeki topluluk sayfasına dön — Solo community level finished: back to the menu page</summary>
        public void ToplulukBitti()
        {
            var od = OyunDurumu.I;
            if (od != null && od.SunumModu.Value && AgBaglanti.I != null) AgBaglanti.I.Ayril();
            if (sTopluluk != null) Sayfa(sTopluluk);
        }

        // ---------------------------------------------------------------- lobi — lobby
        void LobiToplulukKur()
        {
            lobiToplulukBtn = Buton(lobi.transform, "TOPLULUK", new Vector2(1682, -915), new Vector2(236, 100), KartRenk, Color.white, LobiToplulukAc, 28);
            lobiToplulukYazi = lobiToplulukBtn.GetComponentInChildren<Text>();
            lobiToplulukYazi.supportRichText = true;
        }

        void LobiToplulukGuncelle(bool host, bool ikiKisi)
        {
            if (lobiToplulukBtn == null) return;
            bool acik = host && ikiKisi;
            lobiToplulukBtn.interactable = acik;
            lobiToplulukBtn.GetComponent<Image>().color = acik ? ToplulukMor : KartRenk;
            lobiToplulukYazi.color = acik ? Koyu : Color.white;
            string alt = !host ? "odayı kuran seçer" : !ikiKisi ? "önce rol seçin"
                       : Topluluk.Secili != null ? Kisalt(Topluluk.Secili.a, 18) : "bölüm seç";
            lobiToplulukYazi.text = "TOPLULUK\n<size=18>" + alt + "</size>";
        }

        static string Kisalt(string s, int n) => string.IsNullOrEmpty(s) || s.Length <= n ? s : s.Substring(0, n - 1) + "…";

        void LobiToplulukAc()
        {
            var od = OyunDurumu.I;
            if (od == null || lobi == null) return;
            if (lobiTopluluk == null)
            {
                lobiTopluluk = Bos(lobi.transform, "ToplulukSecici");
                Tam(lobiTopluluk);
                var perde = lobiTopluluk.AddComponent<Image>();
                perde.color = new Color(0f, 0f, 0f, 0.62f); // Arkadaki butonlara tıklanmasın — Block clicks behind
                var kart = Kutu(lobiTopluluk.transform, "Kart", new Color32(28, 29, 35, 250));
                Yerlestir(kart.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -20), new Vector2(1100, 600));
                Golge(kart, 8);
                var bas = Yazi(kart.transform, "TOPLULUK BÖLÜMÜ SEÇ", 36, Color.white, baslikFont, TextAnchor.MiddleLeft);
                Yerlestir(bas.rectTransform, new Vector2(0, 1), new Vector2(445, -55), new Vector2(760, 50));
                var ac = Yazi(kart.transform, "OYNA'ya basınca bölüm ikinizde birden açılır.", 20, Soluk, metinFont, TextAnchor.MiddleLeft);
                Yerlestir(ac.rectTransform, new Vector2(0, 1), new Vector2(445, -95), new Vector2(760, 30));
                Buton(kart.transform, "KAPAT", new Vector2(-115, -60), new Vector2(170, 56), Hayalet, Soluk, () => lobiTopluluk.SetActive(false), 22, new Vector2(1f, 1f));
                lobiListe = ListeKur(kart.transform, 55f, -125f, 7, "OYNA", k =>
                {
                    Topluluk.Secili = k;
                    var o = OyunDurumu.I;
                    if (o != null) o.ToplulukOynaRpc(new FixedString512Bytes(k.k), new FixedString64Bytes(Kisalt(k.a, 24)));
                    if (lobiTopluluk) lobiTopluluk.SetActive(false);
                });
            }
            lobiTopluluk.SetActive(true);
            lobiTopluluk.transform.SetAsLastSibling();
            ListeYaz(lobiListe);
            if (!Topluluk.Yuklendi) ListeYenile(lobiListe);
        }

        // ---------------------------------------------------------------- duygu ifadesi bildirimi — emote toast
        void IfadeKur()
        {
            ifadeArka = Kutu(hud.transform, "Ifade", HudPanel);
            ifadeArka.raycastTarget = false;
            Yerlestir(ifadeArka.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -338), new Vector2(380, 64));
            Golge(ifadeArka, 6);
            var ig = new GameObject("Ikon", typeof(RectTransform), typeof(Image));
            ig.transform.SetParent(ifadeArka.transform, false);
            ifadeIkon = ig.GetComponent<Image>();
            ifadeIkon.raycastTarget = false;
            ifadeIkon.preserveAspect = true;
            Yerlestir(ifadeIkon.rectTransform, new Vector2(0f, 0.5f), new Vector2(42, 0), new Vector2(44, 44));
            ifadeYazi = Yazi(ifadeArka.transform, "", 28, Color.white, baslikFont, TextAnchor.MiddleLeft);
            Yerlestir(ifadeYazi.rectTransform, new Vector2(0f, 0.5f), new Vector2(220, 0), new Vector2(290, 60));
            ifadeArka.gameObject.SetActive(false);
        }

        public void IfadeGoster(Rol gonderen, int no)
        {
            if (ifadeArka == null) return;
            var od = OyunDurumu.I;
            bool ben = od != null && !od.SunumModu.Value && od.YerelRol == gonderen;
            ifadeIkon.sprite = Ifade.Ikon(no);
            ifadeIkon.color = Renkler.Of(gonderen);
            ifadeIkon.enabled = ifadeIkon.sprite != null;
            ifadeYazi.text = $"<color={Renkler.Hex(gonderen)}>{(ben ? "SEN" : Renkler.Ad(gonderen))}</color> {(ben ? Ifade.FiillerSen[no] : Ifade.Fiiller[no])}";
            ifadeZamani = Time.unscaledTime;
        }

        void IfadeGuncelle()
        {
            if (ifadeArka == null) return;
            float t = Time.unscaledTime - ifadeZamani;
            bool goster = t < 2.2f;
            if (ifadeArka.gameObject.activeSelf != goster) ifadeArka.gameObject.SetActive(goster);
            if (!goster) return;
            float giris = Mathf.Clamp01(t / 0.15f);
            ifadeArka.rectTransform.localScale = Vector3.one * (Mathf.Lerp(0.6f, 1f, 1f - Mathf.Pow(1f - giris, 3f)) * hudOlcek);
        }
    }
}
