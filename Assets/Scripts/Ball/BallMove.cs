using UnityEngine;

public class BallMove : MonoBehaviour
{
    public static Rigidbody ballbody;

    public Vector3 ballVelocity;

    public static bool ballStopped = false;

    public static Vector3 currentBallPos = Vector3.zero;


    //float maxSpeed = 100f;

    void Start()
    {
        ballbody = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        ballVelocity = ballbody.linearVelocity;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            ballbody.AddForce(new Vector3(1.5f, 0.0f, 0.0f).normalized * 10f, ForceMode.Impulse);
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            ballbody.AddForce(new Vector3(1.5f, 1.0f, 1.0f).normalized * 10f, ForceMode.Impulse);
        }

        // Kitka
        ballbody.AddForce(-ballVelocity.normalized * 0.75f);

        CheckBallStop();

        print(currentBallPos);
    }

    public void Hit(Vector3 clubVelocity)
    {
        float force = clubVelocity.magnitude;

        ballbody.AddForce(clubVelocity.normalized * force * 10f, ForceMode.Impulse);
        //Time.timeScale = 0f;
        print(clubVelocity.normalized);

        BallInfo.CurrentHits++;
    }

    public void Bounce(Vector3 direction, float speed)
    {

        ballbody.linearVelocity = direction * speed;
    }

    private void CheckBallStop()
    {
        if (ballbody != null)
        {
            if (ballVelocity.magnitude < 0.15f)
            {
                ballbody.freezeRotation = true;
                ballStopped = true;

                currentBallPos = ballbody.position;
            }
            else
            {
                ballbody.freezeRotation = false;
                ballStopped = false;
            }
        }
    }
}
