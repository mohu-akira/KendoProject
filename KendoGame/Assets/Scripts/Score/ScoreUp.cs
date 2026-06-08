using TMPro;
using UnityEngine;
using System.Collections;

public class ScoreUp : MonoBehaviour
{
	[SerializeField]private float speed = 20.0f;
	[SerializeField] private float duration = 1.0f;
	private TMP_Text scoreUpText;
	private Vector3 textStartPosition;
	private float timer = 0f;

	void Start()
	{
		scoreUpText = GetComponent<TMP_Text>();
		textStartPosition = scoreUpText.transform.position;
	}

	void Update()
	{
		if(scoreUpText.enabled == true)
		{
			//テキストを上に移動させる
			scoreUpText.transform.position += new Vector3(0, speed * Time.deltaTime, 0);
			timer += Time.deltaTime;
			//徐々に透明にしていく
			float alpha = Mathf.Lerp(1.0f, 0.0f, timer / duration);
			//テキストの透明度に適応
			scoreUpText.alpha = alpha;
		}
		else if(scoreUpText.enabled == false)
		{
			//次の表示のためにリセット
			//透明度をもとに戻す
			timer = 0f;
			scoreUpText.alpha = 0f;
			//最初の位置に戻す
			scoreUpText.transform.position = textStartPosition;
		}
	}



}
