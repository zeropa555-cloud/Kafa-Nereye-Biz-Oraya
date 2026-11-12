// Slayt makinesi bölümünün makinesi (#45): BEDEN sol tıkla bir sonraki slayda geçer. Unity bileşeni dosya adıyla aynı olmalı.
// The projector of the slide projector level (#45): BEDEN left-clicks to advance to the next slide. A Unity component must match its file name.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Slayt makinesi (BEDEN sol tık) — Slide projector (BEDEN left-click)</summary>
    public class SlaytAleti : MonoBehaviour
    {
        public SlaytAlani Alan;

        public static SlaytAleti Bul(Collider c) => c != null ? c.GetComponentInParent<SlaytAleti>() : null;
    }
}
