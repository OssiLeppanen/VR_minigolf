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

// camera world transform: UnityEditor.TransformWorldPlacementJSON:{"position":{"x":-13.739999771118164,"y":6.570000171661377,"z":-17.198999404907228},"rotation":{"x":0.0,"y":0.7110967040061951,"z":0.0,"w":0.7030942440032959},"scale":{"x":1.0,"y":1.0,"z":1.0}}
// camera world position: Vector3(-13.7399998,6.57000017,-17.1989994)