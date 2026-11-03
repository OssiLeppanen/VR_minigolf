using UnityEngine;

public class BallMove : MonoBehaviour
{
    public static Rigidbody ballbody;

    public Vector3 ballVelocity;

    public static bool ballStopped = false;

    public static Vector3 currentBallPos = Vector3.zero;

    public static bool ballStuck = false;

    public static bool playerMoved = true;

    public static bool OutOfBounds = false;

    //float maxSpeed = 100f;

    private float stoppedTimer = 0f;
    void Start()
    {
        ballbody = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        ballVelocity = ballbody.linearVelocity;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            ballbody.AddForce(new Vector3(2.5f, 0.0f, 0.0f).normalized * 10f, ForceMode.Impulse);
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            ballbody.AddForce(new Vector3(1.5f, 1.0f, 0.3f).normalized * 10f, ForceMode.Impulse);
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
        if (ballbody == null || OutOfBounds)
            return;

        if (ballVelocity.magnitude < 0.15f)
        {
            stoppedTimer += Time.deltaTime;

            if (!ballStopped && stoppedTimer >= 1f)
            {
                ballbody.freezeRotation = true;
                ballbody.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                ballStopped = true;

                if (!playerMoved && MainMenu.gameStarted)
                {
                    print("pelaaja liikutettu");
                    BallInfo.movePlayerAuto();
                    playerMoved = true;
                }

                currentBallPos = ballbody.position;
            }
        }

        else
        {
                stoppedTimer = 0f;

                ballbody.freezeRotation = false;
                ballStopped = false;
                playerMoved = false;
                StuckFix.ballFixed = false;
        }
            
            // Pallon jumiinjäämisen tarkastus
            if (ballStopped && ballStuck && !StuckFix.ballFixed)
            {
                string level = "Level_" + BallInfo.CurrentLevel;
                GameObject levelObject = GameObject.Find(level);

                if (levelObject == null)
                    return;

                ballStuck = false;
                StuckFix.ballFixed = true;

                ballbody.linearVelocity = Vector3.zero;
                ballbody.angularVelocity = Vector3.zero;
                ballbody.freezeRotation = true;

                Transform startPoint = levelObject.transform.GetChild(0);

                BallInfo.Ball.transform.position = new Vector3(
                    startPoint.position.x,
                    startPoint.position.y + 0.1f,
                    startPoint.position.z
                );

                BallInfo.Ball.transform.rotation = Quaternion.identity;

                StartCoroutine(Hole.UnfreezeBall());
            }
        
    }

}
