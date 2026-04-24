using System;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.GamePlay.Levels.Scripts.Difficulty;
using Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts;
using Modules.Contexts.Home.MagicStreakGAE.Scripts;
using Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Banner;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.TryAgainPopUpNs.Scripts
{
	// Token: 0x020002D6 RID: 726
	public class TryAgainPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06000D30 RID: 3376 RVA: 0x000051DA File Offset: 0x000033DA
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x000051DC File Offset: 0x000033DC
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x000051DF File Offset: 0x000033DF
		private void SetDifficultyAssets()
		{
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x000051E1 File Offset: 0x000033E1
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x000051E4 File Offset: 0x000033E4
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x000051E7 File Offset: 0x000033E7
		private void PlayScaleAnimation(TryAgainPopupOpenPlace openPlace)
		{
		}

		// Token: 0x04000624 RID: 1572
		[SerializeField]
		private Transform container;

		// Token: 0x04000625 RID: 1573
		[SerializeField]
		private DifficultySpriteConfig _difficultySpriteConfig;

		// Token: 0x04000626 RID: 1574
		[SerializeField]
		private GameObject hardView;

		// Token: 0x04000627 RID: 1575
		[SerializeField]
		private GameObject superHardView;

		// Token: 0x04000628 RID: 1576
		[SerializeField]
		private SpriteRenderer backgroundSpriteRenderer;

		// Token: 0x04000629 RID: 1577
		[SerializeField]
		private SpriteRenderer backgroundSpriteRenderer2;

		// Token: 0x0400062A RID: 1578
		[SerializeField]
		private SpriteRenderer headerBackgroundSpriteRenderer;

		// Token: 0x0400062B RID: 1579
		[SerializeField]
		private SpriteRenderer headerBackgroundSpriteRenderer2;

		// Token: 0x0400062C RID: 1580
		[SerializeField]
		private SpriteRenderer textBackgroundSpriteRenderer;

		// Token: 0x0400062D RID: 1581
		[SerializeField]
		private SpriteRenderer _platform1Renderer;

		// Token: 0x0400062E RID: 1582
		[SerializeField]
		private SpriteRenderer _platform2Renderer;

		// Token: 0x0400062F RID: 1583
		[SerializeField]
		private SpriteRenderer _platform3Renderer;

		// Token: 0x04000630 RID: 1584
		[SerializeField]
		private SpriteRenderer _shineRenderer;

		// Token: 0x04000631 RID: 1585
		[SerializeField]
		private SpriteRenderer _shadowRenderer;

		// Token: 0x04000632 RID: 1586
		[SerializeField]
		private TextMeshPro _headerText;

		// Token: 0x04000633 RID: 1587
		[SerializeField]
		private TextMeshPro _rewardsText;

		// Token: 0x04000634 RID: 1588
		[SerializeField]
		private TextMeshPro _coinText;

		// Token: 0x04000635 RID: 1589
		[SerializeField]
		private TextMeshPro _coinText2;

		// Token: 0x04000636 RID: 1590
		[SerializeField]
		private TextMeshPro _x2Text;

		// Token: 0x04000637 RID: 1591
		[SerializeField]
		private TextMeshPro _infoText;

		// Token: 0x04000638 RID: 1592
		[SerializeField]
		private MagicStreakTournamentBannerView _magicStreakTournamentBannerView;

		// Token: 0x04000639 RID: 1593
		[SerializeField]
		private MagicStreakGaeBannerView _magicStreakGaeBannerView;

		// Token: 0x0400063A RID: 1594
		[SerializeField]
		private LevelRewardsView _levelRewardsView;

		// Token: 0x0400063B RID: 1595
		private FailFlowAnimationConfig animationConfig;

		// Token: 0x0400063C RID: 1596
		private TaskCompletionSource<bool> popupDisplayFlow;

		// Token: 0x0400063D RID: 1597
		private Tween _enterAnimationTween;
	}
}
