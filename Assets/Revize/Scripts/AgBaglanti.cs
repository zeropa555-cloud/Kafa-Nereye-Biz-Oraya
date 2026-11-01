using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace KafaNereye
{
    /// <summary>
    /// İki ayrı bilgisayarı bağlar.
    /// Online: 6 haneli kodla internetten (Unity Relay). LAN: aynı ağda IP ile (yedek yol).
    /// </summary>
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

        // ---------- Online ----------
        // Servis girişi Arkadaslar'da: her bilgisayar hep aynı kimlikle girer (arkadaş listesi kaybolmasın)
        static Task ServisleriHazirla() => Arkadaslar.ServisleriHazirla();

        public async void OnlineKur()
        {
            if (Mesgul) return;
            Mesgul = true;
            Arayuz.I.Durum("Oda kuruluyor...");
            try
            {
                await ServisleriHazirla();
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
                oturum = await MultiplayerService.Instance.JoinSessionByCodeAsync(kod);
                OdaKodu = kod;
                PlayerPrefs.SetString("kn_sonkod", kod); // bir dahaki sefere kod hazır gelsin
                LanModu = false;
                Arayuz.I.Durum("");
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                Arayuz.I.Hata("Odaya girilemedi. Kod doğru mu?");
            }
            Mesgul = false;
        }

        // ---------- LAN ----------
        public void LanKur()
        {
            Transport.SetConnectionData("127.0.0.1", Ayar.LanPort, "0.0.0.0");
            LanModu = true;
            if (!NetworkManager.Singleton.StartHost())
                Arayuz.I.Hata("LAN odası açılamadı. Port " + Ayar.LanPort + " kullanımda olabilir.");
            else if (LanBulucu.I != null) LanBulucu.I.Yayinla = true; // ağdaki arkadaşın odayı listede görsün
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

        // ---------- Sunum (tek kişi) ----------
        /// <summary>Tek bilgisayarda, ağa açmadan oyunu başlatır; oyuncu iki rolü birden oynar.</summary>
        int sunumBolumu;

        public void SunumBaslat(int bolum = 0)
        {
            sunumBolumu = bolum;
            if (NetworkManager.Singleton.IsListening) return;
            Transport.SetConnectionData("127.0.0.1", (ushort)(Ayar.LanPort + 1), "127.0.0.1");
            LanModu = true;
            if (!NetworkManager.Singleton.StartHost())
            {
                Arayuz.I.Hata("Sunum modu başlatılamadı.");
                return;
            }
            StartCoroutine(SunumuBekle());
        }

        System.Collections.IEnumerator SunumuBekle()
        {
            yield return null; // menü demosu kendini toparlasın
            float bitis = Time.unscaledTime + 5f;
            while ((OyunDurumu.I == null || !OyunDurumu.I.IsSpawned || GovdeKontrol.I == null || !GovdeKontrol.I.IsSpawned)
                   && Time.unscaledTime < bitis)
                yield return null;
            if (OyunDurumu.I != null && OyunDurumu.I.IsSpawned) OyunDurumu.I.SunumBaslat(sunumBolumu);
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

        // ---------- Ayrılma ----------
        void BaglantiKoptu(ulong id)
        {
            var nm = NetworkManager.Singleton;
            if (kapaniyor || nm == null) return;
            // İstemci kendi bağlantısını kaybettiyse (host kapandı / bağlanamadı) menüye dön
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
                // Online oturumda ağı oturum kapatır; NetworkManager'ı ayrıca kapatma
                if (oturum != null) await oturum.LeaveAsync();
                else if (nm != null && nm.IsListening) nm.Shutdown();
            }
            catch (Exception e) { Debug.LogWarning(e.Message); }
            oturum = null;

            if (!Application.isPlaying) return; // Play modundan çıkıldıysa sahne yükleme
            nm = NetworkManager.Singleton;
            if (nm != null) Destroy(nm.gameObject); // sahne yeniden yüklenince yenisi gelir
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        void OnApplicationQuit()
        {
            kapaniyor = true;
            try { oturum?.LeaveAsync(); } catch { }
        }
    }
}
