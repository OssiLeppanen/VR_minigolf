using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;


public class XRTwoHandAttach : XRGrabInteractable
{
	public Transform leftHandAttachTransform;
	public Transform rightHandAttachTransform;
	public Transform leftHandLowerAttachTransform;
	public Transform rightHandLowerAttachTransform;

	private IXRSelectInteractor leftHand;
	private IXRSelectInteractor rightHand;

	public override Transform GetAttachTransform(IXRInteractor interactor)
	{
		if (interactor.transform.CompareTag("Left Hand"))
		{
			if (leftHand != null && rightHand != null &&
				leftHandLowerAttachTransform != null)
				return leftHandLowerAttachTransform;

			if (leftHandAttachTransform != null)
				return leftHandAttachTransform;
		}

		if (interactor.transform.CompareTag("Right Hand"))
		{
			if (leftHand != null && rightHand != null &&
				rightHandLowerAttachTransform != null)
				return rightHandLowerAttachTransform;

			if (rightHandAttachTransform != null)
				return rightHandAttachTransform;
		}

		return base.GetAttachTransform(interactor);
	}

	protected override void OnSelectEntering(SelectEnterEventArgs args)
	{
		if (args.interactorObject.transform.CompareTag("Left Hand"))
			leftHand = args.interactorObject;
		else if (args.interactorObject.transform.CompareTag("Right Hand"))
			rightHand = args.interactorObject;

		base.OnSelectEntering(args);
	}

	protected override void OnSelectExiting(SelectExitEventArgs args)
	{
		base.OnSelectExiting(args);

		if (leftHand == args.interactorObject)
			leftHand = null;

		if (rightHand == args.interactorObject)
			rightHand = null;
	}
}

