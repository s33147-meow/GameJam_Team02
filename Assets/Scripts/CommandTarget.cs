using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CommandTarget: MonoBehaviour {
    public List<ComboManager.InputDirection> requiredCombo;
	public Command command;

    [SerializeField] private ComboBar m_comboBar;

    public UnityEvent<Player> OnCommandTriggered = new UnityEvent<Player>();

    public void Awake() {
	    command = new Command(requiredCombo, this);
	    m_comboBar.FillIcons(requiredCombo);
	    m_comboBar.gameObject.SetActive(false);
    }

	private void OnDisable() {
		m_comboBar.gameObject.SetActive(false);
	}

    public void ShowIconBar() {
	    m_comboBar.gameObject.SetActive(true);
    }

    public void HideIconBar() {
	    m_comboBar.gameObject.SetActive(false);
    }

    public void TriggerCommand(Player player) {
	    OnCommandTriggered.Invoke(player);
    }


}
