using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.GamePlay.Levels.Scripts.Difficulty;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts;
using Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.QuitAreYouSurePopUpNS.Scripts
{
	// Token: 0x020002DF RID: 735
	public class QuitAreYouSurePopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06000D66 RID: 3430 RVA: 0x00005284 File Offset: 0x00003484
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x00005286 File Offset: 0x00003486
		private void PlayScaleAnimation()
		{
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x00005288 File Offset: 0x00003488
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x0000528B File Offset: 0x0000348B
		private void ConfigureViewVisibilityBasedOnDifficulty(LevelDifficultyType difficultyType)
		{
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x0000528D File Offset: 0x0000348D
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x00005290 File Offset: 0x00003490
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04000673 RID: 1651
		[SerializeField]
		private List<AreYouSureContainer> _areYouSureContainers;

		// Token: 0x04000674 RID: 1652
		[SerializeField]
		private DifficultySpriteConfig _difficultySpriteConfig;

		// Token: 0x04000675 RID: 1653
		[SerializeField]
		private SpriteRenderer backgroundSpriteRenderer;

		// Token: 0x04000676 RID: 1654
		[SerializeField]
		private SpriteRenderer backgroundSpriteRenderer2;

		// Token: 0x04000677 RID: 1655
		[SerializeField]
		private SpriteRenderer headerBackgroundSpriteRenderer;

		// Token: 0x04000678 RID: 1656
		[SerializeField]
		private SpriteRenderer headerBackgroundSpriteRenderer2;

		// Token: 0x04000679 RID: 1657
		[SerializeField]
		private GameObject hardView;

		// Token: 0x0400067A RID: 1658
		[SerializeField]
		private GameObject superHardView;

		// Token: 0x0400067B RID: 1659
		[SerializeField]
		private Transform container;

		// Token: 0x0400067C RID: 1660
		private FailFlowAnimationConfig animationConfig;

		// Token: 0x0400067D RID: 1661
		private TaskCompletionSource<bool> popupDisplayFlow;

		// Token: 0x0400067E RID: 1662
		private Tween _tween;
	}
}
