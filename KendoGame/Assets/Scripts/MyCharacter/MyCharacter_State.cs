using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;
using Unity.VectorGraphics;
using UnityEngine.UI;

public class MyCharacter_State : Singleton<MyCharacter_State>
{
	public int hp = 3;
	private int minHP = 0;
	[SerializeField]private TMP_Text playerHPText;
	public bool isGameOver;
	[SerializeField] private Animator animator;
	[SerializeField] private Image image;

	void Start()
	{
		image.enabled = false;
		isGameOver = false;
	}

	void Update()
	{
		playerHPText.text = "残り体力" + hp;
		if(isGameOver)
			return;
		if(hp <= minHP)
		{
			GameOver();
		}
		
	}


	public void TakeDamage()
	{
		hp -= 1;
	}


	void GameOver()
	{
		isGameOver = true;
		Debug.Log("死んだ");
		//カーソル非表示
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
		

		StartCoroutine(GameOverText());
	}

	IEnumerator GameOverText()
	{
		image.enabled = true;
		AudioPlay.Instance.SoundEffectPlaying(AudioPlay.Instance.audio[3]);
		AudioPlay.Instance.SoundEffectPlaying(AudioPlay.Instance.audio[4]);
		animator.Play("GameOverAnimation");
		yield return new WaitForSeconds(1.5f);
		StartCoroutine(GameOverScene());
	}

	IEnumerator GameOverScene()
	{
		
		//FadeManager.Instance.FadeOut(GameSceneManager.Instance.FadeEnd);
		yield return new WaitForSeconds(1.0f);
		ScoreManager.Instance.ResetScore();
		GameSceneManager.Instance.StartScenes("Result");
	}

}
