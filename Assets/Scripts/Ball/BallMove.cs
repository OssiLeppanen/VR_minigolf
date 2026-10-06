using UnityEngine;

public class BallMove : MonoBehaviour
{
    public static Rigidbody ballbody;

    public Vector3 ballVelocity;

    public static bool ballStopped = false;

    public static Vector3 currentBallPos = Vector3.zero;

    public static bool ballStuck = false;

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
            ballbody.AddForce(new Vector3(1.5f, 0.0f, 0.0f).normalized * 1f, ForceMode.Impulse);
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            ballbody.AddForce(new Vector3(1.5f, 1.0f, 1.0f).normalized * 10f, ForceMode.Impulse);
        }

        // Kitka
        ballbody.AddForce(-ballVelocity.normalized * 0.75f);

        CheckBallStop();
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

                // pois jumista
                if (ballStuck)
                {
                    ballStuck = false;

                    string level = "Level_" + BallInfo.CurrentLevel;

                    GameObject Level = GameObject.Find(level);

                    if (Level != null)
                    {

                        ballbody.freezeRotation = true;

                        ballbody.linearVelocity = Vector3.zero;
                        ballbody.angularVelocity = Vector3.zero;

                        Transform startPoint = Level.transform.GetChild(0);

                        BallInfo.Ball.transform.position =
                           new Vector3(startPoint.position.x, startPoint.position.y + 0.1f, startPoint.position.z);

                        StuckFix.ballFixed = true;

                        BallInfo.Ball.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);

                        StartCoroutine(Hole.UnfreezeBall());
                    }
                }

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
