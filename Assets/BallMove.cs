using UnityEngine;
using UnityEngine.InputSystem;

public class BallMove : MonoBehaviour
{
    public Rigidbody ballbody;

   static public float xforce;
   static public float yforce;
   static public float zforce;
    public Vector3 clubForce;

    public Vector3 ballVelocity = new Vector3 (0,0,0);

    static bool clubHit = true;
 
 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ballbody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        ballVelocity = ballbody.linearVelocity;
        clubForce = new Vector3(xforce, yforce, zforce);

        if(clubHit)
        {

        }
   

        if (Input.GetKey(KeyCode.Space))
        {
            ballbody.AddForce(clubForce, ForceMode.Force);


        }
        if (Input.GetKeyDown(KeyCode.W))
        {
            ballbody.AddForce(new Vector3(0,0,60), ForceMode.Impulse);


        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            ballbody.AddForce(new Vector3(0, 0, -60), ForceMode.Impulse);


        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            ballbody.AddForce(new Vector3(-60, 0, 0), ForceMode.Impulse);


        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            ballbody.AddForce(new Vector3(60, 0, 0), ForceMode.Impulse);


        }
    }
}
