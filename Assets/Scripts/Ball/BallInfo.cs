using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR;

public class BallInfo : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;
    // Pallon nykynen kenttä
    public static int CurrentLevel = 1;

    public float xamount = 1;
	public float yamount = 1;
	public float zamount = 1;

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
    private bool menuIsActive = false;
    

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
		if (Input.GetKeyDown(KeyCode.B))
		{
			SwapBalls();
		}
		if (Input.GetKeyDown(KeyCode.I))
		{
			GameObject Player = GameObject.Find("Player");

			Vector3 targetPos = Player.transform.position + Player.transform.forward * 6f;
			pauseMenu.transform.position = targetPos;
            pauseMenu.transform.rotation = Player.transform.rotation;
            menuIsActive = !menuIsActive;
			pauseMenu.SetActive(menuIsActive);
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
            bool leftStickPressed;
            bool gripPressed;

			// pause menu
			if (leftHand.TryGetFeatureValue(CommonUsages.primaryButton, out xPressed))
            {
                if (xPressed && !xPressedLast)
                {
					GameObject Player = GameObject.Find("Player");

                    Vector3 targetPos = Player.transform.position + Player.transform.forward * 6f;
                    pauseMenu.transform.position = targetPos;
					pauseMenu.transform.rotation = Player.transform.rotation;
                    menuIsActive = !menuIsActive;
					pauseMenu.SetActive(menuIsActive);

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

            if (leftHand.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out leftStickPressed))
            {
                if (leftStickPressed && !leftStickPressedLast)
                {
                    SwapBalls();
                    
                }
                leftStickPressedLast = leftStickPressed;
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

            Player.transform.position = targetPos;
            xrOrigin.MoveCameraToWorldLocation(targetPos);
        }
        else
        {
            Vector3 targetPos =
                new Vector3(BallMove.ballbody.position.x, BallMove.ballbody.position.y + 2.3f, BallMove.ballbody.position.z - 0.5f);

            Player.transform.position = targetPos;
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

            Player.transform.position = targetPos;
            xrOrigin.MoveCameraToWorldLocation(targetPos);
        }
        else
        {
            Vector3 targetPos =
                new Vector3(BallMove.ballbody.position.x, BallMove.ballbody.position.y + 2.3f, BallMove.ballbody.position.z - 0.5f);

            Player.transform.position = targetPos;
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

        if (BallMove.OutOfBounds)
            return;

        string level = "Level_" + CurrentLevel;

        GameObject Level = GameObject.Find(level);

        if (Level != null)
        {

            Transform startPoint = Level.transform.GetChild(0);
            StartCoroutine(BallMove.ResetPosition(startPoint.position + Vector3.up * 0.1f));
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
		if (Ball.transform.childCount < 2 || !BallMove.ballStopped || BallMove.OutOfBounds)
			return;

		Vector3 position = BallMove.ballbody.position;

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
		GameObject nextBall = Ball.transform.GetChild(currentBall).gameObject;
		BallMove.ballbody = nextBall.GetComponent<Rigidbody>();
		nextBall.SetActive(true);
		BallMove.ballbody.position = position;
		BallMove.ballbody.rotation = Quaternion.identity;
		BallMove.ballbody.linearVelocity = Vector3.zero;
		BallMove.ballbody.angularVelocity = Vector3.zero;
		BallMove.ballbody.freezeRotation = true;
	}
}
