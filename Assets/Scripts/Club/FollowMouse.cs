using UnityEngine;

public class FollowMouse : MonoBehaviour
{
    void Update()
    {
        Vector3 pos = Input.mousePosition;
        pos.z = 4f;
        transform.position = Camera.main.ScreenToWorldPoint(pos);

    }
}
