using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BouncyBallTrigger : MonoBehaviour
{

	// Use this for initialization
	void Start ()
	{
		
	}
	
	void OnTriggerStay2D (Collider2D other)
	{
		if (other.GetComponent<BouncyCoat> ()) {
			other.GetComponent<BouncyCoat> ().isBouncy = true;
			FindObjectOfType<audioManager> ().Play ("bouncyCoat");
		}
	}
}
