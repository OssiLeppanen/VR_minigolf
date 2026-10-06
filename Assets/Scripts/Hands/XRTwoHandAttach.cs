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

	bool LeftHandOn = false;
	bool RightHandOn = false;

	protected override void OnSelectEntering(SelectEnterEventArgs args)
	{

		print(args.interactorObject.transform.name);
	
		if (args.interactorObject.transform.CompareTag("Left Hand"))
		{
			if (!LeftHandOn)
			{
				attachTransform = leftHandAttachTransform;
				LeftHandOn = true;
			}
			if(LeftHandOn && !RightHandOn)
			{
				attachTransform = leftHandAttachTransform;
				LeftHandOn = false;
			}
			if (LeftHandOn && RightHandOn)
			{
				attachTransform = leftHandLowerAttachTransform;
				LeftHandOn = false;
				RightHandOn = false;
			}
		}
		if (args.interactorObject.transform.CompareTag("Right Hand"))
		{

			if (!RightHandOn)
			{
				attachTransform = rightHandAttachTransform;
				RightHandOn = true;
			}
			if (RightHandOn && !LeftHandOn)
			{
				attachTransform = rightHandAttachTransform;
				RightHandOn = false;
			}
			if (RightHandOn && LeftHandOn)
			{
				attachTransform = rightHandLowerAttachTransform;
				LeftHandOn = false;
				RightHandOn = false;
			}
		}

		base.OnSelectEntering(args);
		}
	}
