// ============================================================================
// Kafa Nereye Biz Oraya · LanBulucu.cs
// Mekanik: Aynı ağdaki (okul, ev) odaları otomatik bulur; IP yazmaya gerek kalmaz.
// Neden:   Okulda IP yazmadan hızlıca bağlanmak için.
// ============================================================================

// Aynı ağdaki (okul, ev) odaları otomatik bulur; IP yazmaya gerek kalmaz.
// Finds rooms on the same local network (school, home) automatically, so no IP typing is needed.

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UnityEngine;

namespace KafaNereye
{
    public class LanBulucu : MonoBehaviour
    {
        public const int Port = 47777;
        const string Imza = "KNBO1";

        public struct Oda { public string Ip, Isim; public float Zaman; }

        public static LanBulucu I { get; private set; }
        /// <summary>LAN sayfası açıkken true: ağı dinler — True while the LAN page is open: listens to the network</summary>
        public bool Dinle;
        /// <summary>LAN odası kurulunca true: ağa yayın yapar — True when hosting a LAN room: broadcasts</summary>
        public bool Yayinla;

        UdpClient dinleyici, yayinci;
        readonly ConcurrentDictionary<string, Oda> bulunan = new ConcurrentDictionary<string, Oda>();
        float sonYayin, sonDeneme = -10f;
        volatile float simdi;

        void Awake() { I = this; }

        void Update()
        {
            simdi = Time.unscaledTime;

            // Yayın (oda kuran): oda dolu değilken saniyede bir — Broadcast (host): once per second while the room isn't full
            var nm = Unity.Netcode.NetworkManager.Singleton;
            bool yayinda = Yayinla && nm != null && nm.IsServer && nm.ConnectedClientsIds.Count < 2;
            if (yayinda && Time.unscaledTime - sonYayin > 1f)
            {
                sonYayin = Time.unscaledTime;
                try
                {
                    if (yayinci == null) yayinci = new UdpClient { EnableBroadcast = true };
                    byte[] veri = Encoding.UTF8.GetBytes($"{Imza}|{Environment.MachineName}|{Ayar.LanPort}");
                    yayinci.Send(veri, veri.Length, new IPEndPoint(IPAddress.Broadcast, Port));
                }
                catch (Exception e) { Debug.LogWarning("LAN yayını yapılamadı: " + e.Message); }
            }

            // Dinleme (katılan) — Listening (joiner)
            if (Dinle && dinleyici == null && Time.unscaledTime - sonDeneme > 3f) { sonDeneme = Time.unscaledTime; DinlemeyiBaslat(); }
            if (!Dinle && dinleyici != null) DinlemeyiDurdur();

            foreach (var k in bulunan)
                if (Time.unscaledTime - k.Value.Zaman > 3.5f) bulunan.TryRemove(k.Key, out _);
        }

        /// <summary>Şu an ağda görünen odalar — Rooms currently visible on the network</summary>
        public List<Oda> Odalar()
        {
            var l = new List<Oda>(bulunan.Values);
            l.Sort((a, b) => string.CompareOrdinal(a.Isim, b.Isim));
            return l;
        }

        void DinlemeyiBaslat()
        {
            try
            {
                dinleyici = new UdpClient();
                dinleyici.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                dinleyici.Client.Bind(new IPEndPoint(IPAddress.Any, Port));
                dinleyici.BeginReceive(Geldi, dinleyici);
            }
            catch (Exception e)
            {
                Debug.LogWarning("LAN dinlenemedi: " + e.Message);
                try { dinleyici?.Close(); } catch { }
                dinleyici = null; // 3 sn sonra yeniden denenir — Retried after 3 s
            }
        }

        void Geldi(IAsyncResult r)
        {
            var u = (UdpClient)r.AsyncState;
            try
            {
                IPEndPoint kaynak = new IPEndPoint(IPAddress.Any, 0);
                byte[] veri = u.EndReceive(r, ref kaynak);
                string[] p = Encoding.UTF8.GetString(veri).Split('|');
                if (p.Length >= 2 && p[0] == Imza)
                {
                    string ip = kaynak.Address.ToString();
                    bulunan[ip] = new Oda { Ip = ip, Isim = p[1], Zaman = simdi };
                }
                u.BeginReceive(Geldi, u);
            }
            catch (ObjectDisposedException) { }
            catch (Exception) { try { u.BeginReceive(Geldi, u); } catch { } }
        }

        void DinlemeyiDurdur()
        {
            try { dinleyici?.Close(); } catch { }
            dinleyici = null;
            bulunan.Clear();
        }

        void OnDestroy()
        {
            DinlemeyiDurdur();
            try { yayinci?.Close(); } catch { }
        }
    }
}
