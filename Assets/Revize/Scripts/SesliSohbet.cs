using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Services.Vivox;
using UnityEngine;
using UnityEngine.InputSystem;

namespace KafaNereye
{
    /// <summary>
    /// Sesli sohbet (Unity Vivox). Odaya girince iki oyuncu otomatik aynı ses kanalına bağlanır,
    /// odadan çıkınca ayrılır. Mikrofon: hep açık ya da bas-konuş (V). T: mikrofonu kapat/aç.
    /// Sunum modunda (tek kişi) kapalıdır. İnternet gerekir (LAN'da da internet varsa çalışır).
    /// </summary>
    public class SesliSohbet : MonoBehaviour
    {
        public static SesliSohbet I { get; private set; }

        public enum Hal { Kapali, Baglaniyor, Bagli, Hata }
        public Hal Durum { get; private set; } = Hal.Kapali;
        public bool OrtakKonusuyor { get; private set; }
        public bool BenKonusuyor { get; private set; }
        public bool OrtakVar { get; private set; }
        public bool MikrofonAcik { get; private set; } = true;

        static bool vivoxHazir; // InitializeAsync bir kez çağrılır (ikincisi hata verir)
        bool girisYapildi, islemde;
        string kanal; // şu an içinde olduğumuz kanal
        readonly List<VivoxParticipant> katilimcilar = new List<VivoxParticipant>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void StatikSifirla() { I = null; vivoxHazir = false; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Olustur()
        {
            if (I != null) return;
            var go = new GameObject("SesliSohbet");
            DontDestroyOnLoad(go);
            go.AddComponent<SesliSohbet>();
        }

        void Awake()
        {
            if (I != null && I != this) { Destroy(gameObject); return; }
            I = this;
        }

        // ---------------------------------------------------------------------
        void Update()
        {
            var nm = NetworkManager.Singleton;
            var od = OyunDurumu.I;
            bool bagli = nm != null && nm.IsListening && od != null && od.IsSpawned;
            string istenen = bagli && Ayarlar.SesliSohbet && !od.SunumModu.Value ? od.SesKanali.Value.ToString() : null;
            if (string.IsNullOrEmpty(istenen)) istenen = null;

            if (!islemde && istenen != kanal)
            {
                if (istenen != null) _ = KanalaGir(istenen);
                else if (kanal != null) _ = KanaldanCik();
            }

            // Tuşlar (sadece odadayken; menüdeki yazı kutularına karışmasın)
            var kb = Keyboard.current;
            if (Durum == Hal.Bagli && kb != null)
            {
                if (kb.tKey.wasPressedThisFrame)
                {
                    MikrofonAcik = !MikrofonAcik;
                    SesYonetici.Cal(Ses.Tik);
                }
                bool konusabilir = MikrofonAcik && (!Ayarlar.BasKonus || kb.vKey.isPressed);
                MikrofonuAyarla(konusabilir);
            }

            // Kim konuşuyor
            bool ben = false, ortak = false, ortakVar = false;
            foreach (var p in katilimcilar)
            {
                if (p == null) continue;
                if (p.IsSelf) ben |= p.SpeechDetected;
                else { ortakVar = true; ortak |= p.SpeechDetected; }
            }
            BenKonusuyor = ben && Durum == Hal.Bagli;
            OrtakKonusuyor = ortak;
            OrtakVar = ortakVar;
        }

        bool sonMikrofon = true;
        void MikrofonuAyarla(bool acik)
        {
            if (acik == sonMikrofon) return;
            sonMikrofon = acik;
            try
            {
                if (acik) VivoxService.Instance.UnmuteInputDevice();
                else VivoxService.Instance.MuteInputDevice();
            }
            catch (Exception e) { Debug.LogWarning(e.Message); }
        }

        // ---------------------------------------------------------------------
        async Task Hazirla()
        {
            await Arkadaslar.ServisleriHazirla(); // UGS + kalıcı kimlikle giriş
            if (!vivoxHazir)
            {
                try { await VivoxService.Instance.InitializeAsync(); }
                catch (Exception e) when (e.Message.Contains("5041") || e.Message.ToLowerInvariant().Contains("already")) { }
                vivoxHazir = true;
                var v = VivoxService.Instance;
                v.LoggedIn += () => girisYapildi = true;
                v.LoggedOut += () => { girisYapildi = false; katilimcilar.Clear(); };
                v.ChannelJoined += c => { if (c == kanal) Durum = Hal.Bagli; };
                v.ChannelLeft += c => { if (c == kanal || kanal == null) katilimcilar.Clear(); };
                v.ParticipantAddedToChannel += p => { if (p.ChannelName == kanal) katilimcilar.Add(p); };
                v.ParticipantRemovedFromChannel += p => katilimcilar.Remove(p);
            }
            if (!girisYapildi)
            {
                string ad = Arkadaslar.I != null && Arkadaslar.I.Hazir ? Arkadaslar.KisaAd(Arkadaslar.I.Adim) : "Oyuncu";
                await VivoxService.Instance.LoginAsync(new LoginOptions { DisplayName = ad });
                girisYapildi = true;
            }
        }

        async Task KanalaGir(string ad)
        {
            islemde = true;
            Durum = Hal.Baglaniyor;
            try
            {
                if (kanal != null) await VivoxService.Instance.LeaveAllChannelsAsync();
                katilimcilar.Clear();
                await Hazirla();
                kanal = ad; // ChannelJoined olayı bununla eşleşsin diye çağrıdan önce
                sonMikrofon = true;
                VivoxService.Instance.UnmuteInputDevice();
                await VivoxService.Instance.JoinGroupChannelAsync(ad, ChatCapability.AudioOnly);
            }
            catch (Exception e)
            {
                Debug.LogWarning("Sesli sohbete bağlanılamadı: " + e.Message);
                Durum = Hal.Hata;
                kanal = ad; // aynı kanala sürekli yeniden denemesin (odadan çıkınca sıfırlanır)
            }
            islemde = false;
        }

        async Task KanaldanCik()
        {
            islemde = true;
            try { if (vivoxHazir && girisYapildi) await VivoxService.Instance.LeaveAllChannelsAsync(); }
            catch (Exception e) { Debug.LogWarning(e.Message); }
            kanal = null;
            katilimcilar.Clear();
            Durum = Hal.Kapali;
            islemde = false;
        }

        /// <summary>Arayüz için kısa durum yazısı (null: gösterme).</summary>
        public string DurumYazisi()
        {
            switch (Durum)
            {
                case Hal.Baglaniyor: return "Ses bağlanıyor...";
                case Hal.Hata: return "<color=#AAACB4>Sesli sohbet bağlanamadı</color>";
                case Hal.Bagli:
                    if (!MikrofonAcik) return "<color=#E0383D>Mikrofon kapalı</color>  ·  T ile aç";
                    string ben = Ayarlar.BasKonus
                        ? (BenKonusuyor ? "<color=#50D678>Konuşuyorsun</color>" : "Konuşmak için V'yi basılı tut")
                        : (BenKonusuyor ? "<color=#50D678>Konuşuyorsun</color>" : "Mikrofon açık  ·  T ile kapat");
                    string ortak = !OrtakVar ? "" : OrtakKonusuyor ? "   ·   <color=#FFD54A>Ortağın konuşuyor</color>" : "";
                    return ben + ortak;
                default: return null;
            }
        }

        void OnApplicationQuit()
        {
            try { if (vivoxHazir && girisYapildi) _ = VivoxService.Instance.LeaveAllChannelsAsync(); } catch { }
        }
    }
}
