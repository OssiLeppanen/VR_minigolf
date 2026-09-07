using UnityEngine;
using UnityEngine.InputSystem;

public class BallMove : MonoBehaviour
{
    public Rigidbody ballbody;

   static public float xforce;
   static public float yforce;
   static public float zforce;

    public Vector3 ballVelocity = new Vector3 (0,0,0);

    static public bool clubHit = true;
 
 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ballbody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        ballVelocity = ballbody.linearVelocity;
     

        if(clubHit)
        {
            ballbody.AddForce(transform.forward * ClubHit.clubForce * 1000, ForceMode.Impulse);
            clubHit = false;
        }
                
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
}
