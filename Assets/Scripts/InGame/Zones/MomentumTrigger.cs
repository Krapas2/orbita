using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MomentumTrigger : MonoBehaviour
{

	public enum types
	{
		Slow,
		Fast
	}
	public types type;
	[HideInInspector]
	public float
		velocityMultiplier;

	void Update ()
	{
		if (type == types.Slow) {
			velocityMultiplier = 0.75f;
			//Debug.Log (GetComponent<SpriteRenderer> ().color);
			GetComponent<SpriteRenderer> ().color = new Color (0.173f, 0.910f, 0.961f, 0.392f);
		} else if (type == types.Fast) {
			velocityMultiplier = 1.0625f;
			//Debug.Log (GetComponent<SpriteRenderer> ().color);
			GetComponent<SpriteRenderer> ().color = new Color (1.000f, 0.000f, 0.267f, 0.392f);
		}

	}

	void OnTriggerStay2D (Collider2D other)
	{
		if (other.GetComponent<ProjectileControl> () && other.GetComponent<Rigidbody2D> ()) 
			other.GetComponent<Rigidbody2D> ().velocity *= velocityMultiplier;
	}
	/*
	void OnTriggerEnter2D (Collider2D other)
	{
		if (other.GetComponent<PlayerMovement> ()) {
			if (type == types.Fast)
				other.GetComponent<PlayerMovement> ().moveSpeed *= 1.25f;
			else
				other.GetComponent<PlayerMovement> ().moveSpeed *= .75f;
		}
	}

	void OnTriggerExit2D (Collider2D other)
	{
		if (other.GetComponent<PlayerMovement> ()) {
			if (type == types.Fast)
				other.GetComponent<PlayerMovement> ().moveSpeed /= 1.25f;
			else
				other.GetComponent<PlayerMovement> ().moveSpeed /= .75f;
		}
	}*/

}
