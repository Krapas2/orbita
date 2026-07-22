using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LogoControler : MonoBehaviour
{
	public Transform desiredTR;
	public float speed;
	public float timeBefore;
	public GameObject buttons;

	private float timer;

	// Use this for initialization
	void Start ()
	{
		//FindObjectOfType<audioManager> ().Play ("Music");

		timer = 0;
	}
	
	// Update is called once per frame
	void Update ()
	{

		if (timer > timeBefore || Input.GetKeyDown (KeyCode.Escape)) {

			if (((transform.position - desiredTR.position).magnitude <= 5f) ||
				Input.GetKeyDown (KeyCode.Escape)
			    ) {
				transform.position = desiredTR.position;
				transform.localScale = desiredTR.localScale;
				buttons.SetActive (true);

			} else {
				transform.position = Vector3.Lerp (transform.position, desiredTR.position, speed);
				transform.localScale = Vector3.Lerp (transform.localScale, desiredTR.localScale, speed);

				Debug.Log (Mathf.Round (desiredTR.position.y));
			}

		} else {
			timer += Time.deltaTime;
		}
	}
}
