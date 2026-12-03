// ============================================================================
// Kafa Nereye Biz Oraya · KarakterAnim.cs
// Mekanik: Karakteri iskeletsiz, kodla canlandırır: nefes, kafa sallanması, kol-bacak sallama,
//          zıplama ve göz kırpma.
// Neden:   İskelet ve animasyon dosyası olmadan karakterleri canlı göstermek için.
// ============================================================================

// Karakteri iskeletsiz, kodla canlandırır: nefes, kafa sallanması, kol-bacak sallama, zıplama ve göz kırpma.
// Animates the character in code without a rig: breathing, head bob, arm/leg swing, jumping and blinking.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Modelde Govde, Kafa, KolSol, KolSag, GozSol, GozSag parçaları olmalı — Model needs these named parts</summary>
    public class KarakterAnim : MonoBehaviour
    {
        [Header("Dururken")]
        public float NefesHizi = 2.2f;
        public float NefesMiktari = 0.025f;
        public float KafaSallanma = 2f;
        public float KolKipirti = 3f;

        [Header("Yürürken")]
        public float AdimHizi = 11f;
        public float KolSallama = 22f;
        public float KafaAdim = 2f;
        public float BacakSallama = 32f;

        [Header("Zıplarken")]
        public float KolKaldirma = 55f;

        Transform govde, kafa, kolSol, kolSag, gozSol, gozSag, bacakSol, bacakSag;
        Vector3 govdeOlcek, kafaKonum, gozOlcekSol, gozOlcekSag;
        Quaternion kafaDonus, kolSolDonus, kolSagDonus, bacakSolDonus, bacakSagDonus;
        float adimFaz;
        int sonAyak;
        Vector3 yumusakHiz;

        Vector3 sonKonum;
        float yuruyus, dikey;
        float kirpmaBasi = -10f, sonrakiKirpma;
        float faz;

        void Start()
        {
            govde = Bul("Govde");
            kafa = Bul("Kafa");
            kolSol = Bul("KolSol");
            kolSag = Bul("KolSag");
            gozSol = Bul("GozSol");
            gozSag = Bul("GozSag");
            bacakSol = Bul("BacakSol");
            bacakSag = Bul("BacakSag");
            if (bacakSol) bacakSolDonus = bacakSol.localRotation;
            if (bacakSag) bacakSagDonus = bacakSag.localRotation;

            // Gözler FBX'te köke bağlı gelir (eksen hatası olmasın); kafayla birlikte dönsünler — Eyes come parented to root; rotate them with the head
            if (kafa)
            {
                if (gozSol && gozSol.parent != kafa) gozSol.SetParent(kafa, true);
                if (gozSag && gozSag.parent != kafa) gozSag.SetParent(kafa, true);
            }

            if (govde) govdeOlcek = govde.localScale;
            if (kafa) { kafaKonum = kafa.localPosition; kafaDonus = kafa.localRotation; }
            if (kolSol) kolSolDonus = kolSol.localRotation;
            if (kolSag) kolSagDonus = kolSag.localRotation;
            if (gozSol) gozOlcekSol = gozSol.localScale;
            if (gozSag) gozOlcekSag = gozSag.localScale;

            sonKonum = transform.position;
            faz = Random.value * 10f;
            sonrakiKirpma = Time.time + Random.Range(1.5f, 4f);
        }

        Transform Bul(string ad)
        {
            foreach (var t in GetComponentsInChildren<Transform>(true))
                if (t.name == ad) return t;
            return null;
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            // Hareketi konum değişiminden çıkar (ağda karşı tarafta da çalışsın) — Derive motion from position delta so it works on remote clients
            Vector3 p = transform.position;
            Vector3 fark = p - sonKonum;
            sonKonum = p;
            if (fark.sqrMagnitude > 4f) fark = Vector3.zero; // Işınlanma (tek karede 2 m'den fazla) — Teleport (over 2 m in one frame)
            // Fizik adımı ile kare hızı farklıysa bazı karelerde hız 0 görünür; yumuşat — Smooth speed; physics vs frame rate gives zero-move frames
            yumusakHiz = Vector3.Lerp(yumusakHiz, fark / dt, 1f - Mathf.Exp(-12f * dt));
            Vector3 hiz = yumusakHiz;

            yuruyus = Mathf.Lerp(yuruyus, Mathf.Clamp01(new Vector2(hiz.x, hiz.z).magnitude / 5f), 10f * dt);
            dikey = Mathf.Lerp(dikey, hiz.y, 8f * dt);
            float durgun = 1f - yuruyus;
            float t = Time.time + faz;
            float yatayHiz = new Vector2(hiz.x, hiz.z).magnitude;
            adimFaz += dt * Mathf.Lerp(AdimHizi * 0.6f, AdimHizi * 1.15f, Mathf.Clamp01(yatayHiz / 5f)) * yuruyus;
            bool havada = Mathf.Abs(dikey) > 1.5f;
            // Her ayak yere değdiğinde adım sesi (zemine göre) — Footstep each time a foot lands (by surface)
            int ayak = Mathf.FloorToInt(adimFaz / Mathf.PI);
            if (ayak != sonAyak)
            {
                sonAyak = ayak;
                if (yuruyus > 0.35f && !havada) AdimSesi.Bas(transform);
            }

            float nefes = Mathf.Sin(t * NefesHizi);
            if (govde)
            {
                float ny = 1f + NefesMiktari * nefes * durgun;
                float nx = 1f - NefesMiktari * 0.5f * nefes * durgun;
                govde.localScale = new Vector3(govdeOlcek.x * nx, govdeOlcek.y * ny, govdeOlcek.z * nx);
            }

            if (kafa)
            {
                float yan = Mathf.Sin(t * 1.3f) * KafaSallanma * durgun;
                float adim = Mathf.Sin(adimFaz * 2f) * KafaAdim * yuruyus;
                float yukari = 0.012f * nefes * durgun + Mathf.Abs(Mathf.Sin(adimFaz)) * 0.03f * yuruyus;
                kafa.localPosition = kafaKonum + Vector3.up * yukari;
                kafa.localRotation = kafaDonus * Quaternion.Euler(adim, 0f, yan);
            }

            float kipirti = Mathf.Sin(t * NefesHizi + 0.6f) * KolKipirti;
            float sallama = Mathf.Sin(adimFaz) * KolSallama * yuruyus;
            float kaldir = Mathf.Clamp01((dikey - 2.5f) / 5f) * KolKaldirma;
            KolAyarla(kolSol, kolSolDonus, kipirti + kaldir, sallama);
            KolAyarla(kolSag, kolSagDonus, kipirti + kaldir, -sallama);
            PozUygula(t);

            // Bacaklar kollarla ters fazda; havadayken biri öne biri geriye — Legs opposite to arms; split while airborne
            float bacak = havada ? 18f : Mathf.Sin(adimFaz) * BacakSallama * yuruyus;
            if (bacakSol) bacakSol.localRotation = bacakSolDonus * Quaternion.Euler(-bacak, 0f, 0f);
            if (bacakSag) bacakSag.localRotation = bacakSagDonus * Quaternion.Euler(havada ? -bacak * 0.4f : bacak, 0f, 0f);

            if (Time.time >= sonrakiKirpma)
            {
                kirpmaBasi = Time.time;
                sonrakiKirpma = Time.time + Random.Range(2.2f, 5f);
                if (Random.value < 0.2f) sonrakiKirpma = Time.time + 0.25f;
            }
            float k = Time.time - kirpmaBasi;
            float kapak = k < 0.14f ? Mathf.Sin(k / 0.14f * Mathf.PI) : 0f;
            if (gozSol) gozSol.localScale = new Vector3(gozOlcekSol.x, gozOlcekSol.y * (1f - 0.9f * kapak), gozOlcekSol.z);
            if (gozSag) gozSag.localScale = new Vector3(gozOlcekSag.x, gozOlcekSag.y * (1f - 0.9f * kapak), gozOlcekSag.z);
        }

        /// <summary>Fotoğraf modu pozu (yalnız bu bilgisayarda görünür) — Photo mode pose (local only)</summary>
        void PozUygula(float t)
        {
            if (!FotoModu.Aktif || FotoModu.Poz == 0) return;
            switch (FotoModu.Poz)
            {
                case 1: // Selam: sağ kol havada sallanır — Wave: right arm up, waving
                    KolAyarla(kolSag, kolSagDonus, 150f + Mathf.Sin(t * 9f) * 18f, 0f);
                    break;
                case 2: // Zafer: iki kol havada — Victory: both arms up
                    KolAyarla(kolSol, kolSolDonus, 160f, 0f);
                    KolAyarla(kolSag, kolSagDonus, 160f, 0f);
                    break;
                case 3: // Kucak: kollar iki yana açık — Hug: arms wide open
                    KolAyarla(kolSol, kolSolDonus, 90f, -10f);
                    KolAyarla(kolSag, kolSagDonus, 90f, -10f);
                    break;
            }
        }

        void KolAyarla(Transform kol, Quaternion temel, float acilma, float ileriGeri)
        {
            if (kol == null) return;
            // Kol kendi tarafına açılır (Z), ileri-geri sallanır (X) — Arm opens to its side (Z) and swings (X)
            float taraf = Mathf.Sign(kol.localPosition.x);
            kol.localRotation = temel * Quaternion.Euler(ileriGeri, 0f, taraf * acilma);
        }
    }
}
