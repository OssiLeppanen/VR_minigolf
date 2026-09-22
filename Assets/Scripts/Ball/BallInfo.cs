using System.Collections;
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

    void Update()
    {
        
    }

    IEnumerator OutOfBounds()
    {
        // atm kentän alkuun myöhemmin lyönnistä lähteneeseen kohtaan
        string level = "Level_" + BallInfo.CurrentLevel;

        GameObject Level = GameObject.Find(level);

        yield return new WaitForSeconds(3);

        if (Level != null)
        {

            BallMove.ballbody.freezeRotation = true;

            Transform startPoint = Level.transform.GetChild(0);

            // Pallo menee sen päälle
            Ball.transform.position =
                new Vector3(startPoint.position.x, startPoint.position.y + 0.1f, startPoint.position.z);

            // Pallo oikein päi
            Ball.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);

            StartCoroutine(Hole.UnfreezeBall());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Bounds"))
        {
            StartCoroutine(OutOfBounds());
        }
    }
}
