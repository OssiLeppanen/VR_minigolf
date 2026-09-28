using System.Collections;
using UnityEngine;
using UnityEngine.XR;

public class BallInfo : MonoBehaviour
{

    // Pallon nykynen kenttä
    public static int CurrentLevel = 1;

    public static GameObject Ball;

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

            if (leftHand.TryGetFeatureValue(CommonUsages.primaryButton, out xPressed))
            {
                if (xPressed)
                {
                    //Debug.Log("X button pressed!");
                    resetBall();
                }
            }
            if (leftHand.TryGetFeatureValue(CommonUsages.secondaryButton, out yPressed))
            {
                if (yPressed)
                {
                    //Debug.Log("X button pressed!");
                    Time.timeScale = 1.0f;
                }
            }
        }
    }
    IEnumerator OutOfBounds()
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

    private void resetBall()
    {
        CurrentLevel = 1;

        // atm kentän alkuun myöhemmin lyönnistä lähteneeseen kohtaan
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
               new Vector3(startPoint.position.x, startPoint.position.y + 0.1f, startPoint.position.z + 1.0f);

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
