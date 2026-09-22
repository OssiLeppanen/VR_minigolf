using UnityEngine;

public class BallMove : MonoBehaviour
{
    public static Rigidbody ballbody;

    public Vector3 ballVelocity;


    //float maxSpeed = 100f;

    void Start()
    {
        ballbody = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        ballVelocity = ballbody.linearVelocity;

        //if (Input.GetKeyDown(KeyCode.W))
        //{
        //    ballbody.AddForce(transform.forward * 2f, ForceMode.Impulse);


        //}
        //if (Input.GetKeyDown(KeyCode.S))
        //{
        //    ballbody.AddForce(-transform.forward * 2f, ForceMode.Impulse);


        //}



    }

    public void Hit(Vector3 clubVelocity)
    {
        float force = clubVelocity.magnitude;

        ballbody.AddForce(clubVelocity.normalized * force * 10f, ForceMode.Impulse);
        //Time.timeScale = 0f;
        print(clubVelocity.normalized);
    }

    public void Bounce(Vector3 direction, float speed)
    {

        ballbody.linearVelocity = direction * speed;
    }

   
}
