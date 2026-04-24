using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.RevealAnimation
{
	// Token: 0x02000186 RID: 390
	[CreateAssetMenu(fileName = "BasicRevealAnimationConfig", menuName = "Configs/BasicRevealAnimationConfig", order = 1)]
	public class BasicRevealAnimationConfig : ScriptableObject
	{
		// Token: 0x04000517 RID: 1303
		[SerializeField]
		public float animationStartDelay;

		// Token: 0x04000518 RID: 1304
		[SerializeField]
		public float initialScale;

		// Token: 0x04000519 RID: 1305
		[SerializeField]
		public float animationDuration;

		// Token: 0x0400051A RID: 1306
		[SerializeField]
		public AnimationCurve animationScaleCurve;
	}
}
