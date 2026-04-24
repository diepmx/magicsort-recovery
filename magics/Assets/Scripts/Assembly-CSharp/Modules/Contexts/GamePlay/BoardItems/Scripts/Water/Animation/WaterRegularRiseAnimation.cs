using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water.Configs;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Water.Animation
{
	// Token: 0x020003DA RID: 986
	public class WaterRegularRiseAnimation : WaterRiseAnimation
	{
		// Token: 0x06001687 RID: 5767 RVA: 0x00007DF8 File Offset: 0x00005FF8
		private WaterRegularRiseConfig GetVariant(int variant)
		{
			return null;
		}

		// Token: 0x06001688 RID: 5768 RVA: 0x00007DFB File Offset: 0x00005FFB
		public override Tween PlayRise(int previousHeight, int targetHeight, int distanceToBottomOfTheBottle, float yPosition, bool isForGenerator, int variant, Action onComplete)
		{
			return null;
		}

		// Token: 0x06001689 RID: 5769 RVA: 0x00007DFE File Offset: 0x00005FFE
		private DurationsByHeight GetDurationsByHeights(int height, WaterRegularRiseConfig config)
		{
			return null;
		}

		// Token: 0x0600168A RID: 5770 RVA: 0x00007E01 File Offset: 0x00006001
		public override void Dispose()
		{
		}

		// Token: 0x04000C35 RID: 3125
		[SerializeField]
		private WaterRegularRiseConfig _riseConfigVariant0;

		// Token: 0x04000C36 RID: 3126
		[SerializeField]
		private WaterRegularRiseConfig _riseConfigVariant1;

		// Token: 0x04000C37 RID: 3127
		private Tween _scaleTween;

		// Token: 0x04000C38 RID: 3128
		private Tween _riseAnimationTween;
	}
}
