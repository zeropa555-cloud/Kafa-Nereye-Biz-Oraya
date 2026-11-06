// 3D gövdenin çarpışmalarını cam köprü için GovdeKontrol'e iletir.
// Forwards the 3D body's collisions to GovdeKontrol for the glass bridge.

using UnityEngine;

namespace KafaNereye
{
    [RequireComponent(typeof(CharacterController))]
    public class Govde3DTemas : MonoBehaviour
    {
        void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (GovdeKontrol.I != null) GovdeKontrol.I.Carpti(hit);
        }
    }
}
