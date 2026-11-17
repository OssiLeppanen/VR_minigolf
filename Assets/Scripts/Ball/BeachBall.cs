using UnityEngine;
using System.Collections;
using System.Threading;

public class BeachBall : BallMove
{
	private static bool timer = false;

	float pallonNopeus;
	float distancetoground = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    new void Start()
    {
        base.Start();
		distancetoground = ballcollider.bounds.extents.y;
	}
	
	// Update is called once per frame
	public override void FixedUpdate()
    {
		base.FixedUpdate();

		if (timer == false && IsGrounded())
		{
			BounceBall();
		}
	}

	private void BounceBall()
	{

		StartCoroutine(BallBouncing());
		pallonNopeus = ballVelocity.magnitude;
		pallonNopeus = Mathf.Clamp(pallonNopeus, 0, 10);
		print(pallonNopeus);
		if(pallonNopeus < 2)
		{
			pallonNopeus = 0;
		}
		ballbody.AddForce(Vector3.up * 0.5f * pallonNopeus, ForceMode.Impulse);
	}


	public override void AddFriction()
	{
		ballbody.AddForce(-ballVelocity.normalized * 1.65f);

	}

	public override void MoveBall()
	{
		base.MoveBall();

	}

	public static IEnumerator BallBouncing()
	{
		timer = true;
		yield return new WaitForSeconds(0.15f);
		timer = false;
	}

	private bool IsGrounded()
	{
		return Physics.Raycast(transform.position, -Vector3.up, distancetoground + 0.01f);

	}

}
