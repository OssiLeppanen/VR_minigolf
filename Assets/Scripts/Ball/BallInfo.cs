using System.Collections;
using UnityEngine;
using UnityEngine.XR;

public class BallInfo : MonoBehaviour
{

    // Pallon nykynen kenttä
    public static int CurrentLevel = 1;

    public static GameObject Ball;

    public static int CurrentHits = 0;

    private bool leftSide = true;

    private InputDevice leftHand;
    void Start()
    {
        Ball = this.gameObject;
        

    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.R))
        {
            resetBall();
        }

        if (Input.GetKeyDown(KeyCode.M))
        {
            movePlayer();
        }

        if (Input.GetKeyDown(KeyCode.N))
        {
            leftSide = !leftSide;
            movePlayer();
        }

        // Keep looking for the controller until we find it
        if (!leftHand.isValid)
        {
            //print("ei");
            leftHand = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        }

        if (leftHand.isValid)
        {
            bool xPressed;
            bool yPressed;
            bool stickPressed;

            if (leftHand.TryGetFeatureValue(CommonUsages.primaryButton, out xPressed))
            {
                if (xPressed)
                {
                    resetBall();
                }
            }
            if (leftHand.TryGetFeatureValue(CommonUsages.secondaryButton, out yPressed))
            {
                if (yPressed)
                {
                    movePlayer();
                }
            }

            // Vaihtaa pelaajan puolta tatilla
            if (leftHand.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out stickPressed))
            {
                if (stickPressed)
                {
                    leftSide = !leftSide;
                    movePlayer();
                }
            }
        }

        print("Current hits: " + CurrentHits);
    }
    IEnumerator OutOfBounds()
    {

        yield return new WaitForSeconds(3);

        BallMove.ballbody.freezeRotation = true;

        BallMove.ballbody.linearVelocity = Vector3.zero;
        BallMove.ballbody.angularVelocity = Vector3.zero;

            // Pallo menee sen päälle
        Ball.transform.position = BallMove.currentBallPos;

            // Pallo oikein päi
        Ball.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);

        StartCoroutine(Hole.UnfreezeBall());
       
    }

    IEnumerator OutOfBoundsLevelStart()
    {
        // atm kentän alkuun myöhemmin lyönnistä lähteneeseen kohtaan
        string level = "Level_" + BallInfo.CurrentLevel;

        GameObject Level = GameObject.Find(level);

        yield return new WaitForSeconds(3);

        if (Level != null)
        {

            BallMove.ballbody.freezeRotation = true;

            Transform startPoint = Level.transform.GetChild(0);

            // Pallo menee sen päälle
            Ball.transform.position =
                new Vector3(startPoint.position.x, startPoint.position.y + 0.1f, startPoint.position.z);

            // Pallo oikein päi
            Ball.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);

            StartCoroutine(Hole.UnfreezeBall());
        }
    }

    private void movePlayer()
    {

        GameObject Player = GameObject.Find("Player");

        if(leftSide)
        {
            Player.transform.position =
                new Vector3(BallMove.ballbody.position.x, BallMove.ballbody.position.y, BallMove.ballbody.position.z + 0.5f);
        }
        else
        {
            Player.transform.position =
                new Vector3(BallMove.ballbody.position.x, BallMove.ballbody.position.y, BallMove.ballbody.position.z - 0.5f);
        }



        Player.transform.rotation = Quaternion.Euler(0, 0, 0);
    }

    private void resetBall()
    {
        CurrentLevel = 1;

        string level = "Level_" + BallInfo.CurrentLevel;

        GameObject Level = GameObject.Find(level);

        if (Level != null)
        {

            BallMove.ballbody.freezeRotation = true;

            BallMove.ballbody.linearVelocity = Vector3.zero;
            BallMove.ballbody.angularVelocity = Vector3.zero;

            Transform startPoint = Level.transform.GetChild(0);

            // Pallo menee sen päälle
            Ball.transform.position =
               new Vector3(startPoint.position.x, startPoint.position.y + 0.1f, startPoint.position.z);

            // Pallo oikein päi
            Ball.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);

            StartCoroutine(Hole.UnfreezeBall());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Bounds"))
        {
            StartCoroutine(OutOfBounds());
        }
    }
}
