using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class levelSelect : MonoBehaviour
{

	public void selectLevel (int buildIndex)
	{
		SceneManager.LoadScene (buildIndex);
		Time.timeScale = 1f;
	}
}
