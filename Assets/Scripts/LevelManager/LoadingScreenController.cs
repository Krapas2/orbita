using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScreenController : MonoBehaviour
{
	public float timeUntilLoad = 2.5f;

	private float timer = 0f;
	private bool loaded = false;

	private LevelManager LM;
	private PlayerMovement player;


	// Use this for initialization
	void Start ()
	{
		LM = FindObjectOfType<LevelManager> ();
		player = FindObjectOfType<PlayerMovement> ();

		player.transform.position = LM.playerPos;


	}

	// Update is called once per frame
	void Update ()
	{
		timer += Time.deltaTime;

		if (timer > timeUntilLoad && !loaded) {
			SceneManager.LoadSceneAsync (LM.nextScene);
			loaded = true;
		}
	}

	IEnumerator LoadAsynchronously (string SceneName)
	{
		AsyncOperation operation = SceneManager.LoadSceneAsync (SceneName);

		while (!operation.isDone) {
			Debug.Log (operation.progress);
			yield return null;
		}
	}

}
