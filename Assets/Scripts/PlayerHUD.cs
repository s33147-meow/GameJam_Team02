using UnityEngine;

public class PlayerHUD : MonoBehaviour {

	[SerializeField] private ComboDisplay m_comboDisplay;
	public ComboDisplay ComboDisplay => m_comboDisplay;

	[SerializeField] private BeatBar m_beatBar;
	public BeatBar BeatBar => m_beatBar;

}
