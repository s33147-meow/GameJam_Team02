using UnityEngine;

public class BeatManager : MonoBehaviour {

	[SerializeField] private bool m_isRunning = false;
	[SerializeField] private AudioSource m_audioSource;

	[SerializeField] private float m_bpm;
	private double m_startTime;

	[SerializeField] private Transform m_beatVisualizer;

	private void Start() {
		GameStart();
	}

	public void GameStart() {
		m_isRunning = true;
		m_startTime = AudioSettings.dspTime + 0.1;
		m_audioSource.PlayScheduled(m_startTime);
	}

	private float GetNearestBeat() {
		return 0;
	}

	private void Update() {
		if(!m_isRunning) return;

	}

}
