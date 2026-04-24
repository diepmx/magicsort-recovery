using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts.UI
{
	// Token: 0x02000993 RID: 2451
	public class JetpackRaceWithStageBannerView : MonoBehaviour
	{
		// Token: 0x06005250 RID: 21072 RVA: 0x0001AE2E File Offset: 0x0001902E
		private void Initialize()
		{
		}

		// Token: 0x06005251 RID: 21073 RVA: 0x0001AE30 File Offset: 0x00019030
		public void Show()
		{
		}

		// Token: 0x06005252 RID: 21074 RVA: 0x0001AE32 File Offset: 0x00019032
		public bool ShouldPlayUnseenAnimation(List<JetpackRaceWithStageLeaderboardPlayerViewModel> lastSeenModels, List<JetpackRaceWithStageLeaderboardPlayerViewModel> currentModels)
		{
			return false;
		}

		// Token: 0x06005253 RID: 21075 RVA: 0x0001AE35 File Offset: 0x00019035
		private Sequence AnimateRankChange(JetpackRaceWithStageBannerUserView myUserView, int oldRank, int newRank, List<JetpackRaceWithStageBannerUserView> userViews)
		{
			return null;
		}

		// Token: 0x06005254 RID: 21076 RVA: 0x0001AE38 File Offset: 0x00019038
		private List<JetpackRaceWithStageLeaderboardPlayerViewModel> MockCurrent()
		{
			return null;
		}

		// Token: 0x06005255 RID: 21077 RVA: 0x0001AE3B File Offset: 0x0001903B
		private List<JetpackRaceWithStageLeaderboardPlayerViewModel> MockLastSeen()
		{
			return null;
		}

		// Token: 0x06005256 RID: 21078 RVA: 0x0001AE3E File Offset: 0x0001903E
		[Button]
		public void ResetToInitialState()
		{
		}

		// Token: 0x06005257 RID: 21079 RVA: 0x0001AE40 File Offset: 0x00019040
		[Button]
		public void PlayUnseenAnimation()
		{
		}

		// Token: 0x06005258 RID: 21080 RVA: 0x0001AE42 File Offset: 0x00019042
		public void Hide()
		{
		}

		// Token: 0x06005259 RID: 21081 RVA: 0x0001AE44 File Offset: 0x00019044
		private void OnDestroy()
		{
		}

		// Token: 0x0600525A RID: 21082 RVA: 0x0001AE46 File Offset: 0x00019046
		public void Dispose()
		{
		}

		// Token: 0x04002F45 RID: 12101
		[SerializeField]
		private List<JetpackRaceWithStageBannerUserView> _userViews;

		// Token: 0x04002F46 RID: 12102
		[SerializeField]
		private List<Transform> _rankPositions;

		// Token: 0x04002F47 RID: 12103
		[SerializeField]
		private JetpackRaceWithStageBannerAnimationConfig _animationConfig;

		// Token: 0x04002F48 RID: 12104
		[SerializeField]
		private ParticleSystem _userSitParticle;

		// Token: 0x04002F49 RID: 12105
		private Sequence _mainSequence;

		// Token: 0x04002F4A RID: 12106
		private Tween _tween1;

		// Token: 0x04002F4B RID: 12107
		private JetpackRaceWithStageService _jetpackRaceWithStageService;
	}
}
