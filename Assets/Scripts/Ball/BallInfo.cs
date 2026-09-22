using UnityEngine;

public class BallInfo : MonoBehaviour
{

    // Pallon nykynen kenttä
    public static int CurrentLevel = 1;

    public static GameObject Ball;
    void Start()
    {
        Ball = this.gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
