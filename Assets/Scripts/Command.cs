using System.Collections.Generic;
using System.Linq;
using UnityEngine;



public class Command {

	private List<ComboManager.InputDirection> m_requiredCombo;

	public List<ComboManager.InputDirection> RequiredCombo => m_requiredCombo;

	public CommandTarget target;

	public Command(List<ComboManager.InputDirection > requiredCombo,CommandTarget target) {
		m_requiredCombo = requiredCombo;
		this.target = target;
	}

	public bool EvaluateCommand(List<ComboManager.InputDirection> inputList) {
		if (m_requiredCombo.Count != 4) {
			Debug.LogError("Command required combo count is 4");
		}
		return inputList.SequenceEqual(m_requiredCombo);
	}


	}
