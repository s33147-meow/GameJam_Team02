using UnityEngine;
using UnityEngine.SceneManagement;

public class ENDGAME : MonoBehaviour
{
	public void GET_OUT() {
		Debug.Log("ENDGAME: GET_OUT");
		SceneManager.LoadScene("MainMenu");
	}
}
