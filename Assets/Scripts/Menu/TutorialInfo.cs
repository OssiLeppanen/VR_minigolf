using UnityEngine;

public class TutorialInfo : MonoBehaviour
{
    private GameObject Player;
    void Start()
    {
        Player = GameObject.Find("Player");
    }

    void Update()
    {
        this.transform.position = 
            new Vector3(Player.transform.position.x, Player.transform.position.y + 0.8f, Player.transform.position.z + 6.7f);
    }
}
