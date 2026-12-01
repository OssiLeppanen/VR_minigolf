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

    public static bool gameRestarted = false;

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
        BallInfo.CurrentLevel = 7;

        GameObject Level_1 = GameObject.Find("Level_7");


        Vector3 StartingPoint = Level_1.transform.GetChild(0).position;
        Vector3 spawnPosition = StartingPoint + Vector3.up * 0.1f;

        BallMove.ballbody.GetComponent<BallMove>().IgnoreBoundsExitForMenuReset();
        BallMove.OutOfBounds = false;
        BallMove.ballbody.linearVelocity = Vector3.zero;
        BallMove.ballbody.angularVelocity = Vector3.zero;
        BallMove.ballbody.position = spawnPosition;
        BallMove.currentBallPos = spawnPosition;

        BallInfo.Ball.gameObject.transform.position = spawnPosition;
        BallInfo.Ball.transform.GetChild(0).position = BallInfo.Ball.gameObject.transform.position;
        BallInfo.Ball.transform.GetChild(1).position = BallInfo.Ball.gameObject.transform.position;
        BallInfo.Ball.transform.GetChild(2).position = BallInfo.Ball.gameObject.transform.position;


        BallMove.playerMoved = false;
        gameRestarted = true;
        gameStarted = true;

        BallInfo.movePlayerAuto();
    }
}
