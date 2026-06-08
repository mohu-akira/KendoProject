using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager :Singleton<ScoreManager>
{
	public int killCount = 0;
	public int score = 0;
	public int lastScore = 0;
	public int lastKillCount = 0;

	void Start()
	{
		DontDestroyOnLoad(this.gameObject);
		ResetScore();
	}

	public void AddScore(int value,int killValue)
	{
		killCount += killValue;
		score += value;
	}

	public void ResetScore()
	{
		lastScore = score;
		lastKillCount = killCount;
		killCount = 0;
		score = 0;
	}

}
