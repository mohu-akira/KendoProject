using UnityEngine;
using TMPro;

public class ResultManager : MonoBehaviour
{
	[SerializeField] private TMP_Text scoreText;
	[SerializeField] private TMP_Text rankText;
	[SerializeField] private TMP_Text killcountText;
	private int score;
	private int killcount;

	private void Start()
	{
		score = ScoreManager.Instance.lastScore;
		killcount = ScoreManager.Instance.lastKillCount;
		scoreText.text = "得点 : " + score;
		killcountText.text = "討伐数: " + killcount;
		Rank();
	}



	public void Rank()
	{
		switch(score)
		{
			case >= 999:
				rankText.text = "幻の十段";
				break;
			case >= 900:
				rankText.text = "九段";
				break;
			case >= 800:
				rankText.text = "八段";
				break;
			case >= 700:
				rankText.text = "七段";
				break;
			case >= 600:
				rankText.text = "六段";
				break;
			case >= 500:
				rankText.text = "五段";
				break;
			case >= 400:
				rankText.text = "四段";
				break;
			case >= 300:
				rankText.text = "三段";
				break;
			case >= 200:
				rankText.text = "二段";
				break;
			case >= 100:
				rankText.text = "初段";
				break;
			default:
				rankText.text = "初心者";
				break;
		}
	}
	
}
