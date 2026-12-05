using System.Runtime.Serialization;
using System.Security;
using UnityEngine;

public class Game : MonoBehaviour
{
	private static Game m_instance;
	public static Game Instance => m_instance;

	public bool Exists => m_instance != null;

	[SerializeField] private BeatManager m_beatManager;
	public static BeatManager BeatManager => m_instance.m_beatManager;
	[SerializeField] private ComboManager m_comboManager;
	public static ComboManager ComboManager => m_instance.m_comboManager;

	[SerializeField] private PlayerInput m_playerInput;
	public static PlayerInput PlayerInput => m_instance.m_playerInput;

	[SerializeField] private TextIndicator m_textIndicator;
	public static TextIndicator TextIndicator => m_instance.m_textIndicator;

	private void Awake() {
		if (m_instance != null) {
			Destroy(gameObject);
			return;
		}

		m_instance = this;
	}
}
