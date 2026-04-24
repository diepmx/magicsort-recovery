using System;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x020006A1 RID: 1697
	[CreateAssetMenu(fileName = "SkyJumpWithStageWinPopUpAnimationConfig", menuName = "Configs/SkyJumpWithStageWinPopUpAnimationConfig", order = 1)]
	public class SkyJumpWithStageWinPopUpAnimationConfig : ScriptableObject
	{
		// Token: 0x04001D74 RID: 7540
		[SerializeField]
		public float animationStartDelay;

		// Token: 0x04001D75 RID: 7541
		[SerializeField]
		public float initialScale;

		// Token: 0x04001D76 RID: 7542
		[SerializeField]
		public float animationDuration;

		// Token: 0x04001D77 RID: 7543
		[SerializeField]
		public float animationIntervalDuration;

		// Token: 0x04001D78 RID: 7544
		[SerializeField]
		public AnimationCurve animationScaleCurve;
	}
}
