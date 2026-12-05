using System;
using System.Collections.Generic;
using SaintsField.Playa;
using UnityEngine;

public class ComboManager : MonoBehaviour
{
	[Serializable]
	public enum InputDirection {
		Left,
		Right,
		Up,
		Down,
	}
	private BeatManager m_beatManager;

	[SerializeField] private int m_beatMissMargin;
	[SerializeField] private int m_missedBeats;

	private int m_lastPlayedBeat;

	private List<InputDirection> m_currentCombo;
	public List<InputDirection> CurrentComboList => m_currentCombo;
	[ShowInInspector] private int comboSize => m_currentCombo.Count;
	[SerializeField] private List<Command> m_allCommands;

	void Start() {
		m_beatManager = Game.BeatManager;
		m_beatManager.eventOnBeat.AddListener(ReactToBeat);
		m_currentCombo = new List<InputDirection>();

		m_lastPlayedBeat = -1;

		Game.PlayerInput.eventCommandLeft.AddListener(() => OnCommandPressed(InputDirection.Left));
		Game.PlayerInput.eventCommandRight.AddListener(() => OnCommandPressed(InputDirection.Right));
		Game.PlayerInput.eventCommandUp.AddListener(() => OnCommandPressed(InputDirection.Up));
		Game.PlayerInput.eventCommandDown.AddListener(() => OnCommandPressed(InputDirection.Down));
	}

	private void OnCommandPressed(InputDirection direction) {
		m_missedBeats = 0;
		if (m_beatManager.IsOnTime() && m_lastPlayedBeat != m_beatManager.CurrentBeat) {
			//Debug.Log(m_currentBeat+": "+direction);
			m_currentCombo.Add(direction);
			if (m_currentCombo.Count == 4) {
				EvaluateCombo();
			}
		} else {
			DropCombo();
		}
		m_lastPlayedBeat = m_beatManager.CurrentBeat;
	}

	private void EvaluateCombo() {
		Command m_currCommand = null;

		foreach (Command command in m_allCommands) {
			if (command.evaluateCommand(m_currentCombo)) {
				m_currCommand = command;
			}
		}
		m_currentCombo.Clear();
		if (m_currCommand == null) {
			Debug.Log("No such command");
			return;
		}

		switch (m_currCommand.resultCommand) {
			case Command.CommandName.Attack:
				Debug.Log("Meowttack");
				break;
			case Command.CommandName.Gather:
				Debug.Log("meowther");
				break;
		}
	}

	private void DropCombo() {
		m_missedBeats = 0;
		m_currentCombo.Clear();

		Debug.Log("dropped");
		//TODO:Combo Dropped Event?
	}

	private void ReactToBeat() {
		if (m_beatManager.CurrentBeat == m_lastPlayedBeat) {
			return;
		}

		if (m_currentCombo.Count != 0) {
			++m_missedBeats;
			if (m_missedBeats >= m_beatMissMargin) {
				DropCombo();
			}
		}
	}
}
