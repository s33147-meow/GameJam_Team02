using System;
using LitMotion;
using LitMotion.Extensions;
using UnityEngine;
using UnityEngine.UI;

public class BeatBar : MonoBehaviour {
	[SerializeField] private float m_minFill;
	[SerializeField] private float m_maxFill;
	[SerializeField] private float m_fill = 0;

	private Vector3 m_orgPos;
	private Vector3 m_orgScale;

	[SerializeField] private Sprite[] m_sprites;
	[SerializeField] private Image m_img;

	private void Start() {
		m_orgPos = m_img.transform.localPosition;
		m_orgScale = m_img.transform.localScale;
	}

	public void SetFill(float n) {
		m_fill = n;
	}

	private void Update() {
		int d = Mathf.FloorToInt((float)(Game.BeatManager.CurrentBeatProgress) * m_sprites.Length);
		m_img.sprite = m_sprites[Math.Clamp(d, 0, m_sprites.Length)];
		m_img.transform.localPosition = new Vector3(Mathf.Lerp(m_minFill, m_maxFill, m_fill), m_orgPos.y, m_orgPos.z);
	}

	public void Bop(float val = 0f) {
		// LMotion.Shake.Create(m_orgScale, m_orgScale * 1.1f, 0.2f)
		// 	.BindToLocalScale(m_img.transform);
	}
}
