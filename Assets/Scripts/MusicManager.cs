using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
	[SerializeField] private float m_baseLayerVolume = 1f;
	[SerializeField] private float m_baseSecondLayerVolume = 0.1f;

	[SerializeField] private AudioSource m_baseLayer;
	[SerializeField] private AudioSource m_secondLayer;

	public void ResetMusic() {
		m_baseLayer.volume = m_baseLayerVolume;
		m_secondLayer.volume = m_baseSecondLayerVolume;
	}
	
	public void SetMusic(float volume) {
		m_secondLayer.volume = volume;
	}

	public void TimeOutMusic(float time) {
		StartCoroutine(TimeOutMusicCoroutine(time));
	}

	private IEnumerator TimeOutMusicCoroutine(float time) {
		StopAllCoroutines();
		m_secondLayer.volume = 0;
		yield return new WaitForSeconds(time);
		m_secondLayer.volume = m_baseSecondLayerVolume;
	}
}
