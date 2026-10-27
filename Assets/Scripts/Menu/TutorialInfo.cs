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

        m_infotext.text = "A to reset club";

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

    void MoveControls()
    {

        arrow1 = m_Arrow1.GetComponent<RectTransform>();
        arrow2 = m_Arrow2.GetComponent<RectTransform>();

        arrow1.anchoredPosition =
            new Vector2(-1.3f, 31.7f);

        arrow1.localRotation = Quaternion.Euler(0, 0, -35.848f);

        m_Arrow2.gameObject.SetActive(false);

        m_infotext.text = "B to change sides";
    }

    void PauseControls()
    {
        arrow1 = m_Arrow1.GetComponent<RectTransform>();

        arrow1.anchoredPosition =
            new Vector2(-5.300005f, 36.70001f);

        arrow1.localRotation = Quaternion.Euler(-5.141f, -15.007f, -108.628f);

        m_infotext.text = "Y to move player to ball";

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
                MoveControls();
                break;
            case 3:
                PauseControls();
                break;
            case 4:
                m_tutorialPart = 0;
                m_Canvas.SetActive(false);
                break;
        }
    }

    void Update()
    {
		Player = GameObject.Find("Main Camera");

		transform.position = Player.transform.position
                       + Player.transform.forward * 6.7f
                       + Vector3.up * 1.6f;

        transform.rotation = Quaternion.LookRotation(Player.transform.forward);

        if (TutorialOn)
        {
            TutorialOn = false;
            m_tutorialPart = 0;
            ClubControls();
        }
    }
}
