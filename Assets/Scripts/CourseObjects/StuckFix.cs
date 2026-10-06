using UnityEngine;

public class StuckFix : MonoBehaviour
{
    public static bool ballFixed = false;
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            if (BallMove.ballStopped && !ballFixed)
            {
                BallMove.ballStuck = true;
            }
        }
    }


}
