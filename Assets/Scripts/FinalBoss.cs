using System;
using Unity.VisualScripting;
using UnityEngine;

public class FinalBoss : MonoBehaviour
{

	public BreakableObject slide;
	public SlideShow end;




	public void Update() {
		if (slide.IsDestroyed) {
			end.gameObject.SetActive(true);
			end.StartSlideShow();
			this.enabled = false;
		}
	}
}
