using System;
using SaintsField;
using SaintsField.Playa;
using UnityEngine;

public class BeatManager : MonoBehaviour {

	[SerializeField, ReadOnly] private bool m_isRunning = false;
	[SerializeField] private AudioSource m_audioSource;

	[SerializeField] private double m_bpm = 133.0;
	[SerializeField, ReadOnly] private double m_startTime;
	[ShowInInspector] private double SecondsPerBeat => 1.0 / (m_bpm / 60.0);
	[ShowInInspector] private double SongTime => AudioSettings.dspTime - m_startTime;
	[ShowInInspector] private double Time => AudioSettings.dspTime;

	[SerializeField] private Transform m_beatVisualizer;

	[ShowInInspector] public int CurrentBeat => GetNearestBeat(AudioSettings.dspTime);

	[ShowInInspector] private double Beat0 => Math.Abs((GetNearestBeat(AudioSettings.dspTime) + 0) * SecondsPerBeat + m_startTime - AudioSettings.dspTime);
	[ShowInInspector] private double Beat1 => Math.Abs((GetNearestBeat(AudioSettings.dspTime) + 1) * SecondsPerBeat + m_startTime - AudioSettings.dspTime);

	private void Start() {
		GameStart();
	}

	public void GameStart() {
		m_isRunning = true;
		m_startTime = AudioSettings.dspTime + 0.1;
		m_audioSource.PlayScheduled(m_startTime);
	}

	private int GetNearestBeat(double time) {
		time -= m_startTime;

		if(SecondsPerBeat <= 0) return 0;

		int beats = 0;
		while(time > 0) {
			time -= SecondsPerBeat;
			beats++;
		}

		return beats;
	}


	private double GetBeatScore() {
		int beat = GetNearestBeat(AudioSettings.dspTime);


		return Math.Min(
			Math.Abs((beat + 0) * SecondsPerBeat
				+ m_startTime - AudioSettings.dspTime
			),
			Math.Abs((beat + 1) * SecondsPerBeat
				+ m_startTime - AudioSettings.dspTime
			)
		);
	}

	private void Update() {
		if(!m_isRunning) return;

		m_beatVisualizer.localScale = Vector2.one * Mathf.Lerp(0.7f, 1f, (float)GetBeatScore());
	}

}
