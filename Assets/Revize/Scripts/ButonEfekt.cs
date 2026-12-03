// ============================================================================
// Kafa Nereye Biz Oraya · ButonEfekt.cs
// Mekanik: Menü butonlarına üstüne gelince büyüme ve parlama, basınca küçülme efekti verir.
// Neden:   Menüyü canlı ve tıklanabilir hissettirmek için.
// ============================================================================

// Menü butonlarına üstüne gelince büyüme ve parlama, basınca küçülme efekti verir.
// Gives menu buttons a hover grow/glow and press shrink effect.

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace KafaNereye
{
    /// <summary>Üstüne gelince büyür ve parlar, basınca küçülür — Grows and glows on hover, shrinks on press</summary>
    public class ButonEfekt : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        public float UzerindeOlcek = 1.05f;
        public float BasiliOlcek = 0.96f;

        bool uzerinde, basili;
        Selectable secilebilir;

        void Awake() { secilebilir = GetComponent<Selectable>(); }

        void OnDisable()
        {
            uzerinde = basili = false;
            transform.localScale = Vector3.one;
        }

        public void OnPointerEnter(PointerEventData e)
        {
            if (secilebilir != null && !secilebilir.interactable) return;
            uzerinde = true;
            SesYonetici.Cal(Ses.Tik, 1.6f);
        }

        public void OnPointerExit(PointerEventData e) { uzerinde = false; basili = false; }
        public void OnPointerDown(PointerEventData e) { basili = true; }
        public void OnPointerUp(PointerEventData e) { basili = false; }

        void Update()
        {
            float hedef = basili ? BasiliOlcek : uzerinde ? UzerindeOlcek : 1f;
            float s = Mathf.Lerp(transform.localScale.x, hedef, 18f * Time.unscaledDeltaTime);
            transform.localScale = new Vector3(s, s, 1f);
        }
    }
}
