using System.Collections;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace KafaNereye
{
    /// <summary>
    /// Lobi koltukları, hazır durumu, bölüm akışı, rol değişimi ve ping'ler.
    /// Sahnedeki "Sistem" objesinde durur. Bütün kararları sunucu (host) verir.
    /// </summary>
    public class OyunDurumu : NetworkBehaviour
    {
        public static OyunDurumu I { get; private set; }
        public const ulong Bos = ulong.MaxValue;

        public readonly NetworkVariable<ulong> KafaId = new NetworkVariable<ulong>(Bos);
        public readonly NetworkVariable<ulong> BedenId = new NetworkVariable<ulong>(Bos);
        public readonly NetworkVariable<bool> KafaHazir = new NetworkVariable<bool>(false);
        public readonly NetworkVariable<bool> BedenHazir = new NetworkVariable<bool>(false);
        public readonly NetworkVariable<byte> FazAg = new NetworkVariable<byte>((byte)Asama.Lobi);
        public Asama Faz { get => (Asama)FazAg.Value; private set => FazAg.Value = (byte)value; }
        public readonly NetworkVariable<int> BolumNo = new NetworkVariable<int>(0);
        public readonly NetworkVariable<double> BolumBaslangic = new NetworkVariable<double>(0);
        public readonly NetworkVariable<int> Dusme = new NetworkVariable<int>(0);
        public readonly NetworkVariable<int> KafaPing = new NetworkVariable<int>(0);
        public readonly NetworkVariable<int> BedenPing = new NetworkVariable<int>(0);
        /// <summary>Sunum modu: tek bilgisayarda tek kişi iki rolü birden oynar.</summary>
        public readonly NetworkVariable<bool> SunumModu = new NetworkVariable<bool>(false);
        /// <summary>Oyuncuların karakter görünümleri (odayı kuran / katılan). -1: henüz bildirilmedi.</summary>
        /// <summary>Bitiş sahnesi: toplam yıldız (sonu belirler) ve başlama zamanı (iki ekranda aynı anda oynasın).</summary>
        public readonly NetworkVariable<int> BitisYildiz = new NetworkVariable<int>(0);
        public readonly NetworkVariable<double> BitisBaslangic = new NetworkVariable<double>(0);
        readonly int[] yildizlar = new int[32];

        public readonly NetworkVariable<int> HostGorunum = new NetworkVariable<int>(-1);
        public readonly NetworkVariable<int> MisafirGorunum = new NetworkVariable<int>(-1);

        /// <summary>Bu odanın sesli sohbet kanalı (odayı kuran rastgele üretir, ikisi de buna girer).</summary>
        public readonly NetworkVariable<FixedString64Bytes> SesKanali = new NetworkVariable<FixedString64Bytes>();
        /// <summary>Oyunun başlayacağı bölüm (lobide odayı kuran seçer).</summary>
        public readonly NetworkVariable<int> SeciliBolum = new NetworkVariable<int>(0);

        void Awake() { I = this; }

        public override void OnNetworkSpawn()
        {
            I = this;
            if (IsServer)
            {
                NetworkManager.OnClientDisconnectCallback += OyuncuAyrildi;
                SesKanali.Value = "knbo" + System.Guid.NewGuid().ToString("N").Substring(0, 20);
            }
        }

        public override void OnNetworkDespawn()
        {
            if (NetworkManager != null)
                NetworkManager.OnClientDisconnectCallback -= OyuncuAyrildi;
        }

        // ---------- Sorgular ----------
        public Rol RolOf(ulong id)
        {
            if (id == Bos) return Rol.Yok;
            if (KafaId.Value == id) return Rol.Kafa;
            if (BedenId.Value == id) return Rol.Beden;
            return Rol.Yok;
        }

        public Rol YerelRol => IsSpawned ? RolOf(NetworkManager.LocalClientId) : Rol.Yok;

        /// <summary>Bu oyuncu bu rolü oynuyor mu? (Sunum modunda tek oyuncu iki rolü de oynar.)</summary>
        public bool RolunVar(ulong id, Rol r) =>
            id != Bos && (r == Rol.Kafa ? KafaId.Value == id : r == Rol.Beden && BedenId.Value == id);

        public bool YerelOynar(Rol r) => IsSpawned && RolunVar(NetworkManager.LocalClientId, r);

        /// <summary>Sunucu: tek kişilik sunum oyununu başlatır (iki koltuğa da host oturur).</summary>
        public void SunumBaslat(int bolum = 0)
        {
            if (!IsServer) return;
            SeciliBolum.Value = Mathf.Clamp(bolum, 0, Bolum.Sayi - 1);
            ulong id = NetworkManager.LocalClientId;
            KafaId.Value = id;
            BedenId.Value = id;
            KafaHazir.Value = true;
            BedenHazir.Value = true;
            SunumModu.Value = true;
            OyunuBaslat();
        }
        public bool OyunAktif => IsSpawned && Faz == Asama.Oyun;

        public float GecenSure =>
            IsSpawned ? Mathf.Max(0f, (float)(NetworkManager.ServerTime.Time - BolumBaslangic.Value)) : 0f;

        /// <summary>Bölümün başındaki ara sahne oynuyor mu? (Bu sürede karakterler kıpırdamaz, süre işlemez.)</summary>
        public bool AraSahnede => IsSpawned && Faz == Asama.Oyun && NetworkManager.ServerTime.Time < BolumBaslangic.Value;

        /// <summary>Ara sahne bitimine kalan süre (sn).</summary>
        public float AraSahneKalan => IsSpawned ? Mathf.Max(0f, (float)(BolumBaslangic.Value - NetworkManager.ServerTime.Time)) : 0f;

        /// <summary>Herhangi bir oyuncu ara sahneyi geçerse ikisi için de biter.</summary>
        [Rpc(SendTo.Server)]
        public void AraSahneyiGecRpc()
        {
            if (AraSahnede) BolumBaslangic.Value = NetworkManager.ServerTime.Time;
        }

        /// <summary>Duraklatma menüsünden: bu bölümü baştan al (ara sahne tekrar oynamaz).</summary>
        [Rpc(SendTo.Server)]
        public void BolumuYenidenBaslatRpc(RpcParams p = default)
        {
            if (Faz != Asama.Oyun || RolOf(p.Receive.SenderClientId) == Rol.Yok) return;
            BolumuKur(BolumNo.Value);
            BolumBaslangic.Value = NetworkManager.ServerTime.Time;
            BastanAlindiRpc();
        }

        [Rpc(SendTo.ClientsAndHost)]
        void BastanAlindiRpc()
        {
            if (Arayuz.I != null) Arayuz.I.Bildir(Rol.Kafa, "Bölüm baştan başladı.", Rol.Beden, "Bölüm baştan başladı.");
        }

        // ---------- Görünüm ----------
        [Rpc(SendTo.Server)]
        public void GorunumBildirRpc(int kod, RpcParams p = default)
        {
            if (p.Receive.SenderClientId == NetworkManager.ServerClientId) HostGorunum.Value = kod;
            else MisafirGorunum.Value = kod;
        }

        /// <summary>O rolü oynayan oyuncunun görünümü (sunum modunda tek oyuncu ikisini de oynar).</summary>
        public int RolGorunumu(Rol r)
        {
            if (SunumModu.Value) return HostGorunum.Value;
            ulong id = r == Rol.Kafa ? KafaId.Value : BedenId.Value;
            if (id == Bos) return 0;
            return id == NetworkManager.ServerClientId ? HostGorunum.Value : MisafirGorunum.Value;
        }

        // ---------- Hızlı mesaj (1-4) ----------
        float sonHizliMesaj;

        [Rpc(SendTo.Server)]
        public void HizliMesajRpc(byte no, RpcParams p = default)
        {
            if (Faz != Asama.Oyun || no >= Ayar.HizliMesajlar.Length) return;
            Rol r = RolOf(p.Receive.SenderClientId);
            if (r == Rol.Yok) return;
            if (SunumModu.Value) r = (Rol)Mathf.Clamp((int)YerelGirdi.AktifRol, 0, 2);
            if (Time.time - sonHizliMesaj < 0.4f) return;
            sonHizliMesaj = Time.time;
            HizliMesajGosterRpc(no, (byte)r);
        }

        [Rpc(SendTo.ClientsAndHost)]
        void HizliMesajGosterRpc(byte no, byte rol)
        {
            if (Arayuz.I != null) Arayuz.I.HizliMesajGoster((Rol)rol, no);
        }

        // ---------- Lobi ----------
        [Rpc(SendTo.Server)]
        public void KoltukSecRpc(byte rolB, RpcParams p = default)
        {
            Rol rol = (Rol)rolB;
            if (Faz != Asama.Lobi || rol == Rol.Yok) return;
            ulong id = p.Receive.SenderClientId;

            var hedef = rol == Rol.Kafa ? KafaId : BedenId;
            var diger = rol == Rol.Kafa ? BedenId : KafaId;
            if (hedef.Value != Bos && hedef.Value != id) return; // koltuk dolu

            if (diger.Value == id)
            {
                diger.Value = Bos;
                (rol == Rol.Kafa ? BedenHazir : KafaHazir).Value = false;
            }
            hedef.Value = id;
            (rol == Rol.Kafa ? KafaHazir : BedenHazir).Value = false;
        }

        [Rpc(SendTo.Server)]
        public void HazirRpc(RpcParams p = default)
        {
            if (Faz != Asama.Lobi) return;
            Rol r = RolOf(p.Receive.SenderClientId);
            if (r == Rol.Kafa) KafaHazir.Value = !KafaHazir.Value;
            else if (r == Rol.Beden) BedenHazir.Value = !BedenHazir.Value;

            if (KafaId.Value != Bos && BedenId.Value != Bos && KafaHazir.Value && BedenHazir.Value)
                OyunuBaslat();
        }

        [Rpc(SendTo.Server)]
        public void LobiyeDonRpc()
        {
            if (SunumModu.Value)
            {
                // Sunumda lobi yok: baştan başlat
                StopAllCoroutines();
                OyunuBaslat();
                return;
            }
            Faz = Asama.Lobi;
            KafaHazir.Value = false;
            BedenHazir.Value = false;
            GovdeKontrol.I.Durdur();
        }

        void OyuncuAyrildi(ulong id)
        {
            if (!IsServer) return;
            if (KafaId.Value == id) KafaId.Value = Bos;
            if (BedenId.Value == id) BedenId.Value = Bos;
            if (Faz != Asama.Lobi)
            {
                StopAllCoroutines();
                LobiyeDonRpc();
            }
        }

        // ---------- Bölüm akışı (sunucu) ----------
        /// <summary>Lobide başlangıç bölümünü seç (sadece odayı kuran; açtığı bölümlere kadar).</summary>
        [Rpc(SendTo.Server)]
        public void BolumSecRpc(int no, RpcParams p = default)
        {
            if (Faz != Asama.Lobi || p.Receive.SenderClientId != NetworkManager.LocalClientId) return;
            int ust = Mathf.Min(Ayarlar.AcikBolum, Bolum.Sayi - 1);
            SeciliBolum.Value = Mathf.Clamp(no, 0, ust);
        }

        void OyunuBaslat()
        {
            for (int i = 0; i < yildizlar.Length; i++) yildizlar[i] = -1; // bu oyunda oynanmadı
            BitisBaslangic.Value = 0;
            BolumuKur(Mathf.Clamp(SeciliBolum.Value, 0, Bolum.Sayi - 1));
            Faz = Asama.Oyun;
        }

        void BolumuKur(int no)
        {
            BolumNo.Value = no;
            Dusme.Value = 0;
            KafaPing.Value = 0;
            BedenPing.Value = 0;
            Bolum b = Bolum.Get(no);
            b.SunucuSifirla();
            GovdeKontrol.I.BolumeYerlestir(b);
            // Süre, bölüm başındaki ara sahne bitince başlar
            BolumBaslangic.Value = NetworkManager.ServerTime.Time + Ayar.AraSahneSuresi;
        }

        public void BolumBitti()
        {
            if (!IsServer || Faz != Asama.Oyun) return;
            Faz = Asama.BolumSonu;
            GovdeKontrol.I.Durdur();
            bool son = BolumNo.Value >= Bolum.Sayi - 1;
            if (BolumNo.Value < yildizlar.Length) yildizlar[BolumNo.Value] = Ayar.Yildiz(BolumNo.Value, GecenSure, Dusme.Value);
            BolumSonuRpc(BolumNo.Value, GecenSure, Dusme.Value, KafaPing.Value, BedenPing.Value, son);
            StartCoroutine(SonrakiBolum(son));
        }

        IEnumerator SonrakiBolum(bool son)
        {
            yield return new WaitForSeconds(Ayar.BolumSonuBekleme);
            if (son)
            {
                // Sonu belirleyen toplam: bu oyunda oynanan bölümlerin yıldızı, oynanmayanlar için odayı kuranın en iyisi
                int toplam = 0;
                for (int i = 0; i < Bolum.Sayi && i < yildizlar.Length; i++)
                    toplam += yildizlar[i] >= 0 ? yildizlar[i] : Ayarlar.EnIyiYildiz(i);
                BitisYildiz.Value = toplam;
                BitisBaslangic.Value = NetworkManager.ServerTime.Time;
                Faz = Asama.OyunSonu;
                yield break;
            }
            // Roller yer değiştirir
            ulong k = KafaId.Value;
            KafaId.Value = BedenId.Value;
            BedenId.Value = k;

            BolumuKur(BolumNo.Value + 1);
            Faz = Asama.Oyun;
        }

        public void Dustu()
        {
            if (!IsServer) return;
            Dusme.Value++;
            SesYonetici.Herkese(Ses.Dustu);
        }

        [Rpc(SendTo.ClientsAndHost)]
        void BolumSonuRpc(int no, float sure, int dusme, int kafaPing, int bedenPing, bool son)
        {
            if (Arayuz.I != null) Arayuz.I.BolumSonuGoster(no, sure, dusme, kafaPing, bedenPing, son);
        }

        // ---------- Ses ----------
        [Rpc(SendTo.ClientsAndHost)]
        public void SesRpc(byte ses)
        {
            SesYonetici.Cal((Ses)ses);
        }

        // ---------- Ping ----------
        [Rpc(SendTo.Server)]
        public void PingRpc(Vector3 konum, byte rolB, RpcParams p = default)
        {
            if (Faz != Asama.Oyun) return;
            Rol r = (Rol)rolB;
            if (!RolunVar(p.Receive.SenderClientId, r)) return;
            if (r == Rol.Kafa) KafaPing.Value++; else BedenPing.Value++;
            PingGosterRpc(konum, (byte)r);
        }

        [Rpc(SendTo.ClientsAndHost)]
        void PingGosterRpc(Vector3 konum, byte rol)
        {
            PingIsareti.Olustur(konum, (Rol)rol);
        }
    }
}
