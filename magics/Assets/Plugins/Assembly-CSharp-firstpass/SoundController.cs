using UnityEngine;

public class SoundController : MonoBehaviour
{
	public AudioClip[] _audioClips;

	public int _audioChannels;

	public float _masterVol;

	public float _soundVol;

	public float _musicVol;

	public bool _linearRollOff;

	public AudioSource[] channels;

	public int channel;

	public AudioSource[] _musicChannels;

	public int _musicChannel;

	private float _currentMusicVol;

	private float _fadeTo;

	public static SoundController instance;

	public void OnApplicationQuit()
	{
	}

	public void Start()
	{
	}

	public void StopMusic(bool fade)
	{
	}

	public void FadeUpMusic()
	{
	}

	public void FadeDownMusic()
	{
	}

	public void UpdateMusicVolume()
	{
	}

	public void AddChannels()
	{
	}

	public void PlayMusic(AudioClip clip, float volume, float pitch, bool fade)
	{
	}

	public void Play(int audioClipIndex, float volume, float pitch)
	{
	}

	public void Play(AudioClip clip, float volume, float pitch, Vector3 position)
	{
	}

	public void Play(AudioClip clip, float volume, float pitch)
	{
	}

	public void StopAll()
	{
	}
}
