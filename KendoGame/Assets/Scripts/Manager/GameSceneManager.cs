using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameSceneManager :Singleton<GameSceneManager>
{
	string nextScene;

	public void StartScenes(string SceneName)
	{
		nextScene = SceneName;
		FadeManager.Instance.FadeOut(FadeEnd);
	}


	public void FadeEnd()
	{
		SceneManager.LoadScene(nextScene);
		nextScene = "";
	}


	public void EndGame()
	{
#if UNITY_EDITOR
		UnityEditor.EditorApplication.isPlaying = false;//ゲームプレイ終了
#else
    Application.Quit();//ゲームプレイ終了
#endif
	}
}
