
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FadeManager : Singleton<FadeManager>
{

	[SerializeField] private Animator animator;
	Action callback;
	bool fSkipFlag = false;
	[SerializeField] AudioSource audioSource;

	void Start()
	{
		DontDestroyOnLoad(gameObject);
		FadeIn(callback);
	}

	private void Update()
	{
		if(fSkipFlag)
		{
			fSkipFlag = false;
			return;
		}
		if(animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.9f)
		{
			if(callback != null)
			{
				callback();
				callback = null;
			}
		}
	}

	private void OnEnable()
	{
		SceneManager.sceneLoaded += OnFade;
	}
	private void OnDisable()
	{
		SceneManager.sceneLoaded -= OnFade;
	}

	void OnFade(Scene scene,LoadSceneMode mode)
	{
		FadeIn(callback);
	}

	public void FadeIn(Action _callback)
	{

		fSkipFlag = true;
		callback = _callback;
		animator.Play("FadeInAnimation");
	}


	public void FadeOut(Action _callback)
	{
		
		fSkipFlag = true;
		callback = _callback;
		animator.Play("FadeOutAnimation");
	}
}
