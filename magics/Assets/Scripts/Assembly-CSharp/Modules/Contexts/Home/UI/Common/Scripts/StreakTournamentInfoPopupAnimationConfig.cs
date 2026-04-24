using System;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts
{
	// Token: 0x02000708 RID: 1800
	[CreateAssetMenu(fileName = "StreakTournamentInfoPopupAnimationConfig", menuName = "Configs/StreakTournamentInfoPopupAnimationConfig", order = 1)]
	public class StreakTournamentInfoPopupAnimationConfig : ScriptableObject
	{
		// Token: 0x04002038 RID: 8248
		[SerializeField]
		public float animationStartDelay;

		// Token: 0x04002039 RID: 8249
		[SerializeField]
		public float initialScale;

		// Token: 0x0400203A RID: 8250
		[SerializeField]
		public float animationDuration;

		// Token: 0x0400203B RID: 8251
		[SerializeField]
		public float animationIntervalDuration;

		// Token: 0x0400203C RID: 8252
		[SerializeField]
		public AnimationCurve animationScaleCurve;
	}
}
