using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class cameraController : MonoBehaviour
{

	public GameObject target;
	public float speedOffsetMultiplier;
	public float smoothMoveSpeed;

	//public float smoothZoomSpeed;

	private Vector3 offset;
	private Rigidbody2D PlayerRB;
	private Camera cam;

	void Start ()
	{
		offset = transform.position - target.transform.position;
		PlayerRB = target.GetComponent<Rigidbody2D> ();
		cam = GetComponent<Camera> ();
	}

	void FixedUpdate ()
	{
		if (GameObject.Find ("Player") != null) {
			//follow target
			Vector3 speedOffset = new Vector3 (
			PlayerRB.velocity.x * speedOffsetMultiplier,
			PlayerRB.velocity.y * speedOffsetMultiplier,
			-10
			);
			Vector3 desiredPosition = target.transform.position + offset + speedOffset;
			Vector3 smoothedPosition = Vector3.Lerp (transform.position, desiredPosition, smoothMoveSpeed);
			transform.position = smoothedPosition;
			//-------------
		}
	}
}
