using System;
using System.Collections.Generic;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;
using UnityEngine;
using UnityEngine.Audio;

namespace Modules.Contexts.Application.Sound.Scripts
{
	// Token: 0x02000B60 RID: 2912
	public class SoundService : MonoBehaviour, IService, IInitializable, IDisposable
	{
		// Token: 0x060063FA RID: 25594 RVA: 0x00020864 File Offset: 0x0001EA64
		public void Initialize()
		{
		}

		// Token: 0x060063FB RID: 25595 RVA: 0x00020866 File Offset: 0x0001EA66
		private void OnSoundEffectPreferenceChanged(bool isOn)
		{
		}

		// Token: 0x060063FC RID: 25596 RVA: 0x00020868 File Offset: 0x0001EA68
		private void OnMusicPreferenceChanged(bool isOn)
		{
		}

		// Token: 0x060063FD RID: 25597 RVA: 0x0002086A File Offset: 0x0001EA6A
		public bool GetSoundEffectPreference()
		{
			return false;
		}

		// Token: 0x060063FE RID: 25598 RVA: 0x0002086D File Offset: 0x0001EA6D
		public bool GetMusicPreference()
		{
			return false;
		}

		// Token: 0x060063FF RID: 25599 RVA: 0x0002AA74 File Offset: 0x00028C74
		private SoundType GetRandomSoundForPouring(int pourAmount)
		{
			return SoundType.None;
		}

		// Token: 0x06006400 RID: 25600 RVA: 0x0002AA8C File Offset: 0x00028C8C
		private SoundType GetRandomSoundForIce()
		{
			return SoundType.None;
		}

		// Token: 0x06006401 RID: 25601 RVA: 0x00020870 File Offset: 0x0001EA70
		private void PlayLoopingSoundEffect(SoundType soundType)
		{
		}

		// Token: 0x06006402 RID: 25602 RVA: 0x00020872 File Offset: 0x0001EA72
		private void StopLoopingSoundEffect(SoundType soundType)
		{
		}

		// Token: 0x06006403 RID: 25603 RVA: 0x00020874 File Offset: 0x0001EA74
		private void PlayRandomSoundEffect(int pourAmount)
		{
		}

		// Token: 0x06006404 RID: 25604 RVA: 0x00020876 File Offset: 0x0001EA76
		private void PlayRandomIceSoundEffect()
		{
		}

		// Token: 0x06006405 RID: 25605 RVA: 0x00020878 File Offset: 0x0001EA78
		private void PlaySoundEffect(SoundType soundType)
		{
		}

		// Token: 0x06006406 RID: 25606 RVA: 0x0002087A File Offset: 0x0001EA7A
		private void PlayMusic(MusicType musicType)
		{
		}

		// Token: 0x06006407 RID: 25607 RVA: 0x0002087C File Offset: 0x0001EA7C
		private void StopMusic()
		{
		}

		// Token: 0x06006408 RID: 25608 RVA: 0x0002087E File Offset: 0x0001EA7E
		private MusicData GetMusicData(MusicType musicType)
		{
			return null;
		}

		// Token: 0x06006409 RID: 25609 RVA: 0x00020881 File Offset: 0x0001EA81
		private SoundData GetSoundData(SoundType soundType)
		{
			return null;
		}

		// Token: 0x0600640A RID: 25610 RVA: 0x00020884 File Offset: 0x0001EA84
		public void StopAllSounds()
		{
		}

		// Token: 0x0600640B RID: 25611 RVA: 0x00020886 File Offset: 0x0001EA86
		public void PlayOneShotSFX(SoundType soundType)
		{
		}

		// Token: 0x0600640C RID: 25612 RVA: 0x00020888 File Offset: 0x0001EA88
		public void Dispose()
		{
		}

		// Token: 0x040039CF RID: 14799
		[SerializeField]
		private SoundConfig _soundConfig;

		// Token: 0x040039D0 RID: 14800
		[SerializeField]
		private List<AudioSource> _sfxAudioSources;

		// Token: 0x040039D1 RID: 14801
		[SerializeField]
		private List<AudioSource> _loopingAudioSources;

		// Token: 0x040039D2 RID: 14802
		[SerializeField]
		private AudioMixer _audioMixer;

		// Token: 0x040039D3 RID: 14803
		[SerializeField]
		private AudioSource _oneShotAudioSource;

		// Token: 0x040039D4 RID: 14804
		[SerializeField]
		private AudioSource _musicSource;

		// Token: 0x040039D5 RID: 14805
		private ISaveLoad<SoundModel> _soundSaveLoad;

		// Token: 0x040039D6 RID: 14806
		private SoundModel _soundModel;

		// Token: 0x040039D7 RID: 14807
		private readonly Dictionary<int, List<SoundType>> pourAmountToSoundTypes;

		// Token: 0x040039D8 RID: 14808
		private readonly List<SoundType> _iceSounds;
	}
}
