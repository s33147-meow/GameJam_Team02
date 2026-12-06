using UnityEngine;
using UnityEngine.UI;

public class BeatBar : MonoBehaviour {
	[SerializeField] private float m_maxFill;
	private float m_fill = 0;


	[SerializeField] private Sprite[] m_sprites;
	[SerializeField] private Image m_img;

	private void Update() {
		m_img.sprite = m_sprites[Mathf.FloorToInt((float)(Game.BeatManager.CurrentBeatProgress) * m_sprites.Length)];
	}
}
