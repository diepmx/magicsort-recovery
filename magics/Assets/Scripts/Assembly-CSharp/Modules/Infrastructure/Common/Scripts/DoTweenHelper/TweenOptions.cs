using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Infrastructure.Common.Scripts.DoTweenHelper
{
	// Token: 0x020002B3 RID: 691
	[Serializable]
	public class TweenOptions
	{
		// Token: 0x040005E2 RID: 1506
		public float Duration;

		// Token: 0x040005E3 RID: 1507
		public Ease Ease;

		// Token: 0x040005E4 RID: 1508
		public bool UseAnimationCurve;

		// Token: 0x040005E5 RID: 1509
		public AnimationCurve AnimationCurve;

		// Token: 0x040005E6 RID: 1510
		public float Delay;
	}
}
