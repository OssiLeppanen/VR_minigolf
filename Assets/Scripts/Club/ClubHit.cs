using Unity.VisualScripting;
using UnityEngine;

public class ClubHit : MonoBehaviour
{
    private GameObject ballo;
    private Vector3 previousPosition;
    private Vector3 currentVelocity;

    public static float clubForce;

    float cooldown;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        previousPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        // Calculate velocity vector: change in position divided by change in time
        currentVelocity = (transform.position - previousPosition) / Time.deltaTime;

        // Save current position for the next frame
        previousPosition = transform.position;

      
    }

    // Tarkistetaan pistimen osumat (other antaa tiedot mihin törmätty)
    private void OnTriggerEnter(Collider other)
    {

        // jos löytyy suckable componentti niin edetää
        if (other.GetComponent<BallMove>() != null)
        {
            print("MOI");
            clubForce = currentVelocity.magnitude;
            BallMove.clubHit = true;
            print(clubForce);


        }
    }
}
