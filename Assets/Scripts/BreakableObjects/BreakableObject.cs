using LitMotion;
using LitMotion.Extensions;
using SaintsField.Playa;
using UnityEngine;

public class BreakableObject : MonoBehaviour {
    [SerializeField] private BreakableHealthBar m_healthBar;

	[SerializeField] private int m_maxHealth = 200;
	[SerializeField] private float m_maxAttackRange = 2f;
	[SerializeField] private int m_currentHealth;
	[SerializeField] private bool m_isDestroyed = false;
	[SerializeField] private SpriteRenderer m_spriteRenderer;

	[SerializeField] private float m_power = 10;

	[SerializeField] private CommandTarget m_commandTarget;

	[SerializeField] private Sprite m_evilSprite, m_brokenSprite;

	public float MaxAttackRange => m_maxAttackRange;

	private Material m_material;
	private Vector3 m_orgScale;

	[ShowInInspector] public int CurrentHealth => m_currentHealth;
	public bool IsDestroyed => m_isDestroyed;

	private void Start() {
		m_currentHealth = m_maxHealth;
		m_material = m_spriteRenderer.material;
		m_orgScale = m_spriteRenderer.transform.localScale;

		if(m_isDestroyed) m_spriteRenderer.sprite = m_brokenSprite;
		else m_spriteRenderer.sprite = m_evilSprite;
	}

	public virtual void TakeDamage(int amount) {
		m_currentHealth -= amount;
		m_healthBar.HealthChanged(m_currentHealth / (float)m_maxHealth);

		HitEffect();

		if (m_currentHealth <= 0) {
			m_currentHealth = 0;
			DestroyObject();
		}
	}

	protected virtual void DestroyObject() {
		m_isDestroyed = true;
		m_healthBar.gameObject.SetActive(false);
		m_spriteRenderer.sprite = m_brokenSprite;
		m_commandTarget.enabled = false;
		gameObject.layer = LayerMask.NameToLayer("Wall");

		Game.UnitController.FuelPower(m_power);
	}

	protected virtual void HitEffect(float scale = 1f) {
		LMotion.Create(0.0f, 1.0f, 0.06f)
			.WithLoops(2, LoopType.Yoyo)
			.Bind(x => {
				m_material.SetFloat("_FlashFactor", x);
			});

		LMotion.Create(1.0f, 1.1f * scale, 0.06f)
			.WithLoops(2, LoopType.Yoyo)
			.Bind(x => {
				m_spriteRenderer.transform.localScale = m_orgScale * x;
			});
	}

	public void Provoke(Player player) {
		LMotion.Create(1.0f, 1.3f, 0.1f)
			.WithLoops(2, LoopType.Yoyo)
			.Bind(x => {
				m_spriteRenderer.transform.localScale = m_orgScale * x;
			});

		player.DoAttack(this);
	}
}
