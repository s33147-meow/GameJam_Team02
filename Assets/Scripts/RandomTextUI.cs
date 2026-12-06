using System;
using LitMotion;
using LitMotion.Extensions;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class RandomTextUI : MonoBehaviour
{
	public static RandomTextUI instance;

    public string[] texts;
    [SerializeField] private GameObject textPrefab = null;

    [Header("Text Options")]
    [SerializeField] private float speed;

    [SerializeField] private float strength;
    [SerializeField] private float lingeringTime;
    [SerializeField] private float  fadeoutTime;


    public void Start() {

	    if (instance == null) {
		    instance = this;
	    }
    }


    public void RandomText(Vector3 pos) {
	    GameObject canvas = Instantiate(textPrefab, transform.position, Quaternion.identity);
	    TextMeshProUGUI textField =  canvas.GetComponentInChildren<TextMeshProUGUI>();
	    textField.text = texts[Random.Range(0, texts.Length)];

	    Vector2 randomOffset = new Vector2(Random.Range(-1.0f, 1.0f), Random.Range(-1.0f, 1.0f)) * strength;
	    Debug.Log(randomOffset);

	    LMotion.Create(0.5f, 1.2f, speed).Bind(x => {
		    canvas.transform.localScale = Vector2.one*0.005f* x;

	    }).AddTo(canvas);

    }
}
