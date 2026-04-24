using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004BE RID: 1214
	public class WheelOfFortuneTapToClaimView : MonoBehaviour
	{
		// Token: 0x060022C3 RID: 8899 RVA: 0x0000BC1A File Offset: 0x00009E1A
		public void Show()
		{
		}

		// Token: 0x060022C4 RID: 8900 RVA: 0x0000BC1C File Offset: 0x00009E1C
		public Sequence FadeOutAndClose()
		{
			return null;
		}

		// Token: 0x060022C5 RID: 8901 RVA: 0x0000BC1F File Offset: 0x00009E1F
		public Tween ScaleTapToClaimText(Vector3 scale, float duration = 0f)
		{
			return null;
		}

		// Token: 0x060022C6 RID: 8902 RVA: 0x0000BC22 File Offset: 0x00009E22
		private void Close()
		{
		}

		// Token: 0x060022C7 RID: 8903 RVA: 0x0000BC24 File Offset: 0x00009E24
		public void Dispose()
		{
		}

		// Token: 0x060022C8 RID: 8904 RVA: 0x0000BC26 File Offset: 0x00009E26
		public Tween PlayFade(float fadeValue, float duration = 0f)
		{
			return null;
		}

		// Token: 0x060022C9 RID: 8905 RVA: 0x0000BC29 File Offset: 0x00009E29
		public Tween ShowTapToClaimText()
		{
			return null;
		}

		// Token: 0x04001292 RID: 4754
		[SerializeField]
		private SpriteRenderer _rewardBackgroundSprite;

		// Token: 0x04001293 RID: 4755
		[SerializeField]
		private WheelOfFortuneAnimationConfig _animationConfig;

		// Token: 0x04001294 RID: 4756
		[SerializeField]
		private Transform _textTransform;

		// Token: 0x04001295 RID: 4757
		private WheelOfFortuneRewardContainer _rewardContainer;

		// Token: 0x04001296 RID: 4758
		private Sequence _claimSequence;
	}
}
