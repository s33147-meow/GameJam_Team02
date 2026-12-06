using LitMotion;
using SaintsField;
using Sound;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour {



	[SerializeField] private ClipSex m_audioClip;
	[SerializeField] private float hoverValue;
	[SerializeField] private GameObject m_creditsScreen;

	[Header("Buttons")]
	[SerializeField] private Button startButton;

	[SerializeField] private Button creditsButton;

	[SerializeField] private Button exitButton;





	public void Start() {
		startButton.onClick.AddListener(LoadGameScene);
	}


	public void LoadGameScene() {
		m_audioClip.Play(transform.position);
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
	}

	public void SwapCreditsVisibility() {
		m_creditsScreen.SetActive(!m_creditsScreen.activeSelf);
	}

	public void QuitGane() {
		Application.Quit();
	}


}
