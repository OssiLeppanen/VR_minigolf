using UnityEngine;
using System.Collections;
using System.Threading;

public class BeachBall : BallMove
{
	private static bool timer = false;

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

		ballbody.AddForce(Vector3.up * ballVelocity.magnitude * 0.7f, ForceMode.Impulse);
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
		yield return new WaitForSeconds(0.2f);
		timer = false;
	}

	private bool IsGrounded()
	{
		return Physics.Raycast(transform.position, -Vector3.up, distancetoground + 0.1f);

	}

}
