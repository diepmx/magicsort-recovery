using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.BroomStreak.Scripts.UI
{
	// Token: 0x02000B14 RID: 2836
	public class BroomStreakProgressBar : MonoBehaviour
	{
		// Token: 0x060061A2 RID: 24994 RVA: 0x0001FDF8 File Offset: 0x0001DFF8
		private void Awake()
		{
		}

		// Token: 0x060061A3 RID: 24995 RVA: 0x0001FDFA File Offset: 0x0001DFFA
		public void SetEmpty()
		{
		}

		// Token: 0x060061A4 RID: 24996 RVA: 0x0001FDFC File Offset: 0x0001DFFC
		public void SetProgress(float sizeY)
		{
		}

		// Token: 0x060061A5 RID: 24997 RVA: 0x0001FDFE File Offset: 0x0001DFFE
		public void SetPivotText(int value, bool animate)
		{
		}

		// Token: 0x060061A6 RID: 24998 RVA: 0x0001FE00 File Offset: 0x0001E000
		public void ToggleParticle(bool toggle)
		{
		}

		// Token: 0x060061A7 RID: 24999 RVA: 0x0001FE02 File Offset: 0x0001E002
		public void SetProgressPivot(float positionY)
		{
		}

		// Token: 0x060061A8 RID: 25000 RVA: 0x0001FE04 File Offset: 0x0001E004
		public Tween SetProgressPivotTween(float currentPositionY, float targetPositionY, float duration, AnimationCurve curve)
		{
			return null;
		}

		// Token: 0x060061A9 RID: 25001 RVA: 0x0001FE07 File Offset: 0x0001E007
		public Tween MainFillWithAnimation(float currentYSize, float targetYSize, float duration, AnimationCurve curve)
		{
			return null;
		}

		// Token: 0x060061AA RID: 25002 RVA: 0x0001FE0A File Offset: 0x0001E00A
		public void Dispose()
		{
		}

		// Token: 0x04003862 RID: 14434
		[SerializeField]
		private SpriteRenderer _progressSpriteRenderer;

		// Token: 0x04003863 RID: 14435
		[SerializeField]
		private SpriteRenderer _progressBackgroundSpriteRenderer;

		// Token: 0x04003864 RID: 14436
		[SerializeField]
		private Transform _progressPivot;

		// Token: 0x04003865 RID: 14437
		[SerializeField]
		private TextMeshPro _pivotText;

		// Token: 0x04003866 RID: 14438
		[SerializeField]
		private ParticleSystem _pivotParticle;

		// Token: 0x04003867 RID: 14439
		private Tween _fillTween;

		// Token: 0x04003868 RID: 14440
		private Tween _pivotTween;

		// Token: 0x04003869 RID: 14441
		private Tween _textTween;
	}
}
