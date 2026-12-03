// ============================================================================
// Kafa Nereye Biz Oraya · VantilatorAleti.cs
// Mekanik: Vantilatörün tıklanan parçası (#33). Unity bileşeni dosya adıyla aynı olmalı, o yüzden
//          ayrı dosyada.
// Neden:   Unity her bileşeni dosya adıyla aynı ayrı bir dosyada istiyor; tıklama noktası bulmaca
//          mantığından ayrı tutuldu.
// ============================================================================

// Vantilatörün tıklanan parçası (#33). Unity bileşeni dosya adıyla aynı olmalı, o yüzden ayrı dosyada.
// Clickable part of the fan (#33). A Unity component must match its file name, so it lives in its own file.

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    /// <summary>Vantilatörün tıklanan parçası (BEDEN sol tık) — Clickable part of the fan (BEDEN left click)</summary>
    public class VantilatorAleti : MonoBehaviour
    {
        public VantilatorAlani Alan;
        public int Tus = 2;   // -1 sola, 0 kapalı, 1 sağa (ayaktaki tuşlar); 2 = gövde: sırayla değiştirir — -1 left, 0 off, 1 right (base buttons); 2 = body: cycles
        Collider tik;

        /// <summary>Sunucu: tuşsa o yöne geçer, gövdeyse sırayla değiştirir — Server: a button picks its direction, the body cycles</summary>
        public void Bas()
        {
            if (Alan == null) return;
            if (Tus >= -1 && Tus <= 1) Alan.Sec(Tus);
            else Alan.Tikla();
        }

        static readonly List<VantilatorAleti> hepsi = new List<VantilatorAleti>();
        void OnEnable() { if (!hepsi.Contains(this)) hepsi.Add(this); }
        void OnDisable() { hepsi.Remove(this); }

        public static VantilatorAleti Bul(Collider c) => c != null ? c.GetComponentInParent<VantilatorAleti>() : null;

        Collider Tik { get { if (tik == null) tik = GetComponent<Collider>(); return tik; } }

        /// <summary>Menzil içindeki vantilatör (yakın olan) — The fan within range (nearest)</summary>
        public static VantilatorAleti Onundeki(Vector3 goz, float menzil)
        {
            VantilatorAleti en = null;
            float enYakin = menzil * menzil;
            foreach (var m in hepsi)
            {
                if (m == null || m.Alan == null || !m.isActiveAndEnabled) continue;
                Vector3 nokta = m.Tik != null && m.Tik.enabled ? m.Tik.ClosestPoint(goz) : m.transform.position;
                float d = (nokta - goz).sqrMagnitude;
                if (d < enYakin) { enYakin = d; en = m; }
            }
            return en;
        }
    }
}
