using System;
using LitMotion;
using UnityEngine;

public class BreakableObject : MonoBehaviour {
	[SerializeField] private int maxHealth = 200;

	public int m_currentHealth;
	public int CurrentHealth => m_currentHealth;

    [SerializeField] private BreakableHealthBar healthBar;

	[SerializeField] private SpriteRenderer spriteRenderer;
	Material material;
	Vector3 orgScale;


	private void Start() {
		m_currentHealth = maxHealth;
		material = spriteRenderer.material;
		orgScale = spriteRenderer.transform.localScale;
	}

	public void TakeDamage(int amount)
	{
		m_currentHealth -= amount;
		healthBar.HealthChanged((m_currentHealth/(float)maxHealth));



		HitEffect();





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

	void HitEffect()
	{
		LMotion.Create(0.0f, 1.0f, 0.02f).WithOnComplete
		(()=>LMotion.Create(1.0f, 0.0f, 0.01f).Bind(x => {
			material.SetFloat("_FlashFactor", x);
		})).Bind(x => {
			material.SetFloat("_FlashFactor", x);
		});

		LMotion.Create(1.0f, 1.1f, 0.02f).WithOnComplete
		(()=>LMotion.Create(1.1f, 1.0f, 0.01f).Bind(x => {
			spriteRenderer.transform.localScale = orgScale * x;
		})).Bind(x => {
			spriteRenderer.transform.localScale = orgScale * x;
		});
	}
}
