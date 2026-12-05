using System;
using System.Collections.Generic;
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
	private int m_currentBeat;
	private int m_lastBeat;

	private List<InputDirection> m_currentCombo;
	[SerializeField] private List<Command> m_allCommands;

	void Start() {
		m_beatManager = Game.BeatManager;
		m_currentCombo = new List<InputDirection>();

		m_currentBeat = 0;
		m_lastBeat = -1;

		Game.PlayerInput.eventCommandLeft.AddListener(() => OnCommandPressed(InputDirection.Left));
		Game.PlayerInput.eventCommandRight.AddListener(() => OnCommandPressed(InputDirection.Right));
		Game.PlayerInput.eventCommandUp.AddListener(() => OnCommandPressed(InputDirection.Up));
		Game.PlayerInput.eventCommandDown.AddListener(() => OnCommandPressed(InputDirection.Down));
	}

	private void OnCommandPressed(InputDirection direction) {
		m_currentBeat = m_beatManager.CurrentBeat;
		if (m_beatManager.IsOnTime() && m_currentBeat != m_lastBeat) {
			Debug.Log(m_currentBeat+": "+direction);
			m_currentCombo.Add(direction);
			if (m_currentCombo.Count == 4) {
				EvaluateCombo();
			}
		} else {
			Debug.Log("dropped");
			DropCombo();
		}
		m_lastBeat = m_beatManager.CurrentBeat;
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
		m_currentCombo.Clear();
		//TODO:Combo Dropped Event?
	}
}
