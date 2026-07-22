using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BouncyCoat : MonoBehaviour
{

	//[HideInInspector]
	public bool
		isBouncy = false;
	public PhysicsMaterial2D bouncy;
	public LayerMask walls;

	// Use this for initialization
	void Start ()
	{
		
	}
	
	// Update is called once per frame
	void Update ()
	{
		if (isBouncy) {
			GetComponent<SpriteRenderer> ().color = new Color (0.388f, 0.780f, 0.302f);
		} else {
			GetComponent<SpriteRenderer> ().color = new Color (1f, 1f, 1f);
		}
	}

	void OnCollisionEnter2D (Collision2D collision)
	{
		if (((1 << collision.collider.gameObject.layer) & walls) != 0 && isBouncy && collision.collider.sharedMaterial != bouncy) {
			collision.collider.sharedMaterial = bouncy;
			collision.collider.GetComponent<SpriteRenderer> ().color = new Color (0.388f, 0.780f, 0.302f, 1f);
			FindObjectOfType<audioManager> ().Play ("bouncySplat");
			isBouncy = false;
		}
	}
}
