using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x0200090A RID: 2314
	public class MagicPassVaultProgressBarView : MonoBehaviour
	{
		// Token: 0x06004CD4 RID: 19668 RVA: 0x0001909E File Offset: 0x0001729E
		public void Initialize(MagicPassViewModel viewModel)
		{
		}

		// Token: 0x06004CD5 RID: 19669 RVA: 0x000190A0 File Offset: 0x000172A0
		private Tween UpdateFillAmount(float progressRatio, float duration = 0f)
		{
			return null;
		}

		// Token: 0x06004CD6 RID: 19670 RVA: 0x000190A3 File Offset: 0x000172A3
		public Tween UpdateFillAmountByCurrentStep()
		{
			return null;
		}

		// Token: 0x06004CD7 RID: 19671 RVA: 0x000190A6 File Offset: 0x000172A6
		private Tween UpdateProgressText(int startValue, int endValue, int maxValue, float duration)
		{
			return null;
		}

		// Token: 0x04002C46 RID: 11334
		[SerializeField]
		private Transform _startTransform;

		// Token: 0x04002C47 RID: 11335
		[SerializeField]
		private Transform _endTransform;

		// Token: 0x04002C48 RID: 11336
		[SerializeField]
		private SpriteRenderer _greenBar;

		// Token: 0x04002C49 RID: 11337
		[SerializeField]
		private TextMeshPro _progressText;

		// Token: 0x04002C4A RID: 11338
		[SerializeField]
		private float _minProgressBarSize;

		// Token: 0x04002C4B RID: 11339
		[SerializeField]
		private MagicPassAnimationConfig _animationConfig;

		// Token: 0x04002C4C RID: 11340
		private MagicPassViewModel _viewModel;

		// Token: 0x04002C4D RID: 11341
		private float _fullDistance;
	}
}
