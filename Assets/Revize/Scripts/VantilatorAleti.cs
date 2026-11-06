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
        Collider tik;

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
