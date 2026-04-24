using System;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.RevealAnimation;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x02000699 RID: 1689
	public class SkyJumpWithStageSearchUserViewRevealAnimation : RevealAnimation
	{
		// Token: 0x060033BE RID: 13246 RVA: 0x0001128F File Offset: 0x0000F48F
		public override float AnimationStartDelay()
		{
			return 0f;
		}

		// Token: 0x060033BF RID: 13247 RVA: 0x00011296 File Offset: 0x0000F496
		public override Tween Reveal(float delay)
		{
			return null;
		}

		// Token: 0x060033C0 RID: 13248 RVA: 0x00011299 File Offset: 0x0000F499
		public override void Dispose()
		{
		}

		// Token: 0x04001D26 RID: 7462
		[SerializeField]
		private SkyJumpWithStageAnimationConfig _animationConfig;

		// Token: 0x04001D27 RID: 7463
		private Tween _revealTween;

		// Token: 0x04001D28 RID: 7464
		private Vector3 _initialLocalPosition;
	}
}
