using System;
using LitMotion;
using UnityEngine;
using UnityEngine.UI;

public class BreakableHealthBar : MonoBehaviour
{
	[SerializeField] private Image healthBar;
	[SerializeField] private float timeOffset = 0.5f;
	[SerializeField] private Image healthBackgroundBar;


	private float healthVisTimer = 5f;

	public void Start() {
		healthVisTimer = 0f;
		healthBackgroundBar.gameObject.SetActive(false);
	}

	public void HealthChanged(float healthProc) {
		LMotion.Create(healthBar.fillAmount, healthProc, timeOffset).Bind(x => healthBar.fillAmount = x)
			.AddTo(gameObject);

		healthBackgroundBar.gameObject.SetActive(true);
		healthVisTimer = 5f;
	}


	private void Update() {
		if (healthVisTimer > 0) {
			healthVisTimer -= Time.deltaTime;
			if (healthVisTimer <= 0) {
				healthBackgroundBar.gameObject.SetActive(false);
			}
		}
	}
}
