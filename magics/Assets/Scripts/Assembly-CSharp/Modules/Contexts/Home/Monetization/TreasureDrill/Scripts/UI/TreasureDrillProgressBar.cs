using System;
using DG.Tweening;
using EasyButtons;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.UI
{
	// Token: 0x020007A7 RID: 1959
	public class TreasureDrillProgressBar : MonoBehaviour
	{
		// Token: 0x06003E4C RID: 15948 RVA: 0x0001482E File Offset: 0x00012A2E
		public void Initialize(int currentAmount, int requiredAmount)
		{
		}

		// Token: 0x06003E4D RID: 15949 RVA: 0x00014830 File Offset: 0x00012A30
		public Sequence PlayProgressBarIncreaseAnimation(TreasureDrillStepViewModel viewModel, float duration)
		{
			return null;
		}

		// Token: 0x06003E4E RID: 15950 RVA: 0x00014833 File Offset: 0x00012A33
		[Button]
		private Tween PlayProgressBarFillAmount(int target, int max, float duration)
		{
			return null;
		}

		// Token: 0x06003E4F RID: 15951 RVA: 0x00014836 File Offset: 0x00012A36
		[Button]
		private Tween PlayProgressBarTextIncrease(int current, int target, int max, float duration)
		{
			return null;
		}

		// Token: 0x0400238D RID: 9101
		[SerializeField]
		private TextMeshPro _progressText;

		// Token: 0x0400238E RID: 9102
		[SerializeField]
		private SpriteRenderer _progressBarSpriteRenderer;

		// Token: 0x0400238F RID: 9103
		[SerializeField]
		private TreasureDrillPopUpConfig _treasureDrillPopUpConfig;

		// Token: 0x04002390 RID: 9104
		[SerializeField]
		private TreasureDrillAnimationConfig _animationConfig;
	}
}
