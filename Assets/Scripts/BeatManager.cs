using System;
using SaintsField;
using SaintsField.Playa;
using UnityEngine;

public class BeatManager : MonoBehaviour {

	public enum TimeJudgement {
		TooEarly,
		Early,
		OnTime,
		Late,
		TooLate
	}

	[SerializeField] private Transform m_beatVisualizer;
	[SerializeField] private AudioSource m_audioSource;
	[SerializeField] private double m_bpm = 133.0;

	[SerializeField, ReadOnly] private bool m_isRunning = false;
	[SerializeField, ReadOnly] private double m_startTime;

	[ShowInInspector] public double SongTime => Time - m_startTime;
	[ShowInInspector] public double Time => AudioSettings.dspTime;
	[ShowInInspector] public int CurrentBeat => GetNearestBeat(AudioSettings.dspTime);
	[ShowInInspector] public double SecondsPerBeat => 1.0 / (m_bpm / 60.0);
	[ShowInInspector] public double CurrentBeatTime => (GetNearestBeat(Time) + 0) * SecondsPerBeat + m_startTime - Time;
	[ShowInInspector] public double CurrentBeatProgress => CurrentBeatTime / SecondsPerBeat;

	private void OnGUI() {
		GUILayout.Label($"Current Beat = {CurrentBeat}");
		GUILayout.Label($"Current Beat % = {CurrentBeatProgress}");
		GUILayout.Label($"Current Time = {Time}");
	}

	private void Start() {
		GameStart();
	}


	public void GameStart() {
		m_isRunning = true;
		m_startTime = AudioSettings.dspTime + 0.1;
		m_audioSource.PlayScheduled(m_startTime);
	}

	public int GetNearestBeat(double at) {
		at -= m_startTime;

		if(SecondsPerBeat <= 0) return 0;

		int beats = 0;
		while(at > 0) {
			at -= SecondsPerBeat;
			beats++;
		}

		return beats;
	}

	public double GetTimeFromNearestBeat(double at) {
		int beat = GetNearestBeat(at);

		return Math.Min(
			Math.Abs(
				(beat - 1) * SecondsPerBeat + m_startTime
				- Time
			),

			Math.Abs(
				(beat + 0) * SecondsPerBeat + m_startTime
				- Time
			)
		);
	}

	public int GetNearestBeat() => GetNearestBeat(Time);
	public double GetTimeFromNearestBeat() => GetTimeFromNearestBeat(Time);
	public bool IsOnTime() => IsOnBeat(Time);
	public TimeJudgement GetTimeJudgement() => GetTimeJudgement(Time);


	public TimeJudgement GetTimeJudgement(double time) {
		return TimeJudgement.OnTime;
	}

	public bool IsOnBeat(double time) {
		return GetTimeJudgement(time) == TimeJudgement.OnTime;
	}

	private void Update() {
		if(!m_isRunning) return;
		m_beatVisualizer.localScale = Vector2.one * Mathf.Lerp(0.7f, 1f, (float)(GetTimeFromNearestBeat(Time) / (SecondsPerBeat / 2)));
	}

}
