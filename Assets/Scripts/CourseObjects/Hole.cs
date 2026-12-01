using JetBrains.Annotations;
using System.Collections;
using UnityEngine;

public class Hole : MonoBehaviour
{
    private GameObject hole;
    private ParticleSystem confetti;
    [SerializeField] private AudioClip[] audioClips;
    private bool completed;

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
        int nextLevelNumber = BallInfo.CurrentLevel + 1;

        if (nextLevelNumber > 10)
            nextLevelNumber = 1;

        string level = "Level_" + nextLevelNumber;
        GameObject nextLevel = GameObject.Find(level);
        if (nextLevel == null)
            yield break;

        BallMove.OutOfBounds = true;
        BallMove.ballbody.freezeRotation = true;
        yield return new WaitForSeconds(3);

        BallInfo.CurrentLevel = nextLevelNumber;
        BallInfo.CurrentHits = 0;
        Transform startPoint = nextLevel.transform.GetChild(0);
        yield return BallMove.ResetPosition(startPoint.position + Vector3.up * 0.1f);
        BallInfo.movePlayerAuto();
    }

    private void OnTriggerEnter(Collider other)
    {

        if (!BallMove.OutOfBounds && other.CompareTag("Ball"))
        {

            if (confetti != null)
                confetti.Play();
            SoundFXManager.Instance.PlayRandomSoundFXClip(audioClips, transform, 0.2f);
                StartCoroutine(ChangeLevels());
            }
    }
}
