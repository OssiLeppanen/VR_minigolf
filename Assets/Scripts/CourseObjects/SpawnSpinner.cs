using UnityEngine;

public class SpawnSpinner : MonoBehaviour
{

    [SerializeField] private GameObject spinner;
    [SerializeField] private GameObject catlaugh;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            if (spinner == null)
                return;

            catlaugh.SetActive(false);
            spinner.SetActive(true);
        }
    }
}
