using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{

	public float moveSpeed;
	public float distanceUntilStep;
	public GameObject deadSprite;

	
	private Vector3 lastStep;

	private Rigidbody2D rb;
	[HideInInspector]
	public Animator
		anim;
	private audioManager am;


	void Start ()
	{
		lastStep = transform.position;

		rb = GetComponent<Rigidbody2D> ();
		anim = GetComponent<Animator> ();
		am = FindObjectOfType<audioManager> ();
	}

	void FixedUpdate ()
	{

		Vector2 moveInput = new Vector2 (Input.GetAxisRaw ("Horizontal"), Input.GetAxisRaw ("Vertical"));
		rb.velocity = moveInput.normalized * moveSpeed;

		if ((transform.position - lastStep).magnitude >= distanceUntilStep) {
			string n = ((int)(Random.Range (1, 2))).ToString ();
			am.GetSource ("footStep" + n).pitch = Random.Range (.9f, 1.1f);
			am.Play ("footStep" + n);
			lastStep = transform.position;
		}
	}

	void Update ()
	{
		anim.SetFloat ("movementSpeed", rb.velocity.magnitude);
	}

	void LateUpdate ()
	{
		Vector3 mousePos = Camera.main.ScreenToWorldPoint (Input.mousePosition);
		mousePos.z = 0;
		transform.up = mousePos - transform.position;
	}

	void OnTriggerStay2D (Collider2D other)
	{
		MomentumTrigger mt = other.GetComponent<MomentumTrigger> ();
		if (mt) {
			if (mt.type == MomentumTrigger.types.Fast)
				moveSpeed = 12.5f;
			else if (mt.type == MomentumTrigger.types.Slow)
				moveSpeed = 7.5f;
		}
		
	}

	void OnTriggerExit2D (Collider2D other)
	{
		if (other.GetComponent<MomentumTrigger> ()) {
			moveSpeed = 10f;
		}
		
	}
}
