using UnityEngine;

public class DeleteSpinner : MonoBehaviour
{
    [SerializeField] private GameObject spinner;
    [SerializeField] private GameObject catlaugh;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            if (spinner == null)
                return;


            catlaugh.SetActive(true);
            spinner.SetActive(false);
        }
    }
}
