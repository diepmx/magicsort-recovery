using System;
using EasyButtons;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts.Cauldron
{
	// Token: 0x02000712 RID: 1810
	public class CauldronLevelText : MonoBehaviour
	{
		// Token: 0x060038F3 RID: 14579 RVA: 0x00012DB8 File Offset: 0x00010FB8
		[Button]
		public void PlayLevelText(string level, LevelDifficultyType levelDifficultyType)
		{
		}

		// Token: 0x060038F4 RID: 14580 RVA: 0x00012DBA File Offset: 0x00010FBA
		[Button]
		public void SetLevelText(string level, LevelDifficultyType levelDifficultyType)
		{
		}

		// Token: 0x04002064 RID: 8292
		[SerializeField]
		private GameObject _levelGameObject;

		// Token: 0x04002065 RID: 8293
		[SerializeField]
		private GameObject _hardLevelGameObject;

		// Token: 0x04002066 RID: 8294
		[SerializeField]
		private GameObject _superHardLevelGameObject;

		// Token: 0x04002067 RID: 8295
		[SerializeField]
		private TextMeshPro _levelTextFront;

		// Token: 0x04002068 RID: 8296
		[SerializeField]
		private TextMeshPro _levelTextBack;

		// Token: 0x04002069 RID: 8297
		[SerializeField]
		private ParticleSystem _particleSystem;
	}
}
