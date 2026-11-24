using UnityEngine;
using System.Collections;
using System.Threading;

public class Puck : BallMove
{

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	new void Start()
	{
		base.Start();

	}

	// Update is called once per frame
	public override void FixedUpdate()
	{
		base.FixedUpdate();

	}

	public override void AddFriction()
	{
		ballbody.AddForce(-ballVelocity.normalized * 0.1f);

	}

	public override void MoveBall()
	{
		base.MoveBall();

	}



}
