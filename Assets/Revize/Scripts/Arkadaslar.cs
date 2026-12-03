// ============================================================================
// Kafa Nereye Biz Oraya · Arkadaslar.cs
// Mekanik: Unity Friends ile arkadaş ekleme, istekler, çevrimiçi durumu, odaya davet ve tek tıkla
//          katılmayı yönetir.
// Neden:   Arkadaşlarla kod paylaşmadan aynı odaya girmek için.
// ============================================================================

// Unity Friends ile arkadaş ekleme, istekler, çevrimiçi durumu, odaya davet ve tek tıkla katılmayı yönetir.
// Handles friends via Unity Friends: adding, requests, online status, room invites and one-click join.

using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Friends;
using Unity.Services.Friends.Models;
using Unity.Services.Friends.Notifications;
using UnityEngine;
using UnityEngine.Scripting;

namespace KafaNereye
{
    /// <summary>Sahne yeniden yüklense de (odadan ayrılınca) yaşamaya devam eder — Survives scene reloads (after leaving a room)</summary>
    public class Arkadaslar : MonoBehaviour
    {
        public static Arkadaslar I { get; private set; }

        /// <summary>Servis açık ve listeler kullanılabilir — Service is up and lists are usable</summary>
        public bool Hazir { get; private set; }
        public string DurumYazisi { get; private set; } = "";
        public int Surum { get; private set; }

        /// <summary>Gelen davet (arayüz gösterir, sonra Temizle çağırır) — Incoming invite (UI shows it, then calls Temizle)</summary>
        public string DavetEden { get; private set; }
        public string DavetKodu { get; private set; }

        public struct Kisi
        {
            public string Id, Ad, OdaKodu;
            public bool Cevrimici, Istek; // Istek: bize gelen arkadaşlık isteği — Istek: incoming friend request
        }

        [Preserve, DataContract]
        public class Aktivite
        {
            [Preserve, DataMember(Name = "oda", IsRequired = false, EmitDefaultValue = true)] public string Oda;
        }

        [Preserve, DataContract]
        public class Davet
        {
            [Preserve, DataMember(Name = "kod", IsRequired = false, EmitDefaultValue = true)] public string Kod;
            [Preserve, DataMember(Name = "ad", IsRequired = false, EmitDefaultValue = true)] public string Ad;
        }

        // Kalıcı kimlik: her PC hep aynı anonim hesap; ikinci kopya ikinci profili alır — Persistent identity per PC; a 2nd copy takes a 2nd profile
        static Mutex profilKilidi;
        static string profil;
        static Task hazirlik;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void StatikSifirla() { I = null; hazirlik = null; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Olustur()
        {
            if (I != null) return;
            var go = new GameObject("Arkadaslar");
            DontDestroyOnLoad(go);
            go.AddComponent<Arkadaslar>();
        }

        static string ProfilSec()
        {
            if (profil != null) return profil;
            for (int i = 0; i < 4; i++)
            {
                Mutex m = null;
                try
                {
                    m = new Mutex(false, "KafaNereyeBizOraya_Profil_" + i);
                    bool aldim;
                    try { aldim = m.WaitOne(0); }
                    catch (AbandonedMutexException) { aldim = true; } // Önceki kopya çöktüyse profil boşta — Profile is free if the previous copy crashed
                    if (aldim)
                    {
                        profilKilidi = m;
                        profil = "oyuncu" + i;
                        return profil;
                    }
                    m.Dispose();
                }
                catch (Exception) { m?.Dispose(); }
            }
            profil = "oyuncu" + UnityEngine.Random.Range(10, 1_000_000);
            return profil;
        }

        /// <summary>Unity servislerini başlatır ve giriş yapar (online oda da kullanır) — Initializes Unity services and signs in (used by online rooms too)</summary>
        public static Task ServisleriHazirla()
        {
            if (hazirlik == null || hazirlik.IsFaulted || hazirlik.IsCanceled) hazirlik = Hazirla();
            return hazirlik;
        }

        static async Task Hazirla()
        {
            if (UnityServices.State != ServicesInitializationState.Initialized)
            {
                var secenek = new InitializationOptions();
                secenek.SetProfile(ProfilSec());
                await UnityServices.InitializeAsync(secenek);
            }
            if (!AuthenticationService.Instance.IsSignedIn)
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }

        void Awake()
        {
            if (I != null && I != this) { Destroy(gameObject); return; }
            I = this;
        }

        async void Start()
        {
            // Açılış videosu ağı yormasın; birkaç sn sonra arka planda bağlan — Delay so the intro video isn't disturbed
            await Task.Delay(3000);
            if (this == null) return;
            await Baglan();
        }

        /// <summary>Servise bağlanır (açılışta otomatik; olmazsa arayüzden tekrar) — Connects to the service (auto at start, retry from UI)</summary>
        public async Task Baglan()
        {
            if (Hazir || baglaniyor) return;
            baglaniyor = true;
            DurumYazisi = "Bağlanılıyor...";
            Degisti();
            try
            {
                await ServisleriHazirla();
                await FriendsService.Instance.InitializeAsync();
                if (!abone)
                {
                    abone = true;
                    var fs = FriendsService.Instance;
                    fs.RelationshipAdded += _ => Degisti();
                    fs.RelationshipDeleted += _ => Degisti();
                    fs.PresenceUpdated += _ => Degisti();
                    fs.MessageReceived += MesajGeldi;
                }
                if (string.IsNullOrEmpty(AuthenticationService.Instance.PlayerName))
                    await AuthenticationService.Instance.GetPlayerNameAsync();
                Hazir = true;
                DurumYazisi = "";
                await DurumuGonder(true);
            }
            catch (Exception e)
            {
                Debug.LogWarning("Arkadaş sistemi açılamadı: " + e.Message);
                DurumYazisi = "Bağlanılamadı. İnternet ve Unity Cloud ayarını kontrol et.";
            }
            baglaniyor = false;
            Degisti();
        }
        bool baglaniyor, abone;

        void Degisti() => Surum++;

        /// <summary>Tam ad, ör. "Keos#1234" (arkadaşın bu adla ekler) — Full name, e.g. "Keos#1234" (friends add you by it)</summary>
        public string Adim => Hazir ? AuthenticationService.Instance.PlayerName ?? "" : "";

        public async void AdDegistir(string ad)
        {
            if (!Hazir) return;
            ad = Temizle(ad);
            if (ad.Length < 3) { Bildir("Ad en az 3 harf olmalı."); return; }
            try
            {
                await AuthenticationService.Instance.UpdatePlayerNameAsync(ad);
                Bildir("Adın: " + Adim);
            }
            catch (Exception e)
            {
                Debug.LogWarning(e.Message);
                Bildir("Ad değiştirilemedi. Başka bir ad dene.");
            }
            Degisti();
        }

        static string Temizle(string ad)
        {
            ad = (ad ?? "").Trim().Replace(' ', '_');
            int diyez = ad.IndexOf('#');
            if (diyez >= 0) ad = ad.Substring(0, diyez);
            return ad.Length > 20 ? ad.Substring(0, 20) : ad;
        }

        public async void Ekle(string tamAd)
        {
            if (!Hazir) return;
            tamAd = (tamAd ?? "").Trim();
            if (!tamAd.Contains("#")) { Bildir("Adı numarasıyla yaz: Ad#1234"); return; }
            if (tamAd == Adim) { Bildir("Kendini ekleyemezsin."); return; }
            try
            {
                await FriendsService.Instance.AddFriendByNameAsync(tamAd);
                Bildir("İstek gönderildi: " + tamAd);
            }
            catch (Exception e)
            {
                Debug.LogWarning(e.Message);
                Bildir("Bu adla oyuncu bulunamadı.");
            }
            Degisti();
        }

        public async void Kabul(string id)
        {
            try { await FriendsService.Instance.AddFriendAsync(id); }
            catch (Exception e) { Debug.LogWarning(e.Message); Bildir("İstek kabul edilemedi."); }
            Degisti();
        }

        public async void Reddet(string id)
        {
            try { await FriendsService.Instance.DeleteIncomingFriendRequestAsync(id); }
            catch (Exception e) { Debug.LogWarning(e.Message); }
            Degisti();
        }

        public async void Sil(string id)
        {
            try { await FriendsService.Instance.DeleteFriendAsync(id); }
            catch (Exception e) { Debug.LogWarning(e.Message); }
            Degisti();
        }

        /// <summary>Kurduğun online odanın kodunu arkadaşına gönderir — Sends your online room code to a friend</summary>
        public async void DavetEt(string id)
        {
            var ag = AgBaglanti.I;
            if (!Hazir || ag == null || ag.LanModu || string.IsNullOrEmpty(ag.OdaKodu))
            {
                Bildir("Önce online oda kur.");
                return;
            }
            try
            {
                await FriendsService.Instance.MessageAsync(id, new Davet { Kod = ag.OdaKodu, Ad = Adim });
                Bildir("Davet gönderildi.");
            }
            catch (Exception e)
            {
                Debug.LogWarning(e.Message);
                Bildir("Davet gönderilemedi.");
            }
        }

        void MesajGeldi(IMessageReceivedEvent e)
        {
            Davet d;
            try { d = e.GetAs<Davet>(); } catch { return; }
            if (d == null || string.IsNullOrEmpty(d.Kod)) return;
            DavetEden = KisaAd(string.IsNullOrEmpty(d.Ad) ? "Bir arkadaşın" : d.Ad);
            DavetKodu = d.Kod;
            SesYonetici.Cal(Ses.Tik);
            Degisti();
        }

        public void DaveteTemizle() { DavetEden = null; DavetKodu = null; Degisti(); }

        /// <summary>"Keos#1234" → "Keos"</summary>
        public static string KisaAd(string ad)
        {
            if (string.IsNullOrEmpty(ad)) return "?";
            int i = ad.IndexOf('#');
            return i > 0 ? ad.Substring(0, i) : ad;
        }

        /// <summary>Önce istekler, sonra çevrimiçi, sonra diğerleri — Requests first, then online, then the rest</summary>
        public List<Kisi> Liste()
        {
            var l = new List<Kisi>();
            if (!Hazir) return l;
            try
            {
                foreach (var r in FriendsService.Instance.IncomingFriendRequests)
                    l.Add(new Kisi { Id = r.Member.Id, Ad = r.Member.Profile?.Name ?? "Biri", Istek = true });
                var arkadas = new List<Kisi>();
                foreach (var r in FriendsService.Instance.Friends)
                {
                    var p = r.Member.Presence;
                    bool acik = p != null && (p.Availability == Availability.Online || p.Availability == Availability.Busy || p.Availability == Availability.Away);
                    string kod = null;
                    if (acik)
                    {
                        try { kod = p.GetActivity<Aktivite>()?.Oda; } catch { }
                    }
                    arkadas.Add(new Kisi { Id = r.Member.Id, Ad = r.Member.Profile?.Name ?? "Arkadaş", Cevrimici = acik, OdaKodu = kod });
                }
                arkadas.Sort((a, b) => a.Cevrimici != b.Cevrimici ? (a.Cevrimici ? -1 : 1) : string.CompareOrdinal(a.Ad, b.Ad));
                l.AddRange(arkadas);
            }
            catch (Exception e) { Debug.LogWarning(e.Message); }
            return l;
        }

        // Çevrimiçi durumu: odan açık ve boşsa arkadaşlar "KATIL" görür — Presence: friends see JOIN if your room is open and empty
        string gonderilenOda = "?";
        float sonKontrol;

        void Update()
        {
            if (!Hazir || Time.unscaledTime - sonKontrol < 2f) return;
            sonKontrol = Time.unscaledTime;
            _ = DurumuGonder(false);
        }

        async Task DurumuGonder(bool zorla)
        {
            string oda = AcikOdam();
            if (!zorla && oda == gonderilenOda) return;
            gonderilenOda = oda;
            try { await FriendsService.Instance.SetPresenceAsync(Availability.Online, new Aktivite { Oda = oda }); }
            catch (Exception e) { Debug.LogWarning(e.Message); gonderilenOda = "?"; }
        }

        static string AcikOdam()
        {
            var ag = AgBaglanti.I;
            var nm = Unity.Netcode.NetworkManager.Singleton;
            if (ag == null || ag.LanModu || string.IsNullOrEmpty(ag.OdaKodu) || nm == null || !nm.IsServer) return "";
            if (nm.ConnectedClientsIds.Count >= 2) return "";
            return ag.OdaKodu;
        }

        void Bildir(string s)
        {
            DurumYazisi = s;
            Degisti();
        }

        void OnApplicationQuit()
        {
            if (!Hazir) return;
            try { _ = FriendsService.Instance.SetPresenceAvailabilityAsync(Availability.Offline); } catch { }
        }
    }
}
