using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class XRTwoHandAttach : XRGrabInteractable
{
    public Transform leftHandAttachTransform;
    public Transform rightHandAttachTransform;

    public override Transform GetAttachTransform(IXRInteractor interactor)
    {
        if (interactor.transform.CompareTag("Left Hand"))
        {
            return leftHandAttachTransform;
        }
        if (interactor.transform.CompareTag("Right Hand"))
        {
            return rightHandAttachTransform;
        }


        return base.GetAttachTransform(interactor);
    }
}