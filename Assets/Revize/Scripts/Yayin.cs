// ============================================================================
// Kafa Nereye Biz Oraya · Yayin.cs
// Mekanik: Yayıncı modu: Twitch izleyicileri sohbetten oy verir, kazanan etki her 30 saniyede 15
//          saniyeliğine oyunu değiştirir.
// Neden:   Twitch izleyicisini oyuna katarak yayında oyunun yayılmasını sağlamak için.
// ============================================================================

// Yayıncı modu: Twitch izleyicileri sohbetten oy verir, kazanan etki her 30 saniyede 15 saniyeliğine oyunu değiştirir.
// Streamer mode: Twitch viewers vote in chat, and every 30 seconds the winning effect changes the game for 15 seconds.

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace KafaNereye
{
    /// <summary>Komutlar: !hizli !sessiz !isaretsiz !alkis; sohbet anonim okunur, sadece odayı kuran dinler — Chat read anonymously, host only</summary>
    public class Yayin : MonoBehaviour
    {
        public const float OyPenceresi = 30f, EtkiSuresi = 15f;
        public const byte Alkis = 200;

        public static string Kanal
        {
            get => PlayerPrefs.GetString("kn_twitch", "");
            set { PlayerPrefs.SetString("kn_twitch", Temizle(value)); PlayerPrefs.Save(); }
        }

        public static string Temizle(string s)
        {
            s = (s ?? "").Trim().ToLowerInvariant();
            int i = s.LastIndexOf('/');
            if (i >= 0) s = s.Substring(i + 1); // 'twitch.tv/kanal' yapıştırılırsa — If a full twitch.tv URL is pasted
            return s.TrimStart('#').Replace(" ", "");
        }

        static readonly (string komut, byte etki, string ad)[] Secenekler =
        {
            ("!hizli", (byte)(GunKurali.Hizli + 1), "HIZLI ADIMLAR"),
            ("!sessiz", (byte)(GunKurali.Telsiz + 1), "TELSİZ YOK"),
            ("!isaretsiz", (byte)(GunKurali.Isaretsiz + 1), "İŞARET YOK"),
            ("!alkis", Alkis, "ALKIŞ"),
        };

        /// <summary>Bu kural şu an izleyici oyuyla geçerli mi? — Is this rule active by viewer vote?</summary>
        public static bool EtkiVar(GunKurali k)
        {
            var od = OyunDurumu.I;
            if (od == null || !od.IsSpawned || !od.OyunAktif) return false;
            return od.YayinEtki.Value == (byte)(k + 1) && od.NetworkManager.ServerTime.Time < od.YayinBitis.Value;
        }

        static string EtkiAdi(byte e)
        {
            foreach (var s in Secenekler) if (s.etki == e) return s.ad;
            return "";
        }

        // Sohbet bağlantısı (sadece odayı kuran) — Chat connection (host only)
        readonly ConcurrentQueue<(string kisi, string metin)> gelen = new ConcurrentQueue<(string, string)>();
        ClientWebSocket ws;
        CancellationTokenSource iptal;
        string bagliKanal;

        async void Baglan(string kanal)
        {
            Kapat();
            bagliKanal = kanal;
            iptal = new CancellationTokenSource();
            var tok = iptal.Token;
            var w = new ClientWebSocket();
            ws = w;
            try
            {
                await w.ConnectAsync(new Uri("wss://irc-ws.chat.twitch.tv:443"), tok);
                await Gonder(w, "NICK justinfan" + UnityEngine.Random.Range(10000, 99999), tok);
                await Gonder(w, "JOIN #" + kanal, tok);
                Debug.Log("Yayıncı modu: #" + kanal + " sohbeti dinleniyor.");
                var tampon = new byte[8192];
                var kalan = new StringBuilder();
                while (w.State == WebSocketState.Open && !tok.IsCancellationRequested)
                {
                    var r = await w.ReceiveAsync(new ArraySegment<byte>(tampon), tok);
                    if (r.MessageType == WebSocketMessageType.Close) break;
                    kalan.Append(Encoding.UTF8.GetString(tampon, 0, r.Count));
                    string s = kalan.ToString();
                    int son = s.LastIndexOf('\n');
                    if (son < 0) continue;
                    kalan.Clear().Append(s.Substring(son + 1));
                    foreach (var satir in s.Substring(0, son).Split('\n'))
                    {
                        string l = satir.TrimEnd('\r');
                        if (l.StartsWith("PING")) { await Gonder(w, "PONG" + l.Substring(4), tok); continue; }
                        // IRC satırı: :kisi!kisi@kisi.tmi.twitch.tv PRIVMSG #kanal :mesaj — IRC line format
                        int p = l.IndexOf(" PRIVMSG ", StringComparison.Ordinal);
                        if (p < 0 || !l.StartsWith(":")) continue;
                        int ue = l.IndexOf('!');
                        int m = l.IndexOf(" :", p, StringComparison.Ordinal);
                        if (ue < 0 || m < 0) continue;
                        gelen.Enqueue((l.Substring(1, ue - 1), l.Substring(m + 2).Trim().ToLowerInvariant()));
                    }
                }
            }
            catch (Exception e) when (!(e is OperationCanceledException))
            {
                Debug.LogWarning("Yayıncı modu: Twitch sohbetine bağlanılamadı: " + e.Message);
            }
            catch (OperationCanceledException) { }
            if (ws == w) { ws = null; bagliKanal = null; sonDeneme = Time.unscaledTime; }
        }

        static Task Gonder(ClientWebSocket w, string s, CancellationToken tok) =>
            w.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(s + "\r\n")), WebSocketMessageType.Text, true, tok);

        void Kapat()
        {
            try { iptal?.Cancel(); } catch { }
            try { ws?.Abort(); ws?.Dispose(); } catch { }
            ws = null;
            bagliKanal = null;
        }

        void OnDestroy() => Kapat();
        void OnApplicationQuit() => Kapat();

        // Oylama (sunucu) — Voting (server)
        readonly Dictionary<byte, int> oylar = new Dictionary<byte, int>();
        readonly HashSet<string> oyVerenler = new HashSet<string>();
        float pencereBasi = -1f, sonDurum, sonDeneme = -100f;
        double gorulenBitis;

        void Update()
        {
            var od = OyunDurumu.I;
            bool bagli = od != null && od.IsSpawned;
            string kanal = Kanal;
            bool dinle = bagli && od.IsServer && od.OyunAktif && kanal.Length >= 3;

            if (dinle && ws == null && Time.unscaledTime - sonDeneme > 15f) { sonDeneme = Time.unscaledTime; Baglan(kanal); }
            else if (dinle && bagliKanal != null && bagliKanal != kanal) Baglan(kanal);
            else if (!dinle && ws != null) Kapat();

            if (bagli && od.IsServer) Oylama(od, dinle);
            if (bagli) Goster(od);
        }

        void Oylama(OyunDurumu od, bool dinle)
        {
            if (!dinle)
            {
                while (gelen.TryDequeue(out _)) { }
                if (od.YayinDurum.Value.Length > 0) od.YayinDurum.Value = default;
                pencereBasi = -1f;
                return;
            }
            if (pencereBasi < 0f) { pencereBasi = Time.time; oylar.Clear(); oyVerenler.Clear(); }

            while (gelen.TryDequeue(out var m))
            {
                foreach (var s in Secenekler)
                {
                    if (!m.metin.StartsWith(s.komut)) continue;
                    if (oyVerenler.Add(m.kisi)) oylar[s.etki] = (oylar.TryGetValue(s.etki, out int n) ? n : 0) + 1;
                    break;
                }
            }

            float kalan = OyPenceresi - (Time.time - pencereBasi);
            if (kalan <= 0f)
            {
                byte kazanan = 0; int enCok = 0;
                foreach (var kv in oylar) if (kv.Value > enCok) { enCok = kv.Value; kazanan = kv.Key; }
                if (kazanan != 0)
                {
                    od.YayinEtki.Value = kazanan;
                    od.YayinBitis.Value = od.NetworkManager.ServerTime.Time + EtkiSuresi;
                }
                pencereBasi = Time.time;
                oylar.Clear();
                oyVerenler.Clear();
            }

            if (Time.unscaledTime - sonDurum > 0.5f)
            {
                sonDurum = Time.unscaledTime;
                var sb = new StringBuilder("İZLEYİCİ OYU  ");
                foreach (var s in Secenekler) sb.Append($"  {s.komut} {(oylar.TryGetValue(s.etki, out int n) ? n : 0)}");
                sb.Append($"   ·   {Mathf.CeilToInt(Mathf.Max(0f, kalan))} sn");
                string yazi = sb.ToString();
                if (yazi.Length > 100) yazi = yazi.Substring(0, 100);
                od.YayinDurum.Value = new Unity.Collections.FixedString128Bytes(yazi);
            }
        }

        // Ekranda (iki bilgisayar) — On screen (both machines)
        GameObject kok;
        Text oyYazi, etkiYazi;

        public void Kur(Font baslikF, Font metinF)
        {
            kok = new GameObject("Yayin_Canvas");
            kok.transform.SetParent(transform, false);
            var c = kok.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 30;
            var o = kok.AddComponent<CanvasScaler>();
            o.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            o.referenceResolution = new Vector2(1920, 1080);
            o.matchWidthOrHeight = 0.5f;
            var arka = new GameObject("Arka", typeof(RectTransform), typeof(Image));
            arka.transform.SetParent(kok.transform, false);
            arka.GetComponent<Image>().color = new Color32(100, 65, 165, 230);
            var ar = arka.GetComponent<RectTransform>();
            ar.anchorMin = ar.anchorMax = new Vector2(0.5f, 1f);
            ar.pivot = new Vector2(0.5f, 1f);
            ar.anchoredPosition = new Vector2(0f, -122f);
            ar.sizeDelta = new Vector2(820f, 70f);
            oyYazi = Yazi(arka.transform, metinF, 20, Color.white, -18f);
            etkiYazi = Yazi(arka.transform, baslikF, 20, new Color32(255, 213, 74, 255), -48f);
            kok.SetActive(false);
        }

        static Text Yazi(Transform t, Font f, int boyut, Color renk, float y)
        {
            var go = new GameObject("Yazi", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(t, false);
            var x = go.GetComponent<Text>();
            x.font = f; x.fontSize = boyut; x.color = renk; x.alignment = TextAnchor.MiddleCenter; x.raycastTarget = false;
            x.horizontalOverflow = HorizontalWrapMode.Overflow;
            var r = x.rectTransform;
            r.anchorMin = r.anchorMax = new Vector2(0.5f, 1f);
            r.sizeDelta = new Vector2(800f, 28f);
            r.anchoredPosition = new Vector2(0f, y);
            return x;
        }

        void Goster(OyunDurumu od)
        {
            if (kok == null) return;
            string durum = od.YayinDurum.Value.ToString();
            bool goster = od.OyunAktif && !od.AraSahnede && durum.Length > 0;
            if (kok.activeSelf != goster) kok.SetActive(goster);

            if (od.YayinBitis.Value != gorulenBitis)
            {
                gorulenBitis = od.YayinBitis.Value;
                byte e = od.YayinEtki.Value;
                if (od.OyunAktif && Arayuz.I != null)
                {
                    string m = e == Alkis ? "İzleyiciler sizi alkışlıyor!" : $"İzleyiciler seçti: {EtkiAdi(e)} ({EtkiSuresi:0} sn)";
                    Arayuz.I.Bildir(Rol.Kafa, m, Rol.Beden, m);
                    SesYonetici.Cal(e == Alkis ? Ses.BolumBitti : Ses.Ping, 1.2f);
                }
            }
            if (!goster) return;
            oyYazi.text = durum;
            double kalan = od.YayinBitis.Value - od.NetworkManager.ServerTime.Time;
            etkiYazi.text = kalan > 0 && od.YayinEtki.Value != Alkis
                ? $"ŞU AN: {EtkiAdi(od.YayinEtki.Value)}  ·  {Math.Ceiling(kalan)} sn"
                : "Sohbete komut yazın, en çok oy alan 15 saniye oyunu değiştirir";
        }
    }
}
