using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts.UI
{
	// Token: 0x02000503 RID: 1283
	public class ProgressBar : MonoBehaviour
	{
		// Token: 0x060025C7 RID: 9671 RVA: 0x0000CC6B File Offset: 0x0000AE6B
		private void Awake()
		{
		}

		// Token: 0x060025C8 RID: 9672 RVA: 0x0000CC6D File Offset: 0x0000AE6D
		public void SetEmpty()
		{
		}

		// Token: 0x060025C9 RID: 9673 RVA: 0x0000CC6F File Offset: 0x0000AE6F
		public void SetProgress(float sizeY)
		{
		}

		// Token: 0x060025CA RID: 9674 RVA: 0x0000CC71 File Offset: 0x0000AE71
		public void SetPivotText(int value, bool animate)
		{
		}

		// Token: 0x060025CB RID: 9675 RVA: 0x0000CC73 File Offset: 0x0000AE73
		public void ToggleParticle(bool toggle)
		{
		}

		// Token: 0x060025CC RID: 9676 RVA: 0x0000CC75 File Offset: 0x0000AE75
		public void SetProgressPivot(float positionY)
		{
		}

		// Token: 0x060025CD RID: 9677 RVA: 0x0000CC77 File Offset: 0x0000AE77
		public Tween SetProgressPivotTween(float currentPositionY, float targetPositionY, float duration, AnimationCurve curve)
		{
			return null;
		}

		// Token: 0x060025CE RID: 9678 RVA: 0x0000CC7A File Offset: 0x0000AE7A
		public Tween MainFillWithAnimation(float currentYSize, float targetYSize, float duration, AnimationCurve curve)
		{
			return null;
		}

		// Token: 0x060025CF RID: 9679 RVA: 0x0000CC7D File Offset: 0x0000AE7D
		public void Dispose()
		{
		}

		// Token: 0x04001438 RID: 5176
		[SerializeField]
		private SpriteRenderer _progressSpriteRenderer;

		// Token: 0x04001439 RID: 5177
		[SerializeField]
		private SpriteRenderer _progressBackgroundSpriteRenderer;

		// Token: 0x0400143A RID: 5178
		[SerializeField]
		private Transform _progressPivot;

		// Token: 0x0400143B RID: 5179
		[SerializeField]
		private TextMeshPro _pivotText;

		// Token: 0x0400143C RID: 5180
		[SerializeField]
		private ParticleSystem _pivotParticle;

		// Token: 0x0400143D RID: 5181
		private Tween _fillTween;

		// Token: 0x0400143E RID: 5182
		private Tween _pivotTween;

		// Token: 0x0400143F RID: 5183
		private Tween _textTween;
	}
}
