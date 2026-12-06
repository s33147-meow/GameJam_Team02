using LitMotion;
using SaintsField;
using Sound;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour {
	[SerializeField] private SceneReference gameScene;


	[SerializeField] private ClipSex m_audioClip;

	[Header("Buttons")]
	[SerializeField] private Button startButton;

	[SerializeField] private Button creditsButton;

	[SerializeField] private Button exitButton;


	[SerializeField] private float hoverValue;


	public void Start() {
		startButton.onClick.AddListener(LoadGameScene);
	}


	void LoadGameScene() {
		m_audioClip.Play(transform.position);
		//SceneManager.LoadScene(gameScene.name);
	}


}
