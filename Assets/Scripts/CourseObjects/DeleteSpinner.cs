using UnityEngine;

public class DeleteSpinner : MonoBehaviour
{
    [SerializeField] private GameObject spinner;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            if (spinner == null)
                return;

            spinner.SetActive(false);
        }
    }
}
