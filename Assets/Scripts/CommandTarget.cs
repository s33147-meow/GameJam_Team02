using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;




public  class  CommandTarget: MonoBehaviour
{

    public List<ComboManager.InputDirection> requiredCombo;
	public Command command;


    [SerializeField] private ComboBar comboBar;

    public UnityEvent<Player> OnCommandTriggered = new UnityEvent<Player>();


    public void Awake() {
	    command =  new Command(requiredCombo,this);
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
