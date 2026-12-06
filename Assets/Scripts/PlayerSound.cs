using Sound;
using UnityEngine;

public class PlayerSound : MonoBehaviour
{
	public RandomSex walkClip;

	public void PlayWalk() {
		walkClip.Play(transform.position);
	}
}
