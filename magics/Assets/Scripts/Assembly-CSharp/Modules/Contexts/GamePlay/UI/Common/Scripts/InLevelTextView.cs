using System;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.Common.Scripts
{
	// Token: 0x02000323 RID: 803
	public class InLevelTextView : MonoBehaviour
	{
		// Token: 0x06000F28 RID: 3880 RVA: 0x0000586E File Offset: 0x00003A6E
		private void OnEnable()
		{
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x00005870 File Offset: 0x00003A70
		public void Init()
		{
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x00005872 File Offset: 0x00003A72
		public void SetLevelId(string levelId)
		{
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x00005874 File Offset: 0x00003A74
		public void SetLevelName(string levelName)
		{
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x00005876 File Offset: 0x00003A76
		public void SetBackgroundType(LevelDifficultyType levelDifficultyType)
		{
		}

		// Token: 0x04000842 RID: 2114
		[SerializeField]
		private InLevelTextViewVariation defaultVariation;

		// Token: 0x04000843 RID: 2115
		[SerializeField]
		private InLevelTextViewVariation withBackgroundVariation;

		// Token: 0x04000844 RID: 2116
		[SerializeField]
		private InLevelTextViewVariation currentVariation;

		// Token: 0x04000845 RID: 2117
		private RemoteConfigs remoteConfigs;
	}
}
