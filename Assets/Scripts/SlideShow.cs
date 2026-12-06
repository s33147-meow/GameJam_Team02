using UnityEngine;
using UnityEngine.Events;

public class SlideShow : MonoBehaviour
{

   public GameObject[] slides = new GameObject[2];

	private int slideIndex = 0;
	[SerializeField] bool	startShowOnStart = true;


	public UnityEvent onStart= new UnityEvent();
	public UnityEvent onEnd= new UnityEvent();

	void Start() {
		if (startShowOnStart) {
			StartSlideShow();

		}
	}

	private void OnEnable() {
		Game.PlayerInput.eventCommandDown.AddListener(() => NextSlide());
	}

	public void StartSlideShow()
	{
		//Time.timeScale = 0;
		slideIndex = 0;
		foreach (var slide in slides)
		{
			slide.gameObject.SetActive(false);
		}
		slides[slideIndex].SetActive(true);
		onStart.Invoke();

	}


	public void NextSlide() {
		if(!gameObject.activeSelf) return;

		slideIndex++;
		if (slideIndex >= slides.Length) {
				endSlideShow();
		}

		foreach (var slide in slides)
		{
			slide.gameObject.SetActive(false);
		}
		slides[slideIndex].SetActive(true);
	}

	public void endSlideShow() {
		//Time.timeScale = 1;
		foreach (var slide in slides)
		{
			slide.SetActive(false);
		}
		this.gameObject.SetActive(false);
		onEnd.Invoke();
	}
}
