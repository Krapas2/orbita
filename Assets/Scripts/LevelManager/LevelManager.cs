using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{

	//[HideInInspector]
	public string
		nextScene;
	[HideInInspector]
	public Vector2
		playerPos;

	void Awake ()
	{
		DontDestroyOnLoad (gameObject);
	}
}
