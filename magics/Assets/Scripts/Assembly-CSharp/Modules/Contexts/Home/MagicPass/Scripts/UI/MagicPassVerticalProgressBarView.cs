using System;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x0200090D RID: 2317
	public class MagicPassVerticalProgressBarView : MonoBehaviour
	{
		// Token: 0x06004CEB RID: 19691 RVA: 0x000190E5 File Offset: 0x000172E5
		public void Initialize(MagicPassViewModel viewModel, Vector3 startPosition, Vector3 endPosition)
		{
		}

		// Token: 0x06004CEC RID: 19692 RVA: 0x000190E7 File Offset: 0x000172E7
		public Tween UpdateFillAmountToCurrentStep(float duration = 0f)
		{
			return null;
		}

		// Token: 0x06004CED RID: 19693 RVA: 0x000190EA File Offset: 0x000172EA
		public Tween UpdateFillAmountByStep(int step, float duration = 0f)
		{
			return null;
		}

		// Token: 0x06004CEE RID: 19694 RVA: 0x000190ED File Offset: 0x000172ED
		public Tween UpdateFillAmount(float progressRatio, float duration = 0f, float customMargin = 0f)
		{
			return null;
		}

		// Token: 0x04002C5C RID: 11356
		[SerializeField]
		private SpriteRenderer _background;

		// Token: 0x04002C5D RID: 11357
		[SerializeField]
		private SpriteRenderer _greenBar;

		// Token: 0x04002C5E RID: 11358
		[SerializeField]
		private SpriteRenderer _cap;

		// Token: 0x04002C5F RID: 11359
		[SerializeField]
		private MagicPassAnimationConfig _animationConfig;

		// Token: 0x04002C60 RID: 11360
		private MagicPassViewModel _viewModel;

		// Token: 0x04002C61 RID: 11361
		private float _fullDistance;
	}
}
