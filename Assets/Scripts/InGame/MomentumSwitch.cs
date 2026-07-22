using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MomentumSwitch : MonoBehaviour
{
	public LayerMask activate;

	// Use this for initialization
	void Start ()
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
		foreach (MomentumTrigger MT in FindObjectsOfType<MomentumTrigger>()) {
			if (MT.type == MomentumTrigger.types.Fast)
				MT.type = MomentumTrigger.types.Slow;
			else if (MT.type == MomentumTrigger.types.Slow)
				MT.type = MomentumTrigger.types.Fast;
		}


	}


}
