using UnityEngine;
using UnityEngine.UI;

public class ComboDisplay : MonoBehaviour {


	private int index = 0;
	public Image[]	m_images = new Image[4];


	void Start() {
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


	public void ResetBar() {
		index = 0;
		foreach (var image in m_images)
		{
			image.gameObject.SetActive(false);
		}
	}

	public void InsertInput(ComboManager.InputDirection direction) {
		AdvanceCombo(direction);
	}




}
