// ============================================================================
// Kafa Nereye Biz Oraya · AgBaglanti.cs
// Mekanik: İki bilgisayarı bağlar: online 6 haneli kodla (Unity Relay), LAN'da IP ile; ayrıca tek
//          kişilik sunum ve atölye başlatır.
// Neden:   Farklı internetlerden port açmadan, okulda da LAN ile oynanabilsin; tek kişilik sunum
//          hocaya gösterim için.
// ============================================================================

// İki bilgisayarı bağlar: online 6 haneli kodla (Unity Relay), LAN'da IP ile; ayrıca tek kişilik sunum ve atölye başlatır.
// Connects two PCs: online via 6-digit code (Unity Relay) or LAN by IP; also starts single-player presentation and workshop.

using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Lobbies;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace KafaNereye
{
    public class AgBaglanti : MonoBehaviour
    {
        public static AgBaglanti I { get; private set; }

        public string OdaKodu { get; private set; } = "";
        public bool LanModu { get; private set; }
        public bool Mesgul { get; private set; }

        ISession oturum;
        bool kapaniyor;

        void Awake()
        {
            I = this;
            if (GetComponent<LanBulucu>() == null) gameObject.AddComponent<LanBulucu>();
        }

        void Start()
        {
            NetworkManager.Singleton.OnClientDisconnectCallback += BaglantiKoptu;
        }

        void OnDestroy()
        {
            if (NetworkManager.Singleton != null)
                NetworkManager.Singleton.OnClientDisconnectCallback -= BaglantiKoptu;
        }

        UnityTransport Transport => NetworkManager.Singleton.GetComponent<UnityTransport>();

        // Online: servis girişi Arkadaslar'da, hep aynı kimlik (arkadaş listesi kaybolmasın) — Online: sign-in in Arkadaslar, fixed identity keeps friends
        static Task ServisleriHazirla() => Arkadaslar.ServisleriHazirla();

        // Eski üyelikleri temizler: oyun ya da Play modu oturumdan çıkmadan kapanınca oyuncu sunucuda odanın üyesi kalır;
        // sonraki katılma "player is already a member of the session" hatası verir. Kurmadan ve katılmadan önce hepsinden çıkarız.
        // Clears stale memberships: when the game or Play mode closes without leaving, the player stays a member on the server
        // and the next join fails with "player is already a member of the session". We leave them all before creating or joining.
        async Task EskiOturumlariTemizle()
        {
            if (oturum != null)
            {
                try { await oturum.LeaveAsync(); } catch (Exception e) { Debug.LogWarning("Oturumdan çıkılamadı: " + e.Message); }
                oturum = null;
            }
            try
            {
                string ben = AuthenticationService.Instance.PlayerId;
                var odalar = await LobbyService.Instance.GetJoinedLobbiesAsync();
                foreach (var id in odalar)
                {
                    try
                    {
                        var oda = await LobbyService.Instance.GetLobbyAsync(id);
                        if (oda.HostId == ben) await LobbyService.Instance.DeleteLobbyAsync(id);   // Eski odamız: kapat — our old room: close it
                        else await LobbyService.Instance.RemovePlayerAsync(id, ben);              // Başkasının odası: çık — someone else's room: leave
                    }
                    catch (Exception e) { Debug.LogWarning("Eski oda temizlenemedi (" + id + "): " + e.Message); }
                }
            }
            catch (Exception e) { Debug.LogWarning("Eski odalar okunamadı: " + e.Message); }
        }

        public async void OnlineKur()
        {
            if (Mesgul) return;
            Mesgul = true;
            Arayuz.I.Durum("Oda kuruluyor...");
            try
            {
                await ServisleriHazirla();
                await EskiOturumlariTemizle();
                var secenek = new SessionOptions { MaxPlayers = 2, IsPrivate = true }.WithRelayNetwork();
                var host = await MultiplayerService.Instance.CreateSessionAsync(secenek);
                oturum = host;
                OdaKodu = host.Code;
                LanModu = false;
                Arayuz.I.Durum("");
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                Arayuz.I.Hata("Online oda kurulamadı.\nProje Unity Cloud'a bağlı mı? (Edit > Project Settings > Services)\nŞimdilik LAN ile deneyin.");
            }
            Mesgul = false;
        }

        public async void OnlineKatil(string kod)
        {
            if (Mesgul) return;
            kod = (kod ?? "").Trim().ToUpperInvariant();
            if (kod.Length == 0) { Arayuz.I.Hata("Önce oda kodunu yaz."); return; }
            Mesgul = true;
            Arayuz.I.Durum("Odaya bağlanılıyor...");
            try
            {
                await ServisleriHazirla();
                await EskiOturumlariTemizle();
                oturum = await MultiplayerService.Instance.JoinSessionByCodeAsync(kod);
                OdaKodu = kod;
                PlayerPrefs.SetString("kn_sonkod", kod); // Bir dahaki sefere kod hazır gelsin — Prefill the code next time
                LanModu = false;
                Arayuz.I.Durum("");
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                // Yarım kalan katılma üyeliği bırakmasın — don't leave a half-finished join's membership behind
                try { await EskiOturumlariTemizle(); } catch { }
                Arayuz.I.Hata("Odaya girilemedi. Kod doğru mu?\nKendi kurduğun odanın koduna katılamazsın; kodu arkadaşın girmeli.");
            }
            Mesgul = false;
        }

        // LAN (yedek yol) — LAN (fallback)
        public void LanKur()
        {
            Transport.SetConnectionData("127.0.0.1", Ayar.LanPort, "0.0.0.0");
            LanModu = true;
            if (!NetworkManager.Singleton.StartHost())
                Arayuz.I.Hata("LAN odası açılamadı. Port " + Ayar.LanPort + " kullanımda olabilir.");
            else if (LanBulucu.I != null) LanBulucu.I.Yayinla = true;
        }

        public void LanKatil(string ip)
        {
            ip = (ip ?? "").Trim();
            if (ip.Length == 0) ip = "127.0.0.1";
            Transport.SetConnectionData(ip, Ayar.LanPort);
            LanModu = true;
            Arayuz.I.Durum(ip + " adresine bağlanılıyor...");
            if (!NetworkManager.Singleton.StartClient())
                Arayuz.I.Hata("Bağlantı başlatılamadı.");
        }

        /// <summary>Tek bilgisayarda ağa açmadan başlatır; oyuncu iki rolü oynar — Starts offline on one PC; player plays both roles</summary>
        int sunumBolumu;

        bool atolyeSolo;
        string toplulukKod, toplulukAd;

        /// <summary>Menüden topluluk bölümünü tek başına oyna — Play a community level solo from the menu</summary>
        public void ToplulukBaslat(string kod, string ad)
        {
            toplulukKod = kod;
            toplulukAd = ad;
            SunumBaslat(0);
        }

        /// <summary>Menüden atölye: tek kişi iki dünyayı kurar, Tab ile iki karakteri test eder — Solo workshop: build both worlds, Tab to test both</summary>
        public void AtolyeBaslat()
        {
            atolyeSolo = true;
            SunumBaslat(0);
        }

        public void SunumBaslat(int bolum = 0)
        {
            sunumBolumu = bolum;
            if (NetworkManager.Singleton.IsListening) return;
            Transport.SetConnectionData("127.0.0.1", (ushort)(Ayar.LanPort + 1), "127.0.0.1");
            LanModu = true;
            if (!NetworkManager.Singleton.StartHost())
            {
                Arayuz.I.Hata(atolyeSolo ? "Atölye başlatılamadı." : "Sunum modu başlatılamadı.");
                atolyeSolo = false;
                toplulukKod = null;
                return;
            }
            StartCoroutine(SunumuBekle());
        }

        System.Collections.IEnumerator SunumuBekle()
        {
            yield return null; // Menü demosu kendini toparlasın — Let the menu demo clean up first
            float bitis = Time.unscaledTime + 5f;
            while ((OyunDurumu.I == null || !OyunDurumu.I.IsSpawned || GovdeKontrol.I == null || !GovdeKontrol.I.IsSpawned)
                   && Time.unscaledTime < bitis)
                yield return null;
            bool atolye = atolyeSolo;
            atolyeSolo = false;
            string tKod = toplulukKod, tAd = toplulukAd;
            toplulukKod = null;
            if (OyunDurumu.I != null && OyunDurumu.I.IsSpawned)
            {
                if (tKod != null) OyunDurumu.I.ToplulukSoloBaslat(tKod, tAd);
                else if (atolye) OyunDurumu.I.AtolyeSoloBaslat();
                else OyunDurumu.I.SunumBaslat(sunumBolumu);
            }
        }

        public static string YerelIpler()
        {
            try
            {
                var ipler = Dns.GetHostEntry(Dns.GetHostName()).AddressList
                    .Where(a => a.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a))
                    .Select(a => a.ToString());
                string s = string.Join("  /  ", ipler);
                return s.Length > 0 ? s : "127.0.0.1";
            }
            catch { return "127.0.0.1"; }
        }

        // Ayrılma — Leaving
        void BaglantiKoptu(ulong id)
        {
            var nm = NetworkManager.Singleton;
            if (kapaniyor || nm == null) return;
            // İstemci kendi bağlantısını kaybettiyse menüye dön — Client lost its own connection: return to menu
            if (!nm.IsServer && (id == nm.LocalClientId || id == NetworkManager.ServerClientId))
            {
                string neden = string.IsNullOrEmpty(nm.DisconnectReason) ? "Bağlantı koptu." : nm.DisconnectReason;
                Arayuz.SonrakiMesaj = neden;
                Ayril();
            }
        }

        public async void Ayril()
        {
            if (kapaniyor) return;
            kapaniyor = true;
            if (LanBulucu.I != null) LanBulucu.I.Yayinla = false;
            var nm = NetworkManager.Singleton;
            try
            {
                // Online oturumda ağı oturum kapatır; NetworkManager'ı ayrıca kapatma — Session shuts down networking; don't shut NetworkManager too
                if (oturum != null) await oturum.LeaveAsync();
                else if (nm != null && nm.IsListening) nm.Shutdown();
            }
            catch (Exception e) { Debug.LogWarning(e.Message); }
            oturum = null;

            if (!Application.isPlaying) return;
            nm = NetworkManager.Singleton;
            if (nm != null) Destroy(nm.gameObject); // Sahne yeniden yüklenince yenisi gelir — A fresh one comes with the scene reload
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        void OnApplicationQuit()
        {
            kapaniyor = true;
            try { oturum?.LeaveAsync(); } catch { }
        }
    }
}
