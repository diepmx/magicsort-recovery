using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.RevealAnimation
{
	// Token: 0x02000185 RID: 389
	public class BasicRevealAnimation : RevealAnimation
	{
		// Token: 0x0600098F RID: 2447 RVA: 0x000041E8 File Offset: 0x000023E8
		public override float AnimationStartDelay()
		{
			return 0f;
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x000041EF File Offset: 0x000023EF
		public override Tween Reveal(float delay)
		{
			return null;
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x000041F2 File Offset: 0x000023F2
		public override void Dispose()
		{
		}

		// Token: 0x04000515 RID: 1301
		[SerializeField]
		private BasicRevealAnimationConfig _animationConfig;

		// Token: 0x04000516 RID: 1302
		private Tween _revealTween;
	}
}
