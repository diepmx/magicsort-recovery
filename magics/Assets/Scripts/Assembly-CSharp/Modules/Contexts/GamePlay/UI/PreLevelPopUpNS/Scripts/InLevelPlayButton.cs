using System;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.PreLevelPopUpNS.Scripts
{
	// Token: 0x020002E1 RID: 737
	public class InLevelPlayButton : MonoBehaviour
	{
		// Token: 0x06000D74 RID: 3444 RVA: 0x000052AF File Offset: 0x000034AF
		public void Awake()
		{
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x000052B1 File Offset: 0x000034B1
		private void OnEnable()
		{
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x000052B3 File Offset: 0x000034B3
		private void ConfigureViewVisibilityBasedOnDifficulty(LevelDifficultyType difficultyType)
		{
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x000052B5 File Offset: 0x000034B5
		private void EnterLevel()
		{
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x000052B7 File Offset: 0x000034B7
		public void OnDestroy()
		{
		}

		// Token: 0x04000684 RID: 1668
		[SerializeField]
		private Button _button;

		// Token: 0x04000685 RID: 1669
		[SerializeField]
		private GameObject _hardTag;

		// Token: 0x04000686 RID: 1670
		[SerializeField]
		private GameObject _superHardTag;
	}
}
