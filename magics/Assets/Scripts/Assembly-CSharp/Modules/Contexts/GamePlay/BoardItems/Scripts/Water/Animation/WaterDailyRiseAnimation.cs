using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water.Configs;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Water.Animation
{
	// Token: 0x020003D9 RID: 985
	public class WaterDailyRiseAnimation : WaterRiseAnimation
	{
		// Token: 0x06001684 RID: 5764 RVA: 0x00007DEB File Offset: 0x00005FEB
		public override Tween PlayRise(int previousHeight, int targetHeight, int distanceToBottomOfTheBottle, float yPosition, bool isForGenerator, int variant, Action onComplete)
		{
			return null;
		}

		// Token: 0x06001685 RID: 5765 RVA: 0x00007DEE File Offset: 0x00005FEE
		public override void Dispose()
		{
		}

		// Token: 0x04000C32 RID: 3122
		[SerializeField]
		private WaterDailyRiseConfig _config;

		// Token: 0x04000C33 RID: 3123
		private Tween _scaleTween;

		// Token: 0x04000C34 RID: 3124
		private Tween _riseAnimationTween;
	}
}
