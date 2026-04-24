using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.TeamQuest.Scripts.UI
{
	// Token: 0x020005BC RID: 1468
	[CreateAssetMenu(fileName = "TeamQuestPopupAnimationConfig", menuName = "Configs/TeamQuestPopupAnimationConfig", order = 1)]
	public class TeamQuestPopupAnimationConfig : ScriptableObject
	{
		// Token: 0x04001870 RID: 6256
		public StepAnimationPosition[] StepXPositions;

		// Token: 0x04001871 RID: 6257
		public float progressBarFillAnimationDuration;

		// Token: 0x04001872 RID: 6258
		public float chestClaimAnimationDelay;

		// Token: 0x04001873 RID: 6259
		public float chestClaimFinalDelay;

		// Token: 0x04001874 RID: 6260
		public float delayBetweenRewards;

		// Token: 0x04001875 RID: 6261
		public Vector3[] HeroImageXPositions;

		// Token: 0x04001876 RID: 6262
		public float heroImageAnimationDuration;

		// Token: 0x04001877 RID: 6263
		public Vector3 teamChatElementViewUpPosition;

		// Token: 0x04001878 RID: 6264
		public Vector3 teamChatElementViewDownPosition;

		// Token: 0x04001879 RID: 6265
		public float teamChatElementViewAnimationDuration;

		// Token: 0x0400187A RID: 6266
		public float teamChatElementBgStartTime;

		// Token: 0x0400187B RID: 6267
		public float teamChatElementBgDuration;

		// Token: 0x0400187C RID: 6268
		public float teamChatElementHiddenYScale;

		// Token: 0x0400187D RID: 6269
		public float teamChatElementHiddenXScale;

		// Token: 0x0400187E RID: 6270
		[SerializeField]
		public Ease _moveHeroImageAnimationCurve;

		// Token: 0x0400187F RID: 6271
		public float NoContributionTextVerticalOffset;
	}
}
