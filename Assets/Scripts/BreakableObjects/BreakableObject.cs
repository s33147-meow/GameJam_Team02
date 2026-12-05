using UnityEngine;

public class BreakableObject : MonoBehaviour {
	[SerializeField] private int maxHealth = 200;

	private int m_currentHealth;
	public int CurrentHealth => m_currentHealth;


	public void TakeDamage(int amount)
	{
		m_currentHealth -= amount;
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
