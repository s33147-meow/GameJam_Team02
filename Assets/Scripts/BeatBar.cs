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

	[SerializeField] private Sprite[] m_sprites;
	[SerializeField] private Image m_img;

	private void Start() {
		m_orgPos = m_img.transform.localPosition;
	}

	public void SetFill(float n) {
		m_fill = n;
	}

	private void Update() {
		m_img.sprite = m_sprites[Mathf.FloorToInt((float)(Game.BeatManager.CurrentBeatProgress) * m_sprites.Length)];
		m_img.transform.localPosition = new Vector3(Mathf.Lerp(m_minFill, m_maxFill, m_fill), m_orgPos.y, m_orgPos.z);
	}

	public void Bop(float val = 0f) {
		LMotion.Punch.Create(Vector3.one, Vector3.one * 1.5f, 0.3f)
			.BindToTransformLocalScale(m_img.transform);
	}
}
