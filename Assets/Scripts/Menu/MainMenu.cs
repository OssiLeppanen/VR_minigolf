using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject PlayGames;
    [SerializeField] private GameObject Optioons;
	[SerializeField] private GameObject MainMenus;
	[SerializeField] private GameObject ExitGames;
    [SerializeField] private GameObject Canvas;
    [SerializeField] private GameObject m_TutorialCanvas;
    [SerializeField] private GameObject Volumemenu;


    private GameObject Player;

    private GameObject Sea;
    private bool seaOn;
    public static bool gameStarted = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = GameObject.Find("Player");
		Sea = GameObject.Find("Water Surface");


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

        MainMenus.SetActive(false);
		Optioons.SetActive(true);
    }

    public void VolumeMenu()
    {
		Optioons.SetActive(false);
        Volumemenu.SetActive(true);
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
		Optioons.SetActive(false);
		MainMenus.SetActive(true);
    }

    public void BackToSettingsMenu()
    {
		Volumemenu.SetActive(false);
		Optioons.SetActive(true);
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
        BallMove.playerMoved = false;
        BallInfo.CurrentLevel = 1;
        BallInfo.movePlayerAuto();
    }
}
