using System;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.RevealAnimation;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006D0 RID: 1744
	public class SkyJumpSearchUserViewRevealAnimation : RevealAnimation
	{
		// Token: 0x06003698 RID: 13976 RVA: 0x000122F4 File Offset: 0x000104F4
		public override float AnimationStartDelay()
		{
			return 0f;
		}

		// Token: 0x06003699 RID: 13977 RVA: 0x000122FB File Offset: 0x000104FB
		public override Tween Reveal(float delay)
		{
			return null;
		}

		// Token: 0x0600369A RID: 13978 RVA: 0x000122FE File Offset: 0x000104FE
		public override void Dispose()
		{
		}

		// Token: 0x04001E9B RID: 7835
		[SerializeField]
		private SkyJumpAnimationConfig _animationConfig;

		// Token: 0x04001E9C RID: 7836
		private Tween _revealTween;

		// Token: 0x04001E9D RID: 7837
		private Vector3 _initialLocalPosition;
	}
}
