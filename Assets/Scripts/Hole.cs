using UnityEditor;
using UnityEngine;

public class Hole : MonoBehaviour
{
    private GameObject hole;
    private ParticleSystem confetti;
    
    void Start()
    {
        hole = this.gameObject;

        confetti = hole.GetComponentInChildren<ParticleSystem>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            print("ab");
            confetti.Play();
        }
    }
}
