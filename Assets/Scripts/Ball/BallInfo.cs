using System.Collections;
using Unity.VisualScripting;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.XR;
using static UnityEditor.Experimental.GraphView.GraphView;

public class BallInfo : MonoBehaviour
{

    // Pallon nykynen kenttä
    public static int CurrentLevel = 1;

    private int currentBall;

    public static GameObject Ball;

    public static int CurrentHits = 0;

    public static bool leftSide = true;

    private InputDevice leftHand;

    private InputDevice rightHand;

    private bool xPressedLast = false;
    private bool yPressedLast = false;
    private bool aPressedLast = false;
    private bool bPressedLast = false;
    private bool leftStickPressedLast = false;

    private Vector2 TattiLiike;

	public static bool  rightGripPressedLast= false;
	public static bool  leftGripPressedLast = false;
    public static bool IsrightgripPressed = false;
	public static bool IsleftgripPressed = false;


	public static XROrigin xrOrigin;

    private static float clubTimer = 0.0f;

    void Start()
    {
        Ball = this.gameObject;
        

        xrOrigin = FindAnyObjectByType<XROrigin>();

        if (xrOrigin == null)
        {
            print("jari");
        }

    }

    void FixedUpdate()
    {
        clubTimer += Time.deltaTime;
		// Mailan ajastin jos vaihtaa paikkaa
		if (clubTimer > 1.0f)
        {
            EnableClubCollider();
        }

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

        if (Input.GetKeyDown(KeyCode.C))
        {
            getClub();
        }

        if (Input.GetKeyDown(KeyCode.K))
        {
            CurrentLevel++;
        }



        if (!leftHand.isValid)
        {
            leftHand = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        }

        if (!rightHand.isValid)
        {
            rightHand = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        }

        if (leftHand.isValid)
        {
            bool xPressed;
            bool yPressed;
            bool stickPressed;
            bool gripPressed;

			// pallo resetti
			if (leftHand.TryGetFeatureValue(CommonUsages.primaryButton, out xPressed))
            {
                if (xPressed && !xPressedLast)
                {
                    //resetBall();
                }

                xPressedLast = xPressed;
            }
            
            // pelaaja pallolle
            if (leftHand.TryGetFeatureValue(CommonUsages.secondaryButton, out yPressed))
            {
                if (yPressed && !yPressedLast)
                {
                    movePlayer();
                }

                yPressedLast = yPressed;
            }

            if (leftHand.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out stickPressed))
            {
                if (stickPressed && !leftStickPressedLast)
                {
                    SwapBalls();
                    
                }
                leftStickPressedLast = stickPressed;
            }

			if (leftHand.TryGetFeatureValue(CommonUsages.gripButton, out gripPressed))

			{

				if (gripPressed && !leftGripPressedLast)
				{

                  IsleftgripPressed = !IsleftgripPressed;

				}

				leftGripPressedLast = gripPressed;
			}
		}

        // oikee käsi
        if (rightHand.isValid)
        {
            bool aPressed;
            bool bPressed;
			bool gripPressed;


			// Maila
			if (rightHand.TryGetFeatureValue(CommonUsages.primaryButton, out aPressed))
            {
                if (aPressed && !aPressedLast)
                {
                    getClub();
                }

                aPressedLast = aPressed;
            }

            // puolen vaihto
            if (rightHand.TryGetFeatureValue(CommonUsages.secondaryButton, out bPressed))
            {
                if (bPressed && !bPressedLast)
                {
                    leftSide = !leftSide;
                    movePlayer();
                }

                bPressedLast = bPressed;
            }
		
            if(rightHand.TryGetFeatureValue(CommonUsages.gripButton, out gripPressed))
            {
				if (gripPressed && !rightGripPressedLast)
				{
					IsrightgripPressed = !IsrightgripPressed;
				}

				rightGripPressedLast = gripPressed;
			}
            // korkeus
			if (rightHand.TryGetFeatureValue(CommonUsages.primary2DAxis, out TattiLiike))
			{
                if (TattiLiike.y > 0.5)
				{
					Fly(TattiLiike);
				}
				else if (TattiLiike.y < -0.5)
				{
					Fly(TattiLiike);
				}
				if (TattiLiike.x > 0.8)
				{
                    Turn(TattiLiike);
				}
                else if (TattiLiike.x < -0.8)
                {
					Turn(TattiLiike);
				}

			}
		}

        //print("Current hits: " + CurrentHits);

    }
    IEnumerator OutOfBounds()
    {
        yield return new WaitForSeconds(1.5f);

        BallMove.ballbody.freezeRotation = true;

        BallMove.ballbody.linearVelocity = Vector3.zero;
        BallMove.ballbody.angularVelocity = Vector3.zero;

            // Pallo menee sen päälle
        Ball.transform.position = BallMove.currentBallPos;

            // Pallo oikein päi
        Ball.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);

		StartCoroutine(Hole.UnfreezeBall());
       
    }

    private void movePlayer()
    {
        GameObject Player = GameObject.Find("Player");


        Player.transform.rotation = BallMove.ballbody.transform.rotation;

        DisableClubCollider();

        if (leftSide)
        {
            // xrOrigin.CameraYOffset
            Vector3 targetPos =
                new Vector3(BallMove.ballbody.position.x, BallMove.ballbody.position.y + 2.3f, BallMove.ballbody.position.z + 0.5f);

            xrOrigin.MoveCameraToWorldLocation(targetPos);
        }
        else
        {
            Vector3 targetPos =
                new Vector3(BallMove.ballbody.position.x, BallMove.ballbody.position.y + 2.3f, BallMove.ballbody.position.z - 0.5f);

            xrOrigin.MoveCameraToWorldLocation(targetPos);
        }
        
    }

    public static void movePlayerAuto()
    {
        GameObject Player = GameObject.Find("Player");

        Player.transform.rotation = BallMove.ballbody.transform.rotation;

        DisableClubCollider();

        if (leftSide)
        {
            // xrOrigin.CameraYOffset
            Vector3 targetPos =
                new Vector3(BallMove.ballbody.position.x, BallMove.ballbody.position.y + 2.3f, BallMove.ballbody.position.z + 0.5f);

            xrOrigin.MoveCameraToWorldLocation(targetPos);
        }
        else
        {
            Vector3 targetPos =
                new Vector3(BallMove.ballbody.position.x, BallMove.ballbody.position.y + 2.3f, BallMove.ballbody.position.z - 0.5f);

            xrOrigin.MoveCameraToWorldLocation(targetPos);
        }

    }

    public static void DisableClubCollider()
    {
        clubTimer = 0;

        GameObject club = GameObject.Find("golfmaila");

        BoxCollider boksi = club.GetComponentInChildren<BoxCollider>();

        boksi.enabled = false;
    }

    public static void EnableClubCollider()
    {
        GameObject club = GameObject.Find("golfmaila");

        BoxCollider boksi = club.GetComponentInChildren<BoxCollider>();

        boksi.enabled = true;
    }

    private void getClub()
    {
        GameObject club = GameObject.Find("golfmaila");

        Rigidbody mailarb = club.GetComponent<Rigidbody>();

        club.transform.rotation = Quaternion.Euler(0.0f, -90.0f, 0.0f);
        mailarb.linearVelocity = Vector3.zero;
        mailarb.angularVelocity = Vector3.zero;

        // Maila spawnaa pelaajan puolelle
        if(leftSide)
        {
            club.transform.position =
                        new Vector3(BallMove.ballbody.position.x + 0.3f, BallMove.ballbody.position.y, BallMove.ballbody.position.z + 0.6f);
        }
        else
        {
            club.transform.position =
                        new Vector3(BallMove.ballbody.position.x + 0.3f, BallMove.ballbody.position.y, BallMove.ballbody.position.z - 0.6f);
        }
        
    }

    private void resetBall()
    {

        string level = "Level_6";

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
            BallMove.OutOfBounds = true;
            StartCoroutine(OutOfBounds());
        }
    }

    private void Fly(Vector2 tattiliikke)
    {
        print("fly");
		GameObject Player = GameObject.Find("Player");
        print(tattiliikke);
        
		Vector3 targetPos = new Vector3(Player.transform.position.x, Player.transform.position.y + tattiliikke.y * 0.05f, Player.transform.position.z);
        Player.transform.position = targetPos;
    }

    private void Turn(Vector2 tattiliike)
    {
        xrOrigin.transform.Rotate(0, tattiliike.x * 0.4f, 0);
	}

	private void SwapBalls()
	{
		// Sammutetaan nykyinen pallo
		Ball.transform.GetChild(currentBall).gameObject.SetActive(false);

		// Vaihdetaan seuraavaan palloon
		currentBall++;

		// Palataan ensimmäiseen palloon, jos päästiin loppuun
		if (currentBall >= Ball.transform.childCount)
		{
			currentBall = 0;
		}

		// Aktivoidaan uusi pallo
		Ball.transform.GetChild(currentBall).gameObject.SetActive(true);
	}
}
