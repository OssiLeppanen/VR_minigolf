using UnityEngine;

public class WallBounce : MonoBehaviour
{
    private Collider WallCollider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        WallCollider = GetComponent<BoxCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        BallMove ball = collision.gameObject.GetComponent<BallMove>();

        if (ball != null)
        {
            Debug.Log("Seinä");


            float speed = ball.ballVelocity.magnitude;
            Vector3 direction = Vector3.Reflect(ball.ballVelocity.normalized, collision.GetContact(0).normal);

            // Hit the ball
            ball.Bounce(direction,speed);
            Debug.Log(direction);

        }
    }
}
