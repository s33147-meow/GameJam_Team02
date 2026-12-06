using System;
using System.Collections.Generic;
using SaintsField.Playa;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class PlayerComboUI : MonoBehaviour {
	private List<ComboManager.InputDirection> m_currentCombo => Game.ComboManager.CurrentComboList;

	[SerializeField] private float m_distFromPlayer;
	[SerializeField] private float m_horizontalOffset;

	[SerializeField] private GameObject m_leftDirection;
	[SerializeField] private GameObject m_rightDirection;
	[SerializeField] private GameObject m_upDirection;
	[SerializeField] private GameObject m_downDirection;

	[SerializeField] private GameObject m_popUpHolder;
	[ShowInInspector]private int holderChildCount => m_popUpHolder.transform.childCount;
	[ShowInInspector]private int comboCount => Game.ComboManager.ComboSize;

	private void Update() {
		if (comboCount != holderChildCount) {
			if (comboCount > holderChildCount) {
				while (comboCount > holderChildCount) {
					var direction = m_currentCombo[holderChildCount];
					GameObject child;
					//Debug.Log(direction);
					switch (direction) {
						case ComboManager.InputDirection.Left:
							child = Instantiate(m_rightDirection,m_popUpHolder.transform, false);
							break;
						case ComboManager.InputDirection.Right:
							child = Instantiate(m_rightDirection,m_popUpHolder.transform, false);
							break;
						case ComboManager.InputDirection.Up:
							child = Instantiate(m_upDirection,m_popUpHolder.transform, false);
							break;
						case ComboManager.InputDirection.Down:
							child = Instantiate(m_downDirection,m_popUpHolder.transform, false);
							break;
						default:
							child = Instantiate(m_leftDirection,m_popUpHolder.transform, false);
							break;
					}
					child.transform.position = new Vector3(m_popUpHolder.transform.position.x -m_distFromPlayer/(holderChildCount-1), m_popUpHolder.transform.position.y - m_horizontalOffset, 0);
				}
			}
			if (comboCount < holderChildCount) {
				foreach (Transform child in m_popUpHolder.transform) {
					Destroy(child.gameObject);
				}
			}
		}
	}
}
