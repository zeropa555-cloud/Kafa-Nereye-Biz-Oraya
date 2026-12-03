// ============================================================================
// Kafa Nereye Biz Oraya · SuMuslugu.cs
// Mekanik: Odadaki musluk ya da tıpa (banyo). Unity bileşeni dosya adıyla aynı olmalı, o yüzden
//          ayrı dosyada.
// Neden:   Unity her bileşeni dosya adıyla aynı ayrı bir dosyada istiyor; musluk/tıpa tıklaması su
//          mantığından (SuAlani) ayrı tutuldu.
// ============================================================================

// Odadaki musluk ya da tıpa (banyo). Unity bileşeni dosya adıyla aynı olmalı, o yüzden ayrı dosyada.
// Room tap or plug (bathroom). A Unity component must match its file name, so it lives in its own file.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Odadaki musluk ya da tıpa: BEDEN musluğu G ile, tıpayı sol tıkla açar/kapatır — Room tap or plug: BEDEN uses G for the tap, LMB for the plug</summary>
    public class SuMuslugu : MonoBehaviour
    {
        public SuAlani Alan;
        public bool Tipa;

        public static SuMuslugu Bul(Collider c) => c != null ? c.GetComponentInParent<SuMuslugu>() : null;

        static readonly System.Collections.Generic.List<SuMuslugu> hepsi = new System.Collections.Generic.List<SuMuslugu>();
        public static bool VarMi => hepsi.Count > 0;
        /// <summary>Tıklanabilir musluk/tıpaların hepsi: kayıtlı liste + sahnede bulunanlar (liste bir şekilde eksik kalırsa) — Every clickable tap/plug: the registered list plus a scene search (in case the list misses one)</summary>
        static System.Collections.Generic.List<SuMuslugu> Adaylar()
        {
            var l = new System.Collections.Generic.List<SuMuslugu>(hepsi);
            foreach (var m in Object.FindObjectsByType<SuMuslugu>())
                if (!l.Contains(m)) l.Add(m);
            return l;
        }

        /// <summary>Çarpıştırıcı: kendinde yoksa çocuklarda ara — Collider: look on children if not on itself</summary>
        Collider Tik
        {
            get
            {
                if (tik == null) tik = GetComponent<Collider>();
                if (tik == null) tik = GetComponentInChildren<Collider>();
                return tik;
            }
        }

        /// <summary>Göğse en yakın nokta; çarpıştırıcı yoksa nesnenin kendisi — Closest point to the chest; the object itself if no collider</summary>
        Vector3 EnYakinNokta(Vector3 p)
        {
            var c = Tik;
            return c != null && c.enabled ? c.ClosestPoint(p) : transform.position + Vector3.up * 1.4f;
        }

        Vector3 Merkez => Tik != null ? Tik.bounds.center : transform.position + Vector3.up * 1.4f;

        /// <summary>Teşhis: en yakın musluk/tıpaya mesafe — Diagnostics: distance to the nearest tap/plug</summary>
        public static float EnYakinMesafe(Vector3 p)
        {
            float en = 999f;
            var l = Adaylar();
            var sb = new System.Text.StringBuilder($"[Tık] liste {hepsi.Count}, sahne {l.Count}: ");
            foreach (var m in l)
            {
                if (m == null) continue;
                float d = Vector3.Distance(m.EnYakinNokta(p), p);
                sb.Append($"{m.name} x{m.transform.position.x:0} {(m.Tik != null ? "kutu" : "KUTUYOK")} {(hepsi.Contains(m) ? "" : "LİSTEDEYOK ")}{d:0.0}m | ");
                en = Mathf.Min(en, d);
            }
            Debug.Log(sb.ToString());
            return en;
        }
        Collider tik;
        void OnEnable() { if (!hepsi.Contains(this)) hepsi.Add(this); tik = null; }
        void OnDisable() { hepsi.Remove(this); }

        /// <summary>Affedici seçim: yakında ve bakılan yönde olan musluk/tıpa (ışın küvet kenarına takılırsa) — Forgiving pick: nearby tap/plug in the look direction (if the ray hits the tub rim)</summary>
        public enum Tur { Hepsi, Musluk, Tipa }

        public static SuMuslugu Onundeki(Vector3 goz, Vector3 bakis, float menzil, Tur tur = Tur.Hepsi)
        {
            Vector3 yatay = new Vector3(bakis.x, 0f, bakis.z);
            if (yatay.sqrMagnitude < 1e-4f) return null;
            yatay.Normalize();
            SuMuslugu en = null, yakin = null;
            float enIyi = 0.55f; // Yaklaşık 56° koni — about a 56° cone
            float enYakin = menzil * menzil; // Menzil içindeyse bakmasa da en yakını seçilir — Within range the nearest is picked even if not faced
            foreach (var m in Adaylar())
            {
                if (m == null || m.Alan == null || !m.isActiveAndEnabled) continue;
                if ((tur == Tur.Musluk && m.Tipa) || (tur == Tur.Tipa && !m.Tipa)) continue;
                Vector3 fark = m.EnYakinNokta(goz) - goz;
                if (fark.sqrMagnitude < enYakin) { enYakin = fark.sqrMagnitude; yakin = m; }
                if (fark.sqrMagnitude > menzil * menzil) continue;
                Vector3 merkez = m.Merkez - goz;
                merkez.y = 0f;
                if (merkez.sqrMagnitude < 1e-4f) return m;
                float d = Vector3.Dot(merkez.normalized, yatay);
                if (d > enIyi) { enIyi = d; en = m; }
            }
            return en != null ? en : yakin;
        }
    }
}
