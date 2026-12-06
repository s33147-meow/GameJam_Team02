using Sound;
using UnityEngine;

public class BeatSFX : MonoBehaviour
{
	public RandomSex hitSex;

	private void Start() {
		Game.BeatManager.eventOnTime.AddListener(PlayHit);
	}

	private void PlayHit() {
		hitSex.Play(transform.position);
	} 
}
