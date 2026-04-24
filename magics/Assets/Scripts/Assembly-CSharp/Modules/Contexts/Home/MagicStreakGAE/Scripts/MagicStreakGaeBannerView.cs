using System;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Banner;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008C2 RID: 2242
	public class MagicStreakGaeBannerView : MonoBehaviour
	{
		// Token: 0x06004947 RID: 18759 RVA: 0x00017F96 File Offset: 0x00016196
		private void Initialize()
		{
		}

		// Token: 0x06004948 RID: 18760 RVA: 0x00017F98 File Offset: 0x00016198
		[Button]
		public void Show()
		{
		}

		// Token: 0x06004949 RID: 18761 RVA: 0x00017F9A File Offset: 0x0001619A
		public void Hide()
		{
		}

		// Token: 0x0600494A RID: 18762 RVA: 0x00017F9C File Offset: 0x0001619C
		private void ShowWinAnimation()
		{
		}

		// Token: 0x0600494B RID: 18763 RVA: 0x00017F9E File Offset: 0x0001619E
		private void ShowLoseAnimation()
		{
		}

		// Token: 0x0600494C RID: 18764 RVA: 0x00017FA0 File Offset: 0x000161A0
		private Tween ShowContainer()
		{
			return null;
		}

		// Token: 0x0600494D RID: 18765 RVA: 0x00017FA3 File Offset: 0x000161A3
		private void OnDestroy()
		{
		}

		// Token: 0x04002A18 RID: 10776
		[SerializeField]
		private MagicStreakTournamentBannerAnimationConfig _animationConfig;

		// Token: 0x04002A19 RID: 10777
		[SerializeField]
		private Transform _bannerContainer;

		// Token: 0x04002A1A RID: 10778
		[SerializeField]
		private Transform _bannerContainerOriginalPosition;

		// Token: 0x04002A1B RID: 10779
		[SerializeField]
		private Transform _bannerContainerHidePosition;

		// Token: 0x04002A1C RID: 10780
		[SerializeField]
		private MagicStreakTournamentProgressAnimationView _progressAnimationView;

		// Token: 0x04002A1D RID: 10781
		[SerializeField]
		private MagicStreakTournamentBannerPlaceType _placeType;

		// Token: 0x04002A1E RID: 10782
		private Sequence _sequence;
	}
}
