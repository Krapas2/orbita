using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Receptor : MonoBehaviour
{

	[HideInInspector]
	public bool
		isOn = false;
	private Animator anim;

	void Start ()
	{
		anim = GetComponent<Animator> ();
	}

	void OnTriggerEnter2D (Collider2D other)
	{
		if (other.GetComponent <ProjectileControl> () && !isOn) {
			isOn = true;
			FindObjectOfType<audioManager> ().Play ("receptor");
			anim.SetBool ("isOn", true);
		}
	}
}
