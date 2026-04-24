using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.RevealAnimation
{
	// Token: 0x02000188 RID: 392
	[CreateAssetMenu(fileName = "CoinTextRevealAnimationConfig", menuName = "Configs/CoinTextRevealAnimationConfig", order = 1)]
	public class CoinTextRevealAnimationConfig : ScriptableObject
	{
		// Token: 0x04000520 RID: 1312
		[SerializeField]
		public float animationStartDelay;

		// Token: 0x04000521 RID: 1313
		[SerializeField]
		public float transformInitialScale;

		// Token: 0x04000522 RID: 1314
		[SerializeField]
		public float transformAnimationDuration;

		// Token: 0x04000523 RID: 1315
		[SerializeField]
		public AnimationCurve transformAnimationScaleCurve;

		// Token: 0x04000524 RID: 1316
		[SerializeField]
		public float textAnimationStartDelay;

		// Token: 0x04000525 RID: 1317
		[SerializeField]
		public float textAnimationDuration;

		// Token: 0x04000526 RID: 1318
		[SerializeField]
		public float textScaleInsertAtOffset;

		// Token: 0x04000527 RID: 1319
		[SerializeField]
		public float textScaleDuration;

		// Token: 0x04000528 RID: 1320
		[SerializeField]
		public float textScaleAmount;

		// Token: 0x04000529 RID: 1321
		[SerializeField]
		public AnimationCurve textScaleCurve;

		// Token: 0x0400052A RID: 1322
		[SerializeField]
		public float particleSystemInsertAtOffset;
	}
}
