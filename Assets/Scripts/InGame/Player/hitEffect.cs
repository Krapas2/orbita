using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class hitEffect : MonoBehaviour
{
	[HideInInspector]
	public float
		timeUp;
	private float timer;

	[HideInInspector]
	public Transform
		point;

	void Start ()
	{
		timer = 0;
	}

	void LateUpdate ()
	{
		transform.position = point.position;
		transform.rotation = point.rotation;

		if (timer >= timeUp)
			Destroy (gameObject);
		else
			timer += Time.deltaTime;
	}
}
