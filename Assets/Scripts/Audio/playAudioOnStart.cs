using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playAudioOnStart : MonoBehaviour
{

	public string[] audio = {"startLevel","Music"};

	private audioManager am;

	// Use this for initialization
	void Awake ()
	{
		am = FindObjectOfType<audioManager> ();

		foreach (string name in audio) {
			if (!am.GetSource (name).isPlaying) {
				am.Play (name);
			}
		}
	}
}
