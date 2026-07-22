using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorOpen : MonoBehaviour
{

	public Receptor[] activators;

	void Start ()
	{
		
	}

	void Update ()
	{
		gameObject.SetActive (!isActivated ());
	}

	bool isActivated ()
	{
		foreach (Receptor activator in activators) {
			if (activator.isOn == false)
				return false;
		}
	
		return true;
	}
}
