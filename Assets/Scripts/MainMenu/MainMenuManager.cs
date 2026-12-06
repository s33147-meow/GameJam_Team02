using LitMotion;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour {
	[SerializeField] private SceneAsset gameScene;


	[Header("Buttons")]
	[SerializeField] private Button startButton;

	[SerializeField] private Button creditsButton;

	[SerializeField] private Button exitButton;


	[SerializeField] private float hoverValue;


	public void Start()
	{
		startButton.onClick.AddListener(LoadGameScene);
	}


	void LoadGameScene()
	{
		SceneManager.LoadScene(gameScene.name);
	}


}
