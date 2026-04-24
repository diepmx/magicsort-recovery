using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Leaderboard
{
	// Token: 0x020008B0 RID: 2224
	[CreateAssetMenu(fileName = "MagicStreakTournamentLeaderBoardRankUpAnimationConfig", menuName = "Configs/MagicStreakTournamentLeaderBoardRankUpAnimationConfig", order = 1)]
	public class MagicStreakTournamentLeaderBoardRankUpAnimationConfig : ScriptableObject
	{
		// Token: 0x04002957 RID: 10583
		public Vector3 scaleUpForUserView;

		// Token: 0x04002958 RID: 10584
		public float scaleUpDuration;

		// Token: 0x04002959 RID: 10585
		public float scaleDownDuration;

		// Token: 0x0400295A RID: 10586
		public AnimationCurve scaleUpCurve;

		// Token: 0x0400295B RID: 10587
		public AnimationCurve scaleDownCurve;

		// Token: 0x0400295C RID: 10588
		public float moveBelowElementsDownDuration;

		// Token: 0x0400295D RID: 10589
		public float delayBeforeStartingRankUpAnimation;

		// Token: 0x0400295E RID: 10590
		public float plugInMoveDuration;

		// Token: 0x0400295F RID: 10591
		public float shineDuration;

		// Token: 0x04002960 RID: 10592
		public Ease plugInMoveEase;

		// Token: 0x04002961 RID: 10593
		public float animMultiplier;

		// Token: 0x04002962 RID: 10594
		public float maxAnimDuration;

		// Token: 0x04002963 RID: 10595
		public Vector3 userCenterOffset;
	}
}
