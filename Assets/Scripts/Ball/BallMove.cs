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
        
    }

    public void Hit(Vector3 clubVelocity)
    {
        float force = clubVelocity.magnitude;

        ballbody.AddForce(clubVelocity.normalized * force * 10f, ForceMode.Impulse);

        //Debug.Log("Club force: " + force);
        //Debug.Log("Club velocity: " + clubVelocity.normalized);
    }

    public void Bounce(Vector3 direction, float speed)
    {

        ballbody.linearVelocity = direction * speed;
    }

   
}
