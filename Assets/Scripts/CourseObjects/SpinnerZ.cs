using UnityEngine;

public class SpinnerZ : MonoBehaviour
{
    private void Update()
    {
        transform.Rotate(0f, 0f, -50.0f * Time.deltaTime);
    }
}
