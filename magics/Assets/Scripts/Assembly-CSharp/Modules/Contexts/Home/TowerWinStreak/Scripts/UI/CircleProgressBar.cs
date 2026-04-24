using System;
using DG.Tweening;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x020004FE RID: 1278
	public class CircleProgressBar : MonoBehaviour
	{
		// Token: 0x060025A5 RID: 9637 RVA: 0x0000CBFE File Offset: 0x0000ADFE
		[Button]
		public void SetProgress(float progress)
		{
		}

		// Token: 0x060025A6 RID: 9638 RVA: 0x0000CC00 File Offset: 0x0000AE00
		[Button]
		public Tween PlayProgressAnimation(float progress, float duration, AnimationCurve animationCurve)
		{
			return null;
		}

		// Token: 0x0400141E RID: 5150
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x0400141F RID: 5151
		[SerializeField]
		private float _progressEmptyValue;

		// Token: 0x04001420 RID: 5152
		[SerializeField]
		private float _progressFillValue;
	}
}
