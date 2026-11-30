using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TutorialInfo : MonoBehaviour
{
    [SerializeField] private GameObject m_NextButton;

    [SerializeField] private GameObject m_Canvas;

    [SerializeField] private TMP_Text m_infotext;

    [SerializeField] private GameObject m_Arrow1;
    [SerializeField] private GameObject m_Arrow2;


    private RectTransform arrow1;
    private RectTransform arrow2;

    public static bool TutorialOn = false;

    private int m_tutorialPart = 0;

    private GameObject Player;
    void Start()
    {
        Player = GameObject.Find("Main Camera");
    }

    void ClubControls()
    {
        arrow1 = m_Arrow1.GetComponent<RectTransform>();

        arrow1.anchoredPosition =
            new Vector2(7.3f, 3.8f);

        arrow1.localRotation = Quaternion.Euler(0, 0, 72.252f);

        m_infotext.text = "A to reset club to ball";

        TMP_Text buttonText = m_NextButton.GetComponentInChildren<TMP_Text>();

        buttonText.text = "Next";

        m_Arrow2.gameObject.SetActive(false);
    }

    void GrabControls()
    {
        m_Arrow2.gameObject.SetActive(true);

        arrow1 = m_Arrow1.GetComponent<RectTransform>();
        arrow2 = m_Arrow2.GetComponent<RectTransform>();

        arrow1.anchoredPosition =
            new Vector2(4.1f, -5.0f);

        arrow1.localRotation = Quaternion.Euler(0, 0, 68.028f);

        arrow2.anchoredPosition =
            new Vector2(-6.4f, -6.0f);

        arrow2.localRotation = Quaternion.Euler(0, 0, 107.075f);

        m_infotext.text = "Grab once to hold club";
    }

    void MoveOneControls()
    {
        arrow1 = m_Arrow1.GetComponent<RectTransform>();

        arrow1.anchoredPosition =
            new Vector2(-5.300005f, 36.70001f);

        arrow1.localRotation = Quaternion.Euler(-5.141f, -15.007f, -108.628f);

        m_Arrow2.gameObject.SetActive(false);

        m_infotext.text = "Y to move player to ball";

        TMP_Text buttonText = m_NextButton.GetComponentInChildren<TMP_Text>();
    }


    void MoveControls()
    {

        arrow1 = m_Arrow1.GetComponent<RectTransform>();
        arrow2 = m_Arrow2.GetComponent<RectTransform>();

        arrow1.anchoredPosition =
            new Vector2(-1.3f, 31.7f);

        arrow1.localRotation = Quaternion.Euler(0, 0, -35.848f);


        m_infotext.text = "B to change sides";
    }

    void BallchangeControls()
    {

        arrow1 = m_Arrow1.GetComponent<RectTransform>();
        arrow2 = m_Arrow2.GetComponent<RectTransform>();

        arrow1.anchoredPosition =
            new Vector2(-10.9f, 36.6f);

        arrow1.localRotation = Quaternion.Euler(-5.141f, -15.007f, -108.628f);

        m_infotext.text = "Press left stick to change ball";
    }

    void PauseControls()
    {
        arrow1 = m_Arrow1.GetComponent<RectTransform>();

        arrow1.anchoredPosition =
            new Vector2(23.5f, 35.0f);

        arrow1.localRotation = Quaternion.Euler(-5.141f, -15.007f, -108.628f);

        m_infotext.text = "Press right stick for pause menu";

        TMP_Text buttonText = m_NextButton.GetComponentInChildren<TMP_Text>();

        buttonText.text = "Got it!";
    }

    public void NextButton()
    {
        m_tutorialPart++;

        switch (m_tutorialPart)
        {
            case 1:
                GrabControls();
                break;
            case 2:
                MoveOneControls();
                break;
            case 3:
                MoveControls();
                break;
            case 4:
                BallchangeControls();
                break;
            case 5:
                PauseControls();
                break;
            case 6:
                m_tutorialPart = 0;
                m_Canvas.SetActive(false);
                break;
        }
    }

    void Update()
    {
		Player = GameObject.Find("Main Camera");

        if (TutorialOn)
        {
            TutorialOn = false;
            m_tutorialPart = 0;
            ClubControls();
        }
    }
}
