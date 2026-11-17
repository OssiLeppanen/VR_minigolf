using System.Collections;
using Unity.VisualScripting;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.AnimatedValues;
using UnityEngine;

public class Hole : MonoBehaviour
{
    private GameObject hole;
    private ParticleSystem confetti;

    private BallMove ballero;

    void Start()
    {
        hole = this.gameObject;

        confetti = hole.GetComponentInChildren<ParticleSystem>();

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public static IEnumerator UnfreezeBall()
    {
        yield return new WaitForSeconds(0.3f);
		BallMove.ballbody.freezeRotation = false;
        BallMove.OutOfBounds = false;
    }

    IEnumerator ChangeLevels()
    {
        // todo: lyönnit = 0

        BallInfo.CurrentLevel++;

        string level = "Level_" + BallInfo.CurrentLevel;

        GameObject nextLevel = GameObject.Find(level);

        yield return new WaitForSeconds(3);

        if (nextLevel != null)
        {
            // Lyönnit nollaa
            BallInfo.CurrentHits = 0;

            // Hakee seuraavan kentän starting pointin kunhan se on ekana
            Transform startPoint = nextLevel.transform.GetChild(0);

            // Pallo menee sen päälle
            BallInfo.Ball.transform.position = 
                new Vector3(startPoint.position.x, startPoint.position.y + 0.1f, startPoint.position.z);

            // uus tallennettu positio oob varten
            BallMove.currentBallPos = 
                new Vector3(startPoint.position.x, startPoint.position.y + 0.1f, startPoint.position.z);

            // Pallo oikein päi
            BallInfo.Ball.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);

            StartCoroutine(UnfreezeBall());
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            BallMove.ballbody.freezeRotation = true;
            confetti.Play();
            StartCoroutine(ChangeLevels());
        }
    }
}
