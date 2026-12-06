using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "Command", menuName = "Scriptable Objects/Command")]

public class Command : ScriptableObject {
	public enum CommandName {
		Attack,
		Gather,
	}
	[SerializeField] private List<ComboManager.InputDirection> m_requiredCombo;
	public List<ComboManager.InputDirection> RequiredCombo => m_requiredCombo;
	public CommandName resultCommand;

	public bool EvaluateCommand(List<ComboManager.InputDirection> inputList) {
		if (m_requiredCombo.Count != 5) {
			Debug.LogError("Command required combo count is 4");
		}
		return inputList.SequenceEqual(m_requiredCombo);
	}
}
