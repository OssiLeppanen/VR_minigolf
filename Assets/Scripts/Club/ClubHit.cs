using UnityEngine;

public class ClubHit : MonoBehaviour
{
    private Vector3 previousPosition;
    private Vector3 currentVelocity;

    [SerializeField] private Collider clubCollider;
    private Rigidbody clubBody;


    void Start()
    {
        Debug.Log("Start");
        previousPosition = transform.position;
        clubBody = GetComponentInParent<Rigidbody>();
    }

    void FixedUpdate()
    { 
        //clubBody.MovePosition(transform.parent.position);
        currentVelocity = (clubBody.position - previousPosition) / Time.fixedDeltaTime;
        previousPosition = clubBody.position;
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("MOI3");

        BallMove ball = collision.gameObject.GetComponent<BallMove>();
       

        if (ball != null)
        {
            Debug.Log("MOI");

            // Hit the ball
            ball.Hit(currentVelocity);

            // Get the ball collider
            Collider ballCollider = collision.collider;

            // Ignore collision for 2 seconds
            Physics.IgnoreCollision(clubCollider, ballCollider, true);

            // Turn collision back on after 2 seconds
            Invoke(nameof(EnableCollision), 2f);

            // Store which ball we ignored
            ignoredBallCollider = ballCollider;
        }
    }

    private Collider ignoredBallCollider;

    private void EnableCollision()
    {
        if (ignoredBallCollider != null)
        {
            Physics.IgnoreCollision(clubCollider, ignoredBallCollider, false);
            ignoredBallCollider = null;
        }
    }
}
