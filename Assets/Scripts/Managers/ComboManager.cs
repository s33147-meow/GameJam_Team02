using System;
using System.Collections.Generic;
using System.Linq;
using SaintsField.Playa;
using Sound;
using UnityEngine;
using UnityEngine.Events;

public class ComboManager : MonoBehaviour
{
	[Serializable]
	public enum InputDirection {
		Left,
		Right,
		Up,
		Down,
		Pause,
	}

	private BeatManager m_beatManager;

	[SerializeField] private int m_beatMissMargin;
	[SerializeField] private int m_missedBeats;

	[SerializeField] private float m_forgivinessFactor = 0.6f;


	[Header("Icons")]
	public Sprite upIcon;
	public Sprite downIcon;
	public Sprite leftIcon;
	public Sprite rightIcon;
	public Sprite pauseIcon;

	public ClipSex loseBeat;

	private int m_lastPlayedBeat;

	private List<InputDirection> m_currentCombo;
	public List<InputDirection> CurrentComboList => m_currentCombo;
	[ShowInInspector] public int ComboSize => m_currentCombo.Count;
	[SerializeField] private List<Command> m_allCommands = new List<Command>();

	private double m_lastBeatPress;

	public UnityEvent<Command> eventOnCommand;


	public void AddCommand(Command command) {
		m_allCommands.Add(command);
	}

	public void RemoveCommand(Command command) {
		m_allCommands.Remove(command);
	}

	private void Start() {
		m_beatManager = Game.BeatManager;
		m_beatManager.eventOnBeat.AddListener(ReactToBeat);
		m_currentCombo = new List<InputDirection>();

		m_lastPlayedBeat = -1;

		Game.PlayerInput.eventCommandLeft.AddListener(() => OnCommandPressed(InputDirection.Left));
		Game.PlayerInput.eventCommandRight.AddListener(() => OnCommandPressed(InputDirection.Right));
		Game.PlayerInput.eventCommandUp.AddListener(() => OnCommandPressed(InputDirection.Up));
		Game.PlayerInput.eventCommandDown.AddListener(() => OnCommandPressed(InputDirection.Down));

		eventOnCommand.AddListener((Command command) => ExecuteCommand(command));
	}

	private void OnCommandPressed(InputDirection direction) {
		m_missedBeats = 0;

		if (m_beatManager.IsOnTime() && (m_beatManager.Time - m_lastBeatPress) > m_beatManager.SecondsPerBeat * m_forgivinessFactor) {
			m_currentCombo.Add(direction);
			//UI
			Game.PlayerHUD.ComboDisplay.InsertInput(direction);

			if (m_currentCombo.Count == 4) {
				EvaluateCombo();
			}

			m_lastBeatPress = m_beatManager.Time;
		} else {
			DropCombo();
		}
	}

	private void EvaluateCombo() {
		Command m_currCommand = null;

		foreach (var command in m_allCommands) {
			if (command.EvaluateCommand(m_currentCombo)) {
				m_currCommand = command;
			}
		}
		m_currentCombo.Clear();
		if (m_currCommand == null) {
			Game.PlayerHUD.ComboDisplay.ResetBar();
			Debug.Log("No such command");
			return;
		}

		Game.PlayerHUD.ComboDisplay.ApplyBar();
		eventOnCommand.Invoke(m_currCommand);
		//Debug.Log($"Combo Command {m_currCommand.name}");
	}

	private void DropCombo() {
		loseBeat.Play(transform.position);
		MusicManager.instance.TimeOutMusic(1f);
		m_missedBeats = 0;
		m_currentCombo.Clear();
		Game.PlayerHUD.ComboDisplay.ResetBar();
		Debug.Log("Combo Dropped");
	}

	private void ReactToBeat() {
		if (m_beatManager.CurrentBeat == m_lastPlayedBeat) {
			return;
		}

		if (m_currentCombo.Count != 0) {
			if (m_allCommands.Any(cm => cm.RequiredCombo[ComboSize] == InputDirection.Pause)) {
				OnCommandPressed(InputDirection.Pause);
				return;
			}
			++m_missedBeats;
			if (m_missedBeats >= m_beatMissMargin) {
				DropCombo();
			}
		}
	}

	private void ExecuteCommand(Command command) {
		command.target.TriggerCommand(Game.Player);


	}
}
