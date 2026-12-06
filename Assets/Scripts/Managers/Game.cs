using UnityEngine;

public class Game : MonoBehaviour {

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

	[SerializeField] private Player m_player;
	public static Player Player => m_instance.m_player;

	[SerializeField] private UnitController m_unitController;
	public static UnitController UnitController => m_instance.m_unitController;

	[SerializeField] private MusicManager m_musicManager;
	public static MusicManager MusicManager => m_instance.m_musicManager;

	[SerializeField] private PlayerHUD m_playerHUD;
	public static PlayerHUD PlayerHUD => m_instance.m_playerHUD;

	private void Awake() {
		if (m_instance != null) {
			Destroy(gameObject);
			return;
		}

		m_instance = this;
	}
}
