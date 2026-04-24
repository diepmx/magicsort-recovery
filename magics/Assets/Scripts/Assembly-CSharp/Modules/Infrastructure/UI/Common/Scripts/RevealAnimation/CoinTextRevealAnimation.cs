using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.RevealAnimation
{
	// Token: 0x02000187 RID: 391
	public class CoinTextRevealAnimation : RevealAnimation
	{
		// Token: 0x06000995 RID: 2453 RVA: 0x00004206 File Offset: 0x00002406
		public override float AnimationStartDelay()
		{
			return 0f;
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x0000420D File Offset: 0x0000240D
		public void SetTargetAmount(int amount)
		{
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x0000420F File Offset: 0x0000240F
		public override Tween Reveal(float delay)
		{
			return null;
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x00004212 File Offset: 0x00002412
		public override void Dispose()
		{
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00004214 File Offset: 0x00002414
		private void UpdateText(int value)
		{
		}

		// Token: 0x0400051B RID: 1307
		[SerializeField]
		private CoinTextRevealAnimationConfig _coinTextRevealAnimationConfig;

		// Token: 0x0400051C RID: 1308
		[SerializeField]
		private TextMeshPro _textMeshPro;

		// Token: 0x0400051D RID: 1309
		[SerializeField]
		private ParticleSystem _particleSystem;

		// Token: 0x0400051E RID: 1310
		private int _targetAmount;

		// Token: 0x0400051F RID: 1311
		private Sequence _sequence;
	}
}
