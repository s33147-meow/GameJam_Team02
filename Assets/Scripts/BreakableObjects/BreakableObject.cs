using LitMotion;
using SaintsField.Playa;
using UnityEngine;

public class BreakableObject : MonoBehaviour {
    [SerializeField] private BreakableHealthBar m_healthBar;

	[SerializeField] private int m_maxHealth = 200;
	[SerializeField] private int m_currentHealth;
	[SerializeField] private bool m_isDestroyed = false;
	[SerializeField] private SpriteRenderer spriteRenderer;

	private Material m_material;
	private Vector3 m_orgScale;

	[ShowInInspector] public int CurrentHealth => m_currentHealth;
	public bool IsDestroyed => m_isDestroyed;

	private void Start() {
		m_currentHealth = m_maxHealth;
		m_material = spriteRenderer.material;
		m_orgScale = spriteRenderer.transform.localScale;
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
		gameObject.SetActive(false);
		m_isDestroyed = true;
	}

	protected virtual void HitEffect() {
		LMotion.Create(0.0f, 1.0f, 0.06f)
			.WithLoops(2, LoopType.Yoyo)
			.Bind(x => {
				m_material.SetFloat("_FlashFactor", x);
			});

		LMotion.Create(1.0f, 1.1f, 0.06f)
			.WithLoops(2, LoopType.Yoyo)
			.Bind(x => {
				spriteRenderer.transform.localScale = m_orgScale * x;
			});
		// LMotion.Create(0.0f, 1.0f, 0.02f).WithOnComplete
		// 	(() => LMotion.Create(1.0f, 0.0f, 0.01f).Bind(x => {
		// 		m_material.SetFloat("_FlashFactor", x);
		// 	})).Bind(x => {
		// 		m_material.SetFloat("_FlashFactor", x);
		// });

		// LMotion.Create(1.0f, 1.1f, 0.02f).WithOnComplete
		// 	(()=>LMotion.Create(1.1f, 1.0f, 0.01f).Bind(x => {
		// 	})).Bind(x => {
		// 		spriteRenderer.transform.localScale = m_orgScale * x;
		// });
	}
}
