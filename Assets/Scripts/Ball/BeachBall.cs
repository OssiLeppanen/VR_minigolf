using UnityEngine;
using System.Collections;
using System.Threading;

public class BeachBall : BallMove
{
	private static bool timer = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    new void Start()
    {
        base.Start();
	}

	// Update is called once per frame
	public override void FixedUpdate()
    {
		base.FixedUpdate();

		if (timer == false)
		{
			BounceBall();
		}
	}

	private void BounceBall()
	{

		StartCoroutine(BallBouncing());

		ballbody.AddForce(Vector3.up * 2, ForceMode.Impulse);
	}


	public override void AddFriction()
	{
		ballbody.AddForce(-ballVelocity.normalized * 0.65f);

	}

	public override void MoveBall()
	{
		base.MoveBall();

	}

	public static IEnumerator BallBouncing()
	{
		timer = true;
		yield return new WaitForSeconds(0.5f);
		timer = false;
	}


}
