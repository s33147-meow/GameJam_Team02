using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public enum TargetType
{
	bobj,
	person,
}


public  class  CommandTarget: MonoBehaviour
{

    public List<ComboManager.InputDirection> requiredCombo;	
	private Command m_command;
    public Command Command => m_command;

    [SerializeField] private ComboBar comboBar;

    public UnityEvent<Player> OnCommandTriggered = new UnityEvent<Player>();


    public void Awake() {
	    m_command =  new Command(requiredCombo,this);
	    comboBar.FillIcons(requiredCombo);
	    comboBar.gameObject.SetActive(false);
    }

    public void ShowIconBar() {
	    comboBar.gameObject.SetActive(true);
    }

    public void HideIconBar() {
	    comboBar.gameObject.SetActive(false);
    }

    public void TriggerCommand(Player player) {
	    OnCommandTriggered.Invoke(player);
    }
}
