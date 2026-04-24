using System;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.UI
{
	// Token: 0x02000848 RID: 2120
	[CreateAssetMenu(fileName = "MiniGameLobbyButtonAnimationConfig", menuName = "Configs/MiniGameLobbyButtonAnimationConfig", order = 1)]
	public class MiniGameLobbyButtonAnimationConfig : ScriptableObject
	{
		// Token: 0x04002708 RID: 9992
		public float CollectedKeyCountFadeInDuration;

		// Token: 0x04002709 RID: 9993
		public float CollectedKeyCountFadeOutDuration;

		// Token: 0x0400270A RID: 9994
		public float CollectedKeyCountDisableDuration;

		// Token: 0x0400270B RID: 9995
		public float CollectedKeyCountMoveAmount;

		// Token: 0x0400270C RID: 9996
		public float DelayBetweenKeys;

		// Token: 0x0400270D RID: 9997
		public AnimationCurve CollectedKeyCountMoveCurve;

		// Token: 0x0400270E RID: 9998
		public AnimationCurve CollectedKeyCountFadeOutCurve;
	}
}
