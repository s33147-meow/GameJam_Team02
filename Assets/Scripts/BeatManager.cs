using System;
using SaintsField;
using SaintsField.Playa;
using UnityEngine;
using UnityEngine.Events;

public class BeatManager : MonoBehaviour {

	public enum TimeJudgement {
		TooEarly,
		Early,
		OnTime,
		Late,
		TooLate
	}

	[Layout("Visualizer", ELayout.TitleBox)][SerializeField] private Transform m_beatVisualizer;
	[Layout("Visualizer", ELayout.TitleBox)] [SerializeField] private AnimationCurve m_beatVisualizerCurve;

	[Layout("Song", ELayout.TitleBox)] [SerializeField] private MusicManager m_musicManager;
	[Layout("Song", ELayout.TitleBox)] [SerializeField] private double m_bpm = 133.0;

	[Layout("Timings", ELayout.TitleBox)] [SerializeField, Range(0, 1)] private float m_okWindow = 0.24f, m_perfectWindow = 0.10f;
	[Layout("Timings", ELayout.TitleBox)] [SerializeField] private float m_timeOffset;

	[SerializeField, ReadOnly] private bool m_isRunning = false;
	[SerializeField, ReadOnly] private double m_startTime;

	public UnityEvent eventOnBeat;
	public UnityEvent eventOnTime;
	private int m_lastCheckedBeat;

	[ShowInInspector] public double SongTime => Time - m_startTime;
	[ShowInInspector] public double Time => AudioSettings.dspTime;
	[ShowInInspector] public int CurrentBeat => GetNearestBeat(Time);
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

#if UNITY_EDITOR
		Game.PlayerInput.eventCommandDown.AddListener(TestClk);
		Game.PlayerInput.eventCommandUp.AddListener(TestClk);
		Game.PlayerInput.eventCommandLeft.AddListener(TestClk);
		Game.PlayerInput.eventCommandRight.AddListener(TestClk);
#endif
	}

	private void TestClk() {
		Game.TextIndicator.Indicate(m_beatVisualizer.transform.position + Vector3.up, GetTimeJudgement().ToString(), 0.3f);
		if (IsOnTime()) eventOnTime.Invoke();
	}


	public void GameStart() {
		m_isRunning = true;
		m_startTime = AudioSettings.dspTime + 0.1;
		Game.MusicManager.StartMusic(m_startTime);
		m_lastCheckedBeat = CurrentBeat;
	}

	public double BeatToTime(int beat) {
		return beat * SecondsPerBeat + m_startTime + m_timeOffset;
	}

	public int GetNearestBeat(double at) {
		at -= m_startTime + m_timeOffset;

		if(SecondsPerBeat <= 0) return 0;

		int beats = 0;
		while(at > 0) {
			at -= SecondsPerBeat;
			beats++;
		}

		return beats;
	}

	private double GetTimeFromBeat(int beat, double at) {
		double beatTime = BeatToTime(beat);
		return Math.Abs(at - beatTime);
	}

	public double GetTimeFromNearestBeat(double at) {
		int beat = GetNearestBeat(at);
		return Math.Min(
			GetTimeFromBeat(beat - 1, at),
			GetTimeFromBeat(beat - 0, at)
		);
	}

	public int GetNearestBeat() => GetNearestBeat(Time);
	public double GetTimeFromNearestBeat() => GetTimeFromNearestBeat(Time);
	public bool IsOnTime() => IsOnBeat(Time);
	public TimeJudgement GetTimeJudgement() => GetTimeJudgement(Time);


	public TimeJudgement GetTimeJudgement(double time) {
		double tf = GetTimeFromNearestBeat(time);

		bool late = tf == GetTimeFromBeat(GetNearestBeat(time) - 1, time);

		if(tf < m_perfectWindow * (SecondsPerBeat) / 2) {
			return TimeJudgement.OnTime;
		} else if(tf < m_okWindow * (SecondsPerBeat / 2)) {
			return late ? TimeJudgement.Late : TimeJudgement.Early;
		} else {
			return late ? TimeJudgement.TooLate : TimeJudgement.TooEarly;
		}
	}

	public bool IsOnBeat(double time) {
		return GetTimeJudgement(time) is TimeJudgement.Early or TimeJudgement.Late or TimeJudgement.OnTime;
	}


	private void Update() {
		if(!m_isRunning) return;
		m_beatVisualizer.localScale = Vector2.one * Mathf.Lerp(0.7f, 1f, m_beatVisualizerCurve.Evaluate(1 - (float)(GetTimeFromNearestBeat(Time) / (SecondsPerBeat / 2))));

		if (m_lastCheckedBeat != CurrentBeat) {
			eventOnBeat.Invoke();
			m_lastCheckedBeat = CurrentBeat;
		}
	}

}
