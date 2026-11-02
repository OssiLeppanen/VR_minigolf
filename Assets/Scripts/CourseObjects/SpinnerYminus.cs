using UnityEngine;

public class SpinnerYminus : MonoBehaviour
{
    private void Update()
    {
        transform.Rotate(0f, -50.0f * Time.deltaTime, 0f);
    }
}
