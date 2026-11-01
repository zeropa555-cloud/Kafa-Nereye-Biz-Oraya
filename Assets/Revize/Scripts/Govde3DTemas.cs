using UnityEngine;

namespace KafaNereye
{
    /// <summary>3D gövdenin çarpışmalarını GovdeKontrol'e iletir (cam köprü için).</summary>
    [RequireComponent(typeof(CharacterController))]
    public class Govde3DTemas : MonoBehaviour
    {
        void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (GovdeKontrol.I != null) GovdeKontrol.I.Carpti(hit);
        }
    }
}
