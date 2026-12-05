using System;
using UnityEngine;

public class BreakableObject : MonoBehaviour {
	[SerializeField] private int maxHealth = 200;

	public int m_currentHealth;
	public int CurrentHealth => m_currentHealth;

    [SerializeField] private BreakableHealthBar healthBar;




	private void Start() {
		m_currentHealth = maxHealth;
	}

	public void TakeDamage(int amount)
	{
		m_currentHealth -= amount;
		healthBar.HealthChanged((m_currentHealth/(float)maxHealth));
		if (m_currentHealth <= 0)
		{
			m_currentHealth = 0;


			DestroyObject();
		}
	}

	public void DestroyObject()
	{
		Destroy(gameObject);
	}
}
