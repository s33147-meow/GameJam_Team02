using LitMotion;
using UnityEngine;
using UnityEngine.EventSystems;

public class HoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
	[SerializeField] private float hoverValue = 1.05f;
	[SerializeField] private float rotValue = 30;

	public void OnPointerEnter(PointerEventData pointerEventData) {
		LMotion.Create(1f, hoverValue, 0.2f).Bind(x => GetComponent<RectTransform>().localScale = Vector3.one * x).AddTo(gameObject);
		LMotion.Create(0.0f, rotValue, 0.2f).Bind(x => GetComponent<RectTransform>().localRotation = Quaternion.Euler(0,0,x)).AddTo(gameObject);
	}


	public void OnPointerExit(PointerEventData pointerEventData)
	{
		LMotion.Create( hoverValue,1f, 0.2f).Bind(x => GetComponent<RectTransform>().localScale = Vector3.one * x).AddTo(gameObject);
		LMotion.Create(rotValue,0 , 0.2f).Bind(x => GetComponent<RectTransform>().localRotation = Quaternion.Euler(0,0,x)).AddTo(gameObject);
	}
}
