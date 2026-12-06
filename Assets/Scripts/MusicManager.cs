using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
	public static MusicManager instance;
	[SerializeField] private float m_baseLayerVolume = 1f;
	[SerializeField] private float m_baseSecondLayerVolume = 0.1f;

	private float m_currentSecondLayerVolume = 0.1f;

	[SerializeField] private AudioSource m_baseLayer;
	[SerializeField] private AudioSource m_secondLayer;

	//do zamianki na horde albo cos
	[SerializeField] private float m_musicFactor = 0f;

	private bool m_isMuted = false;

	private void Start() {
		instance = this;
		m_isMuted = false;
	}

	private void Update() {
		SynchronizeWithHorde(m_musicFactor);
	}

	public void StartMusic(double startTime) {
		m_baseLayer.PlayScheduled(startTime);
		m_secondLayer.PlayScheduled(startTime);

		ResetMusicVolume();
	}

	public void SynchronizeWithHorde(float factor) {
		if (!m_isMuted) {
			m_currentSecondLayerVolume = Mathf.Lerp(m_baseSecondLayerVolume, 1, factor);
			m_secondLayer.volume = m_currentSecondLayerVolume;
		}
	}

	public void ResetMusicVolume() {
		m_baseLayer.volume = m_baseLayerVolume;
		m_secondLayer.volume = m_baseSecondLayerVolume;
		m_isMuted = false;

		m_currentSecondLayerVolume = m_baseSecondLayerVolume;
	}
	
	public void SetMusic(float volume) {
		m_currentSecondLayerVolume = volume;
		m_secondLayer.volume = volume;
	}

	public void TimeOutMusic(float time) {
		StartCoroutine(TimeOutMusicCoroutine(time));
	}

	private IEnumerator TimeOutMusicCoroutine(float time) {
		m_isMuted = false;
		StopAllCoroutines();
		m_secondLayer.volume = 0;
		yield return new WaitForSeconds(time);
		m_isMuted = true;
		m_secondLayer.volume = m_currentSecondLayerVolume;
	}
}
