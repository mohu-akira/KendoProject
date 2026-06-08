using UnityEngine;
using System.Collections.Generic;

public class AudioPlay : Singleton<AudioPlay>
{

	[SerializeField] public List<AudioClip> audio;
	[SerializeField] AudioSource audioSource;



	void SoundEffectHusuma()
	{
		audioSource.pitch = 2.0f;
		audioSource.Stop();
		audioSource.PlayOneShot(audio[0]);
	}

	void BGMPlay()
	{
		audioSource.pitch = 1.0f;
		audioSource.Play();
	}

	public void SoundEffectPlaying(AudioClip soundEffect)
	{
		audioSource.PlayOneShot(soundEffect);
	}

}
