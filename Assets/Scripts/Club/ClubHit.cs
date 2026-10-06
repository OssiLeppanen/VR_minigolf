using Unity.VisualScripting;
using UnityEngine;
using System.Collections;

// vaiha grabi trigger viaks projekti asetus
public class ClubHit : MonoBehaviour
{
    private Vector3 previousPosition;
    private Vector3 currentVelocity;
    Ray ray;
    [SerializeField] private Collider clubCollider;
    private Rigidbody clubBody;

    void Start()
    {
        Debug.Log("Start");
        previousPosition = transform.position;
        clubBody = GetComponentInParent<Rigidbody>();
        //ray = new Ray(clubBody.position, -transform.forward * 10f);
    }

    void FixedUpdate()
    {
        //clubBody.MovePosition(transform.parent.position * Time.fixedDeltaTime);
        currentVelocity = (clubBody.position - previousPosition) / Time.fixedDeltaTime;
        previousPosition = clubBody.position;



        ////Debug.DrawLine(clubBody.transform.position, -clubBody.transform.forward * 10);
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



            StartCoroutine(waiter());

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



// oikee käsi ylhäällä:
// x= 0.033 y = 1.727 z = -0.057
// x = 129.208 y = 166.083 z = -33.937
