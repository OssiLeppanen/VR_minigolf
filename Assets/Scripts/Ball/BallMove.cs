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

        if (Input.GetKeyDown(KeyCode.W))
        {
            ballbody.AddForce(transform.forward * 8f, ForceMode.Impulse);
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            ballbody.AddForce(-transform.forward * 8f, ForceMode.Impulse);
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            ballbody.AddForce(-transform.right * 8f, ForceMode.Impulse);
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            ballbody.AddForce(transform.right * 8f, ForceMode.Impulse);
        }
    }

    public void Hit(Vector3 clubVelocity)
    {
        float force = clubVelocity.magnitude;

        ballbody.AddForce(clubVelocity.normalized * force * 1f, ForceMode.Impulse);

        Debug.Log("Club force: " + force);
    }
}
