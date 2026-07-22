using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ProjectileControl : MonoBehaviour
{
	[HideInInspector]
	public Transform
		player;
	public float orbitForce;
	public float orbitForceIncrese;
	public float launchSpeed;
	public LayerMask playerMask;

	private float origOF;

	private Rigidbody2D rb;
	private Vector2 startPoint;

	void Start ()
	{
		rb = GetComponent<Rigidbody2D> ();

		Vector3 mousePos = Camera.main.ScreenToWorldPoint (Input.mousePosition);
		mousePos.z = 0;
		transform.up = mousePos - transform.position;
		rb.velocity = transform.up * launchSpeed;

		origOF = orbitForce;
	}

	void FixedUpdate ()
	{
		Vector2 playerDistance = player.position - transform.position;
		rb.AddForce (playerDistance.normalized * orbitForce, ForceMode2D.Impulse);

		//orbitForce += orbitForceIncrese * Time.deltaTime;

		rb.AddForce (((playerDistance.normalized - rb.velocity.normalized) / 2) * orbitForce, ForceMode2D.Impulse);
	}

	void LateUpdate ()
	{
		rb.velocity = new Vector2 (
			Mathf.Clamp (rb.velocity.x, -100, 100),
			Mathf.Clamp (rb.velocity.y, -100, 100)
		);
		transform.up = new Vector3 (
			rb.velocity.x,
			rb.velocity.y,
			0);
	}

	void OnCollisionEnter2D (Collision2D collision)
	{
		Collider2D other = collision.collider;
		if (((1 << other.gameObject.layer) & playerMask) != 0) {
			Instantiate (other.GetComponent <PlayerMovement> ().deadSprite, other.transform.position, other.transform.rotation);
			other.gameObject.SetActive (false);
			FindObjectOfType<audioManager> ().Play ("death");
			//Destroy (gameObject);
		}
	}

	public void resetOrbitForce ()
	{
		orbitForce = origOF;
	}
}