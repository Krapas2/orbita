using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Level : MonoBehaviour
{

	public string nextScene;

	private PlayerMovement player;
	private LevelManager LM;

	void Start ()
	{
		LM = FindObjectOfType<LevelManager> ();
		player = FindObjectOfType<PlayerMovement> ();

		LM.nextScene = nextScene;
	}

	void OnTriggerStay2D (Collider2D other)
	{
		if (other.GetComponent<PlayerMovement> ()) {
			LM.playerPos = player.transform.position - transform.position;
			LoadScene ("LoadingScreen");
		}
	}

	public void LoadScene (string scene)
	{
		SceneManager.LoadScene (scene);
		Time.timeScale = 1f;
	}
}
