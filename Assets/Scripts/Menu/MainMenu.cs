using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject PlayGames;
    [SerializeField] private GameObject Optioons;
    [SerializeField] private GameObject ExitGames;

    [SerializeField] private GameObject Canvas;
    [SerializeField] private GameObject m_TutorialCanvas;


    private GameObject Player;

    private GameObject Sea;
    private bool seaOn;
    private GameObject menu_Main;
    private GameObject menu_Options;

    public static bool gameStarted = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = GameObject.Find("Player");
        menu_Main = GameObject.Find("MainMenu");
        menu_Options = GameObject.Find("Options");

        
        Sea = GameObject.Find("Water Surface");

        menu_Options.SetActive(false);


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
        menu_Main.SetActive(false);
        menu_Options.SetActive(true);
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    public void SeaOnOff()
    {
        seaOn = !seaOn;

        Sea.SetActive(seaOn);
    }

    public void BackToMainMenu()
    {
        menu_Options.SetActive(false);
        menu_Main.SetActive(true);
    }

    public void StartTutorial()
    {
        Loadlevel1();
        m_TutorialCanvas.gameObject.SetActive(true);
        TutorialInfo.TutorialOn = true;
    }

    private void Loadlevel1()
    {
        gameStarted = true;
        BallMove.ballStopped = false;
        BallMove.playerMoved = false;
        BallInfo.CurrentLevel = 1;
    }
}
