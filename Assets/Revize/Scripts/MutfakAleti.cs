// ============================================================================
// Kafa Nereye Biz Oraya · MutfakAleti.cs
// Mekanik: Mutfak eşyası (#31): odadaki tıklanabilir ocak düğmesi ya da buzdolabı. Unity bileşeni
//          dosya adıyla aynı olmalı, o yüzden ayrı dosyada.
// Neden:   Unity her bileşeni dosya adıyla aynı ayrı bir dosyada istiyor; tıklama noktası bulmaca
//          mantığından ayrı tutuldu.
// ============================================================================

// Mutfak eşyası (#31): odadaki tıklanabilir ocak düğmesi ya da buzdolabı. Unity bileşeni dosya adıyla aynı olmalı, o yüzden ayrı dosyada.
// Kitchen item (#31): clickable stove knob or fridge. A Unity component must match its file name, so it lives in its own file.

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    /// <summary>Odadaki tıklanabilir mutfak eşyası: ocak düğmesi ya da buzdolabı — Clickable kitchen item in the room: stove knob or fridge</summary>
    public class MutfakAleti : MonoBehaviour
    {
        public enum Tur { Ocak, Dolap }
        public MutfakAlani Alan;
        public Tur Cesit;
        Collider tik;

        static readonly List<MutfakAleti> hepsi = new List<MutfakAleti>();
        void OnEnable() { if (!hepsi.Contains(this)) hepsi.Add(this); }
        void OnDisable() { hepsi.Remove(this); }

        public static MutfakAleti Bul(Collider c) => c != null ? c.GetComponentInParent<MutfakAleti>() : null;

        Collider Tik { get { if (tik == null) tik = GetComponent<Collider>(); return tik; } }

        /// <summary>Yakındaki (menzil içinde) en uygun alet; bakılan yön öncelikli — Best item within range; facing direction preferred</summary>
        public static MutfakAleti Onundeki(Vector3 goz, Vector3 bakis, float menzil)
        {
            Vector3 yatay = new Vector3(bakis.x, 0f, bakis.z);
            if (yatay.sqrMagnitude > 1e-4f) yatay.Normalize();
            MutfakAleti en = null, yakin = null;
            float enIyi = 0.55f, enYakin = menzil * menzil;
            foreach (var m in hepsi)
            {
                if (m == null || m.Alan == null || !m.isActiveAndEnabled) continue;
                Vector3 nokta = m.Tik != null && m.Tik.enabled ? m.Tik.ClosestPoint(goz) : m.transform.position;
                Vector3 fark = nokta - goz;
                if (fark.sqrMagnitude > menzil * menzil) continue;
                if (fark.sqrMagnitude < enYakin) { enYakin = fark.sqrMagnitude; yakin = m; }
                Vector3 merkez = (m.Tik != null ? m.Tik.bounds.center : m.transform.position) - goz; merkez.y = 0f;
                if (merkez.sqrMagnitude < 1e-4f) return m;
                float d = Vector3.Dot(merkez.normalized, yatay);
                if (d > enIyi) { enIyi = d; en = m; }
            }
            return en != null ? en : yakin;
        }
    }
}
