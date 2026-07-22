using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Melee : MonoBehaviour
{

	public Transform hitPoint;
	public float collisionRadius;
	public float timeUp;
	public LayerMask projectileLayer;
	public float force;
	public GameObject effect;
	public LayerMask walls;

	private bool hitting;
	private bool taking;
	private float timer;
	private bool missed;

	private InstantiateProjectile ip;
	private audioManager am;


	void Start ()
	{
		timer = 0;

		ip = GetComponent<InstantiateProjectile> ();
		am = FindObjectOfType<audioManager> ();
	}

	void FixedUpdate ()
	{
		Collider2D[] projectiles = Physics2D.OverlapCircleAll (hitPoint.position, collisionRadius, projectileLayer);

		
		RaycastHit2D hit = Physics2D.Raycast (
			transform.position,
			hitPoint.position - transform.position,  
			(hitPoint.position - transform.position).magnitude + collisionRadius,
			walls);

		if (Input.GetButtonDown ("Fire1") && ip.amount <= 0 && (hit.collider == null)) {
			spawnEffect ();
			hitting = true;
		} else if (Input.GetButtonDown ("Fire2") && (hit.collider == null)) {
			spawnEffect ();
			taking = true;
		}

		if (timer > timeUp) {
			timer = 0;
			hitting = false;
			taking = false;
			if (missed) {
				am.GetSource ("miss").pitch = Random.Range (.9f, 1.1f);
				am.Play ("miss");
			}
			missed = true;
		}

		if (hitting) {
			Reflect (projectiles);
			timer += Time.deltaTime;
			missed &= projectiles.Length <= 0;
		} else if (taking) {
			takeBall (projectiles);
			timer += Time.deltaTime;
			missed &= projectiles.Length <= 0;
		}
	}



	private void Reflect (Collider2D[] Projectiles)
	{
		Vector3 mousePos = Camera.main.ScreenToWorldPoint (Input.mousePosition);
		mousePos.z = 0;

		foreach (Collider2D projectile in Projectiles) {
			Rigidbody2D rb = projectile.GetComponent<Rigidbody2D> ();
			ProjectileControl pc = projectile.GetComponent<ProjectileControl> ();
			if (rb)
				rb.velocity = (mousePos - transform.position).normalized * force;
			if (pc)
				pc.resetOrbitForce ();

			am.Play ("hit" + ((int)(Random.Range (1, 2))).ToString ());
		}
		//GetComponent<Rigidbody2D> ().AddForce (transform.position - mousePos * Force / 10f, ForceMode2D.Impulse);
	}

	private void takeBall (Collider2D[] Projectiles)
	{

		foreach (Collider2D projectile in Projectiles) {
			ip.amount++;
			Debug.Log (projectile.GetComponent<BouncyCoat> ().isBouncy);
			ip.isBouncy = projectile.GetComponent<BouncyCoat> ().isBouncy;



			Destroy (projectile.gameObject);

			am.Play ("take");
		}
	}

	private void spawnEffect ()
	{
		GameObject eff = Instantiate (effect, hitPoint.position, hitPoint.rotation);
		hitEffect HE = eff.GetComponent<hitEffect> ();
		HE.point = hitPoint;
		HE.timeUp = timeUp;
	}

}
