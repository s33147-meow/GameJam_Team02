using LitMotion;
using LitMotion.Extensions;
using UnityEngine;
using UnityEngine.UI;

public class ComboDisplay : MonoBehaviour {


	private int index = 0;
	public Image[]	m_images = new Image[4];

	private Vector3 m_orgScale;

	void Start() {
		m_orgScale = m_images[0].transform.parent.localScale;
		ResetBar();
	}

	public void AdvanceCombo(ComboManager.InputDirection direction) {
		Image a = m_images[index];
		a.gameObject.SetActive(true);
		switch (direction) {
			case ComboManager.InputDirection.Left:
				a.sprite = Game.ComboManager.leftIcon;
				break;
			case ComboManager.InputDirection.Right:
				a.sprite = Game.ComboManager.rightIcon;
				break;
			case ComboManager.InputDirection.Up:
				a.sprite = Game.ComboManager.upIcon;
				break;
			case ComboManager.InputDirection.Down:
				a.sprite = Game.ComboManager.downIcon;
				break;
			case ComboManager.InputDirection.Pause:
				a.sprite = Game.ComboManager.pauseIcon;
				break;
		}

		index++;
	}

	public void ApplyBar() {
		index = 0;
		foreach (var image in m_images) {
			image.gameObject.SetActive(false);
		}

		LMotion.Create(1.0f, 1.1f, 0.1f)
				.WithLoops(2, LoopType.Yoyo)
				.Bind(x => {
					m_images[0].transform.parent.localScale = m_orgScale * x;
				});
	}

	public void ResetBar() {
		index = 0;
		foreach (var image in m_images) {
			image.gameObject.SetActive(false);
		}

		LMotion.Shake.Create(Vector3.zero, new Vector3(40f, 40f, 0f), 0.5f)
			.BindToLocalPosition(m_images[0].transform.parent);
	}

	public void InsertInput(ComboManager.InputDirection direction) {
		AdvanceCombo(direction);
	}




}
