using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject PlayGames;
    [SerializeField] private GameObject Optioons;
    [SerializeField] private GameObject ExitGames;

    [SerializeField] private GameObject Canvas;


    private GameObject Player;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = GameObject.Find("XR Origin (VR)");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayGame()
    {
        Loadlevel1();
        Canvas.SetActive(false);
    }

    public void Options()
    {

    }

    public void ExitGame()
    {
        Application.Quit();
    }

    private void Loadlevel1()
    {
        Player.transform.position = new Vector3(-14, 6, -17);
        Player.transform.rotation = Quaternion.Euler(0, 0, 0);
    }
}
