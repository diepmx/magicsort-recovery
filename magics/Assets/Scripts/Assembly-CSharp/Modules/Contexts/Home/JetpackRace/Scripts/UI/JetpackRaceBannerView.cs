using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRace.Scripts.UI
{
	// Token: 0x020009C3 RID: 2499
	public class JetpackRaceBannerView : MonoBehaviour
	{
		// Token: 0x06005484 RID: 21636 RVA: 0x0001BA6F File Offset: 0x00019C6F
		private void Initialize()
		{
		}

		// Token: 0x06005485 RID: 21637 RVA: 0x0001BA71 File Offset: 0x00019C71
		public void Show()
		{
		}

		// Token: 0x06005486 RID: 21638 RVA: 0x0001BA73 File Offset: 0x00019C73
		public bool ShouldPlayUnseenAnimation(List<JetpackRaceLeaderboardPlayerViewModel> lastSeenModels, List<JetpackRaceLeaderboardPlayerViewModel> currentModels)
		{
			return false;
		}

		// Token: 0x06005487 RID: 21639 RVA: 0x0001BA76 File Offset: 0x00019C76
		private Sequence AnimateRankChange(JetpackRaceBannerUserView myUserView, int oldRank, int newRank, List<JetpackRaceBannerUserView> userViews)
		{
			return null;
		}

		// Token: 0x06005488 RID: 21640 RVA: 0x0001BA79 File Offset: 0x00019C79
		private List<JetpackRaceLeaderboardPlayerViewModel> MockCurrent()
		{
			return null;
		}

		// Token: 0x06005489 RID: 21641 RVA: 0x0001BA7C File Offset: 0x00019C7C
		private List<JetpackRaceLeaderboardPlayerViewModel> MockLastSeen()
		{
			return null;
		}

		// Token: 0x0600548A RID: 21642 RVA: 0x0001BA7F File Offset: 0x00019C7F
		[Button]
		public void ResetToInitialState()
		{
		}

		// Token: 0x0600548B RID: 21643 RVA: 0x0001BA81 File Offset: 0x00019C81
		[Button]
		public void PlayUnseenAnimation()
		{
		}

		// Token: 0x0600548C RID: 21644 RVA: 0x0001BA83 File Offset: 0x00019C83
		public void Hide()
		{
		}

		// Token: 0x0600548D RID: 21645 RVA: 0x0001BA85 File Offset: 0x00019C85
		private void OnDestroy()
		{
		}

		// Token: 0x0600548E RID: 21646 RVA: 0x0001BA87 File Offset: 0x00019C87
		public void Dispose()
		{
		}

		// Token: 0x0400307B RID: 12411
		[SerializeField]
		private List<JetpackRaceBannerUserView> _userViews;

		// Token: 0x0400307C RID: 12412
		[SerializeField]
		private List<Transform> _rankPositions;

		// Token: 0x0400307D RID: 12413
		[SerializeField]
		private JetpackRaceBannerAnimationConfig _animationConfig;

		// Token: 0x0400307E RID: 12414
		[SerializeField]
		private ParticleSystem _userSitParticle;

		// Token: 0x0400307F RID: 12415
		private Sequence _mainSequence;

		// Token: 0x04003080 RID: 12416
		private Tween _tween1;

		// Token: 0x04003081 RID: 12417
		private JetpackRaceService _jetpackRaceService;
	}
}
