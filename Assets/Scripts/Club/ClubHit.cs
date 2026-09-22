using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using System.Runtime.CompilerServices;

public class ClubHit : MonoBehaviour
{
    private Vector3 previousPosition;
    private Vector3 currentVelocity;
    Ray ray;
    [SerializeField] private Collider clubCollider;
    private Rigidbody clubBody;
    private Rigidbody clubHeadBody;


    void Start()
    {
        Debug.Log("Start");
        previousPosition = transform.position;
        clubBody = GetComponentInParent<Rigidbody>();
        ray = new Ray(clubBody.position, -transform.forward * 10f);
        clubHeadBody = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        clubBody.MovePosition(transform.parent.position * Time.fixedDeltaTime);
        currentVelocity = (clubBody.position - previousPosition) / Time.fixedDeltaTime;
        previousPosition = clubBody.position;

        RaycastHit hit;
        // Sweep 10 units forward along transform.forward
        if (clubHeadBody.SweepTest(-transform.forward, out hit, 1f))
        {
            Debug.Log("Hit: " + hit.collider.name + " at distance: " + hit.distance);
            if (hit.collider.GetComponent<SphereCollider>())
            {
                Debug.Log("Hit balls");
            }

        } // ei jostai syystä toimi?

        //if (Physics.Raycast(clubBody.transform.position, -clubBody.transform.forward * 10, out RaycastHit hit2, 10f))
        //{
        //    Debug.Log("Hit: " + hit2.collider.name + " at distance: " + hit2.distance);

        //    if (hit2.collider.GetComponent<SphereCollider>())
        //    {
        //        BallMove ball = hit2.rigidbody.GetComponent<BallMove>();
        //        ball.Hit(currentVelocity);
        //    }
       /* }*/ // Toimii mut silti ehkä kiinni transform


        //Debug.DrawLine(clubBody.transform.position, -clubBody.transform.forward * 10);
        //Debug.DrawRay(clubBody.transform.position, -clubBody.transform.forward * 10);

    }

    private void OnCollisionEnter(Collision collision)
    {
        //Debug.Log("MOI3");

        BallMove ball = collision.gameObject.GetComponent<BallMove>();


        if (ball != null)
        {

            // Hit the ball
            ball.Hit(currentVelocity);



            //StartCoroutine(waiter());

        }



    }

    IEnumerator waiter()
    {

        clubBody.detectCollisions = false;

        //Wait for 2 seconds
        yield return new WaitForSeconds(2);

        clubBody.detectCollisions = true;


    }


}




