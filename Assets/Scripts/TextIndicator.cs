using UnityEngine;
using LitMotion;
using LitMotion.Extensions;

public class TextIndicator : MonoBehaviour {
	[SerializeField] private GameObject m_textIndicator;

	public enum Effect {
		Throw,
		Drop,
		Pop
	}

	public void Indicate(Vector3 position, string text, float duration = 0.8f, Effect effect = Effect.Drop) {
		var indicator = Instantiate(m_textIndicator);
		indicator.transform.position = position;
		indicator.GetComponent<TMPro.TextMeshPro>().SetText(text);
		var initialPos = indicator.transform.position;
		LMotion.Create(0f, 1f, duration)
			.WithOnComplete(() => Destroy(indicator))
			.Bind(x => {
				indicator.transform.position = initialPos + Vector3.up * x;
				indicator.transform.localScale = Vector3.one * (1 - x);
			});
	}
}
