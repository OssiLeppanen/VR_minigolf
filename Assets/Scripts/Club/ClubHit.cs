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
        clubBody.MovePosition(transform.parent.position * Time.fixedDeltaTime);
        currentVelocity = (clubBody.position - previousPosition) / Time.fixedDeltaTime;
        previousPosition = clubBody.position;
    }

    private void OnCollisionEnter(Collision collision)
    {
        //Debug.Log("MOI3");

        BallMove ball = collision.gameObject.GetComponent<BallMove>();


        if (ball != null)
        {
            //Debug.Log("MOI");

            // Hit the ball
            ball.Hit(currentVelocity);



        }
    }
}
