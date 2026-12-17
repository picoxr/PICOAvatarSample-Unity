using UnityEngine;

#if XRI_300
using XRRayInteractor = UnityEngine.XR.Interaction.Toolkit.Interactors.XRRayInteractor;
#else
using XRRayInteractor = UnityEngine.XR.Interaction.Toolkit.XRRayInteractor;
#endif

namespace Pico.Avatar.Sample
{
    public static class XriRayInteractor
    {
        public static bool TryGet(MonoBehaviour component, out XRRayInteractor rayInteractor)
        {
            rayInteractor = component as XRRayInteractor;
            return rayInteractor != null;
        }
    }
}
