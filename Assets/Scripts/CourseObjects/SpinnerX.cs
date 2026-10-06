using UnityEngine;

public class SpinnerX : MonoBehaviour
{
    private void Update()
    {
        transform.Rotate(50.0f * Time.deltaTime, 0f, 0f);
    }
}
