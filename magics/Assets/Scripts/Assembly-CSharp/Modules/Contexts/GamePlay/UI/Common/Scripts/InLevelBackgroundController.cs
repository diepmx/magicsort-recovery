using System;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.Common.Scripts
{
	// Token: 0x02000321 RID: 801
	public class InLevelBackgroundController : MonoBehaviour, IDisposable
	{
		// Token: 0x06000F24 RID: 3876 RVA: 0x0000585A File Offset: 0x00003A5A
		public void SetBackground(LevelDifficultyType levelDifficultyType)
		{
		}

		// Token: 0x06000F25 RID: 3877 RVA: 0x0000585C File Offset: 0x00003A5C
		public void Dispose()
		{
		}

		// Token: 0x04000831 RID: 2097
		[SerializeField]
		private GameObject _defaultBackgroundObject;

		// Token: 0x04000832 RID: 2098
		[SerializeField]
		private GameObject _newBackgroundObject;

		// Token: 0x04000833 RID: 2099
		[SerializeField]
		private GameObject _newBackgroundPatternRegular;

		// Token: 0x04000834 RID: 2100
		[SerializeField]
		private GameObject _newBackgroundPatternHard;

		// Token: 0x04000835 RID: 2101
		[SerializeField]
		private GameObject _newBackgroundPatternSuperHard;
	}
}
