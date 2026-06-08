using UnityEngine;
using TMPro;

public class ScoreText : MonoBehaviour
{
	private TMP_Text scoreText;
	private void Start()
	{
		scoreText = GetComponent<TMP_Text>();
	}

	private void Update()
	{
		scoreText.text = "“¾“_ : " + ScoreManager.Instance.score;
	}

}
