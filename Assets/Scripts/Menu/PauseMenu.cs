using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject m_BasicMenu;
    [SerializeField] private GameObject m_VolumeOptions;
    [SerializeField] private GameObject m_PauseMenu;
    [SerializeField] private GameObject m_MainMenus;
    [SerializeField] private GameObject m_MainCanvas;

    private GameObject Player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = GameObject.Find("Player");

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void VolumeOptions()
    {
        m_BasicMenu.SetActive(false);
        m_VolumeOptions.SetActive(true);

    }

    public void BackButton()
    {
        m_VolumeOptions.SetActive(false);
        m_BasicMenu.SetActive(true);
    }

    public void BackToMainMenu()
    {
        m_PauseMenu.SetActive(false);

        m_MainCanvas.SetActive(true);

        m_MainMenus.SetActive(true);

        BallInfo.CurrentLevel = 1;

        MainMenu.gameStarted = false;
        // pos
        Player.transform.position = new Vector3(4.85f, 8.09f, 56.39f);

    }

    public void ResetRotation()
    {
        Player.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
    }
}
