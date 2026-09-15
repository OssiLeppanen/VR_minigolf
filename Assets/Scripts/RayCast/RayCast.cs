using NUnit;
using Unity.Android.Gradle;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class RayCast : MonoBehaviour
{
    private LineRenderer lineRenderer;
    private Vector3 RaycastStart;
    private Vector3 RaycastEnd;

    private TrackedPoseDriver trackedPoseDriver;
    private float RaycastDistance = 10f;
    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        trackedPoseDriver = GetComponent<TrackedPoseDriver>();


    }

   
    void FixedUpdate()
    {
        RaycastStart = trackedPoseDriver.transform.position;
        RaycastEnd = RaycastStart + transform.forward * RaycastDistance;
   

        if (Physics.Raycast(RaycastStart, transform.forward, out RaycastHit hit, RaycastDistance))
        {
            RaycastEnd = hit.point;
        }


        lineRenderer.SetPosition(0, RaycastStart);
        lineRenderer.SetPosition(1, RaycastEnd);
    }

    // Raycast toimii jotenki mut vieläki seuraa ku kääntää pääätä??
    // Maassa ihme kohta mihin pallot jää
}
