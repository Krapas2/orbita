using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InstantiateProjectile : MonoBehaviour
{
	public ProjectileControl projectile;
	public Transform firePoint;
	public LayerMask walls;
	public int amount;
	private Animator anim;
	[HideInInspector]
	public bool
		isBouncy = false;

	// Use this for initialization
	void Start ()
	{
		anim = GetComponent<Animator> ();


	}
	
	// Update is called once per frame
	void Update ()
	{
		if (amount > 0) {
			anim.SetBool ("hasBall", true);
			RaycastHit2D hit = Physics2D.Raycast (
				transform.position,
				firePoint.position - transform.position,  
				(firePoint.position - transform.position).magnitude,
				walls);
			
			//Debug.Log (hit.collider);
			Debug.DrawRay (
				transform.position,
				firePoint.position - transform.position,  
				Color.white);

			if (Input.GetButtonDown ("Fire1") && 
				(hit.collider == null)) {
				Throw ();
				anim.SetTrigger ("Throw");
				FindObjectOfType<audioManager> ().Play ("throw");
			}

		} else if (amount <= 0) {
			anim.SetBool ("hasBall", false);
			//Debug.Log ("uh oh");
		}
	}

	void Throw ()
	{
		ProjectileControl Projectile = Instantiate (projectile, firePoint.position, firePoint.rotation);
		Projectile.player = transform;
		Projectile.GetComponent<BouncyCoat> ().isBouncy = isBouncy;
		amount--;
	}

}
