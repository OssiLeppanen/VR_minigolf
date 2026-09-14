using UnityEngine;

public class BallMove : MonoBehaviour
{
    private Rigidbody ballbody;

    private Rigidbody clubFace;
    public Vector3 ballVelocity;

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

        Debug.Log("Club force: " + force);
        Debug.Log("Club velocity: " + clubVelocity.normalized);
        print(force);
    }
}
