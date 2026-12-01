using System.Collections;
using UnityEngine;

public class BallMove : MonoBehaviour
{
    // koska static ni voi olla vaan yks pallo scenessä
    public static Rigidbody ballbody;

    public Collider ballcollider;

    public Vector3 ballVelocity;

    public static bool ballStopped = false;

    public static Vector3 currentBallPos = Vector3.zero;

    public static bool ballStuck = false;

    public static bool playerMoved = true;

    // Estää uuden palautuksen tai pallon vaihdon siirron aikana.
    public static bool OutOfBounds = false;
    public static bool IgnoreBoundsExit = false;

    //float maxSpeed = 100f;

    private float stoppedTimer = 0f;
    public void Start()
    {
        if (ballbody == null)
        {
            currentBallPos = transform.position;
            ballStopped = false;
            ballStuck = false;
            OutOfBounds = false;
        }

        ballbody = GetComponent<Rigidbody>();

        ballcollider = GetComponent<Collider>();
    }

    public virtual void FixedUpdate()
    {
        MoveBall();
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ballbody.AddForce(new Vector3(2.5f, 0.0f, 0.0f).normalized * 1f, ForceMode.Impulse);
        }

		if (Input.GetKeyDown(KeyCode.O))
		{
			ballbody.AddForce(new Vector3(2.5f, 0.0f, 0.0f).normalized * 5f, ForceMode.Impulse);
		}

		if (Input.GetKeyDown(KeyCode.W))
        {
            ballbody.AddForce(new Vector3(1.5f, 1.0f, 0.0f).normalized * 10f, ForceMode.Impulse);
        }
        
        // Kitka
        AddFriction();
        CheckBallStop();
    }

    public void Hit(Vector3 clubVelocity)
    {
        if (OutOfBounds)
            return;

        float force = clubVelocity.magnitude;

        ballStopped = false;
        stoppedTimer = 0f;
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
                    // automove pois releasea varten, ei oo hyvä feature
                    print("pelaaja liikutettu");
                    //BallInfo.movePlayerAuto();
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

            Transform startPoint = levelObject.transform.GetChild(0);
            StartCoroutine(ResetPosition(startPoint.position + Vector3.up * 0.1f));
        }
    }

    protected void OnTriggerExit(Collider other)
    {
        if (IgnoreBoundsExit)
            return;

        if (isActiveAndEnabled && !OutOfBounds && other.CompareTag("Bounds"))
        {
            if (!MainMenu.gameStarted)
            {
                print("cant check bounds, game is off");
                return;

            }

            print("ball out of bounds");
            OutOfBounds = true;
            StartCoroutine(ReturnToLastStop());
        }
    }

    private IEnumerator ReturnToLastStop()
    {
        yield return new WaitForSeconds(1.5f);

        if (!OutOfBounds)
            yield break;

        yield return ResetPosition(currentBallPos);
    }

    public void IgnoreBoundsExitForMenuReset()
    {
        IgnoreBoundsExit = true;
        StartCoroutine(AllowBoundsExitAfterMenuReset());
    }

    private IEnumerator AllowBoundsExitAfterMenuReset()
    {
        yield return new WaitForSecondsRealtime(0.2f);
        IgnoreBoundsExit = false;
    }

    internal static IEnumerator ResetPosition(Vector3 position)
    {
        OutOfBounds = true;
        currentBallPos = position;
        ballbody.isKinematic = false;
        ballbody.freezeRotation = true;
        ballbody.linearVelocity = Vector3.zero;
        ballbody.angularVelocity = Vector3.zero;
        ballbody.position = position;
        ballbody.rotation = Quaternion.identity;
        ballStopped = false;
        ballStuck = false;
        playerMoved = false;
        yield return Hole.UnfreezeBall();
        ballbody.isKinematic = false;
        ballbody.freezeRotation = false;
        OutOfBounds = false;
    }

	public virtual void AddFriction()
    {
		ballbody.AddForce(-ballVelocity.normalized * 0.75f);

	}

    public virtual void MoveBall()
    {
		ballVelocity = ballbody.linearVelocity;

	}
}
