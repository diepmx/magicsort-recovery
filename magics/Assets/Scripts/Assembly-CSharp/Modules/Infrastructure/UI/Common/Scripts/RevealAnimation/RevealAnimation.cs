using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.RevealAnimation
{
	// Token: 0x02000189 RID: 393
	public abstract class RevealAnimation : MonoBehaviour
	{
		// Token: 0x0600099E RID: 2462
		public abstract Tween Reveal(float delay);

		// Token: 0x0600099F RID: 2463
		public abstract void Dispose();

		// Token: 0x060009A0 RID: 2464
		public abstract float AnimationStartDelay();
	}
}
