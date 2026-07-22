using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ForceFieldSwitch : MonoBehaviour
{
	public LayerMask activate;
	private PlatformEffector2D[] forceFields;
	
	void Start ()
	{
		forceFields = FindObjectsOfType<PlatformEffector2D> ();
	}
	
	void Update ()
	{
	}
	
	void OnTriggerEnter2D (Collider2D other)
	{
		if (((1 << other.gameObject.layer) & activate) != 0) {
			FindObjectOfType<audioManager> ().Play ("click");
			Switch ();
		}
	}
	
	void Switch ()
	{
		foreach (PlatformEffector2D FF in forceFields) {
			FF.transform.up *= -1;
		}
	}


}
