using System;
using DG.Tweening;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Banner
{
	// Token: 0x020008B6 RID: 2230
	public class MagicStreakTournamentBannerView : MonoBehaviour
	{
		// Token: 0x06004879 RID: 18553 RVA: 0x00017A78 File Offset: 0x00015C78
		private void Initialize()
		{
		}

		// Token: 0x0600487A RID: 18554 RVA: 0x00017A7A File Offset: 0x00015C7A
		[Button]
		public void Show()
		{
		}

		// Token: 0x0600487B RID: 18555 RVA: 0x00017A7C File Offset: 0x00015C7C
		public void Hide()
		{
		}

		// Token: 0x0600487C RID: 18556 RVA: 0x00017A7E File Offset: 0x00015C7E
		private void ShowWinAnimation()
		{
		}

		// Token: 0x0600487D RID: 18557 RVA: 0x00017A80 File Offset: 0x00015C80
		private void ShowLoseAnimation()
		{
		}

		// Token: 0x0600487E RID: 18558 RVA: 0x00017A82 File Offset: 0x00015C82
		private Tween ShowContainer()
		{
			return null;
		}

		// Token: 0x0600487F RID: 18559 RVA: 0x00017A85 File Offset: 0x00015C85
		private void OnDestroy()
		{
		}

		// Token: 0x040029B4 RID: 10676
		[SerializeField]
		private MagicStreakTournamentBannerAnimationConfig _animationConfig;

		// Token: 0x040029B5 RID: 10677
		[SerializeField]
		private Transform _bannerContainer;

		// Token: 0x040029B6 RID: 10678
		[SerializeField]
		private Transform _bannerContainerOriginalPosition;

		// Token: 0x040029B7 RID: 10679
		[SerializeField]
		private Transform _bannerContainerHidePosition;

		// Token: 0x040029B8 RID: 10680
		[SerializeField]
		private MagicStreakTournamentProgressAnimationView _progressAnimationView;

		// Token: 0x040029B9 RID: 10681
		[SerializeField]
		private MagicStreakTournamentBannerPlaceType _placeType;

		// Token: 0x040029BA RID: 10682
		private Sequence _sequence;
	}
}
