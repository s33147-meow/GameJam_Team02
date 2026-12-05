using SaintsField.Playa;
using UnityEngine;

public class BreakableObject : MonoBehaviour {
    [SerializeField] private BreakableHealthBar m_healthBar;

	[SerializeField] private int m_maxHealth = 200;
	[SerializeField] private int m_currentHealth;
	[SerializeField] private bool m_isDestroyed = false;

	[ShowInInspector] public int CurrentHealth => m_currentHealth;
	public bool IsDestroyed => m_isDestroyed;

	private void Start() {
		m_currentHealth = m_maxHealth;
	}

	public void TakeDamage(int amount) {
		m_currentHealth -= amount;
		m_healthBar.HealthChanged(m_currentHealth / (float)m_maxHealth);

		if (m_currentHealth <= 0) {
			m_currentHealth = 0;
			DestroyObject();
		}
	}

	public void DestroyObject() {
		gameObject.SetActive(false);
		m_isDestroyed = true;
	}
}
