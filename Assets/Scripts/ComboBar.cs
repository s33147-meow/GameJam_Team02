using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ComboBar : MonoBehaviour {

	public Image[] m_icons = new Image[4];


	public void FillIcons(List<ComboManager.InputDirection> directions) {
		for (int i = 0; i < m_icons.Length; ++i) {
			switch (directions[i]) {
				case ComboManager.InputDirection.Left:
					m_icons[i].sprite = Game.ComboManager.leftIcon;
					break;
				case ComboManager.InputDirection.Right:
					m_icons[i].sprite = Game.ComboManager.rightIcon;
					break;
				case ComboManager.InputDirection.Up:
					m_icons[i].sprite = Game.ComboManager.upIcon;
					break;
				case ComboManager.InputDirection.Down:
					m_icons[i].sprite = Game.ComboManager.downIcon;
					break;
				case ComboManager.InputDirection.Pause:
					m_icons[i].sprite = Game.ComboManager.pauseIcon;
					break;
			}
		}
	}



}
