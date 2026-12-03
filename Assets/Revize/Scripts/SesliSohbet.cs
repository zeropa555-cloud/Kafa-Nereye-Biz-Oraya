// ============================================================================
// Kafa Nereye Biz Oraya · SesliSohbet.cs
// Mekanik: Vivox ile odadaki iki oyuncuyu aynı ses kanalına bağlar; mikrofon seçimi, bas-konuş ve
//          sessize alma burada.
// Neden:   Oyun iletişime dayanıyor; ayrı bir programa gerek kalmadan konuşabilmek için.
// ============================================================================

// Vivox ile odadaki iki oyuncuyu aynı ses kanalına bağlar; mikrofon seçimi, bas-konuş ve sessize alma burada.
// Connects both players in a room to one Vivox voice channel; handles mic selection, push-to-talk and mute.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Services.Vivox;
using UnityEngine;
using UnityEngine.InputSystem;

namespace KafaNereye
{
    /// <summary>Mikrofon hep açık ya da bas-konuş (V), T: kapat/aç; sunum modunda kapalı, internet gerekir — Open mic or PTT (V), T mutes; needs internet</summary>
    public class SesliSohbet : MonoBehaviour
    {
        public static SesliSohbet I { get; private set; }

        public enum Hal { Kapali, Baglaniyor, Bagli, Hata }
        public Hal Durum { get; private set; } = Hal.Kapali;
        public bool OrtakKonusuyor { get; private set; }
        public bool BenKonusuyor { get; private set; }
        public bool OrtakVar { get; private set; }
        public bool MikrofonAcik { get; private set; } = true;
        /// <summary>Kendi ses seviyem (0..1; mikrofon kapalı/bağlı değilsek 0); sessiz bölüm kullanır — My voice level, used by the quiet level</summary>
        public float BenEnerji { get; private set; }

        static bool vivoxHazir; // InitializeAsync bir kez çağrılır (ikincisi hata verir) — InitializeAsync only once (second call throws)
        bool girisYapildi, islemde;
        string kanal;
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

        void Update()
        {
            var nm = NetworkManager.Singleton;
            var od = OyunDurumu.I;
            bool bagli = nm != null && nm.IsListening && od != null && od.IsSpawned;
            // Günün kuralı "Telsiz yok": oyunda sesli sohbet kapanır (lobide açık) — Daily rule "No radio": voice off in game, on in lobby
            string istenen = bagli && Ayarlar.SesliSohbet && !od.SunumModu.Value && !Gunluk.KuralVar(GunKurali.Telsiz) ? od.SesKanali.Value.ToString() : null;
            if (string.IsNullOrEmpty(istenen)) istenen = null;

            if (!islemde && istenen != kanal)
            {
                if (istenen != null) _ = KanalaGir(istenen);
                else if (kanal != null) _ = KanaldanCik();
            }

            // Tuşlar sadece odadayken (menüdeki yazı kutularına karışmasın) — Keys only in a room (don't clash with menu text fields)
            var kb = Keyboard.current;
            if (Durum == Hal.Bagli && kb != null)
            {
                if (Tuslar.Basildi(kb, Eylem.Mikrofon))
                {
                    MikrofonAcik = !MikrofonAcik;
                    SesYonetici.Cal(Ses.Tik);
                }
                bool konusabilir = MikrofonAcik && (!Ayarlar.BasKonus || Tuslar.Basili(kb, Eylem.BasKonus));
                MikrofonuAyarla(konusabilir);
            }

            bool ben = false, ortak = false, ortakVar = false;
            float enerji = 0f;
            foreach (var p in katilimcilar)
            {
                if (p == null) continue;
                if (p.IsSelf) { ben |= p.SpeechDetected; enerji = (float)p.AudioEnergy; }
                else { ortakVar = true; ortak |= p.SpeechDetected; }
            }
            BenKonusuyor = ben && Durum == Hal.Bagli;
            BenEnerji = Durum == Hal.Bagli && sonMikrofon ? enerji : 0f;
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

        async Task Hazirla()
        {
            await Arkadaslar.ServisleriHazirla(); // UGS + kalıcı kimlikle giriş — Sign in to UGS with persistent identity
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
                v.AvailableInputDevicesChanged += () => { if (girisYapildi) _ = CihazUygula(); };
            }
            if (!girisYapildi)
            {
                string ad = Arkadaslar.I != null && Arkadaslar.I.Hazir ? Arkadaslar.KisaAd(Arkadaslar.I.Adim) : "Oyuncu";
                await VivoxService.Instance.LoginAsync(new LoginOptions { DisplayName = ad });
                girisYapildi = true;
            }
            await CihazUygula();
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
                kanal = ad; // ChannelJoined olayı eşleşsin diye çağrıdan önce atanır — Set before the call so ChannelJoined can match it
                sonMikrofon = true;
                VivoxService.Instance.UnmuteInputDevice();
                await VivoxService.Instance.JoinGroupChannelAsync(ad, ChatCapability.AudioOnly);
            }
            catch (Exception e)
            {
                Debug.LogWarning("Sesli sohbete bağlanılamadı: " + e.Message);
                Durum = Hal.Hata;
                kanal = ad; // Aynı kanala sürekli yeniden denemesin (odadan çıkınca sıfırlanır) — Don't retry the same channel endlessly (reset on leave)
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

        // Mikrofon seçimi: liste Microphone.devices'tan; bağlanınca aynı adlı Vivox cihazı seçilir, "" = Windows varsayılanı — Mic selection by name

        /// <summary>İlk eleman "" (varsayılan), sonra bilgisayardaki mikrofonlar — First is "" (default), then system mics</summary>
        public static List<string> Mikrofonlar()
        {
            var l = new List<string> { "" };
            foreach (var d in Microphone.devices)
                if (!string.IsNullOrEmpty(d) && !l.Contains(d)) l.Add(d);
            return l;
        }

        /// <summary>"Microphone (Realtek Audio)" → "Realtek Audio"; uzun adlar kısaltılır — Shortens mic names</summary>
        public static string KisaAd(string ad)
        {
            if (string.IsNullOrEmpty(ad)) return "";
            string s = ad.Trim();
            int p = s.IndexOf('(');
            if (p > 0 && s.EndsWith(")"))
            {
                string bas = s.Substring(0, p).Trim().ToLowerInvariant();
                if (bas == "microphone" || bas == "mikrofon" || bas == "mic" || bas == "microphone array" || bas == "mikrofon dizisi")
                    s = s.Substring(p + 1, s.Length - p - 2).Trim();
            }
            return s.Length > 26 ? s.Substring(0, 25) + "…" : s;
        }

        /// <summary>Ayarlar.Mikrofon değişince çağrılır; bağlıysak cihazı hemen değiştirir — Called on mic setting change; applies at once if connected</summary>
        public void MikrofonuSec() { if (vivoxHazir && girisYapildi) _ = CihazUygula(); }

        async Task CihazUygula()
        {
            try
            {
                var v = VivoxService.Instance;
                var liste = v.AvailableInputDevices;
                if (liste == null || liste.Count == 0) return;
                string istenen = Ayarlar.Mikrofon;
                VivoxInputDevice hedef = null;
                if (string.IsNullOrEmpty(istenen))
                {
                    foreach (var d in liste)
                        if ((d.DeviceID ?? "").ToLowerInvariant().Contains("default") || (d.DeviceName ?? "").ToLowerInvariant().Contains("default")) { hedef = d; break; }
                }
                else
                {
                    string k = istenen.ToLowerInvariant();
                    foreach (var d in liste) if (d.DeviceName == istenen) { hedef = d; break; }
                    if (hedef == null)
                        foreach (var d in liste)
                        {
                            string n = (d.DeviceName ?? "").ToLowerInvariant();
                            if (n.Length > 0 && (n.Contains(k) || k.Contains(n))) { hedef = d; break; }
                        }
                    if (hedef == null) Debug.LogWarning("Seçilen mikrofon bulunamadı, varsayılan kullanılıyor: " + istenen);
                }
                if (hedef == null) return;
                if (v.ActiveInputDevice != null && v.ActiveInputDevice.DeviceID == hedef.DeviceID) return;
                await v.SetActiveInputDeviceAsync(hedef);
            }
            catch (Exception e) { Debug.LogWarning("Mikrofon değiştirilemedi: " + e.Message); }
        }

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
