using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Application.Sound.Scripts
{
	// Token: 0x02000B5D RID: 2909
	[CreateAssetMenu(fileName = "SoundConfig", menuName = "Configs/SoundConfig")]
	public class SoundConfig : ScriptableObject
	{
		// Token: 0x040039C9 RID: 14793
		public List<SoundData> SoundDataList;

		// Token: 0x040039CA RID: 14794
		public List<MusicData> MusicDataList;
	}
}
