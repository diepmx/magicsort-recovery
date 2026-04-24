using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Carpet
{
	// Token: 0x02000481 RID: 1153
	public class CarpetView : AItemView
	{
		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06001FB0 RID: 8112 RVA: 0x0000ADC8 File Offset: 0x00008FC8
		public CarpetAnimationConfig Config
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001FB1 RID: 8113 RVA: 0x0000ADCB File Offset: 0x00008FCB
		public override void Initialize()
		{
		}

		// Token: 0x06001FB2 RID: 8114 RVA: 0x0000ADCD File Offset: 0x00008FCD
		public override void Spawn()
		{
		}

		// Token: 0x06001FB3 RID: 8115 RVA: 0x0000ADCF File Offset: 0x00008FCF
		private void SetVariant(int variantIndex)
		{
		}

		// Token: 0x06001FB4 RID: 8116 RVA: 0x0000ADD1 File Offset: 0x00008FD1
		public void Prepare(Sorting sorting, int bottleCount, int blockerVariant)
		{
		}

		// Token: 0x06001FB5 RID: 8117 RVA: 0x0000ADD3 File Offset: 0x00008FD3
		public void UpdateView(int bottleCount, int initialBottleCount)
		{
		}

		// Token: 0x06001FB6 RID: 8118 RVA: 0x0000ADD5 File Offset: 0x00008FD5
		[Button]
		public Sequence PlayCarpetAnimation(int hiddenBottleCount, int initialBottleCount, float delay, Vector3 targetBottleWorldPosition)
		{
			return null;
		}

		// Token: 0x06001FB7 RID: 8119 RVA: 0x0000ADD8 File Offset: 0x00008FD8
		private Tween SpiralRotationTween(float rotationDuration, int revolution, AnimationCurve curve)
		{
			return null;
		}

		// Token: 0x06001FB8 RID: 8120 RVA: 0x0000ADDB File Offset: 0x00008FDB
		public void SetView(int closedCarpetCount, int initialCarpetCount)
		{
		}

		// Token: 0x06001FB9 RID: 8121 RVA: 0x0000ADDD File Offset: 0x00008FDD
		public override void Recycle()
		{
		}

		// Token: 0x06001FBA RID: 8122 RVA: 0x0000ADDF File Offset: 0x00008FDF
		public override void Show()
		{
		}

		// Token: 0x06001FBB RID: 8123 RVA: 0x0000ADE1 File Offset: 0x00008FE1
		public override void Hide()
		{
		}

		// Token: 0x06001FBC RID: 8124 RVA: 0x0000ADE3 File Offset: 0x00008FE3
		public void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x04001132 RID: 4402
		[SerializeField]
		private List<CarpetVariant> _carpetVariants;

		// Token: 0x04001133 RID: 4403
		private CarpetVariant _currentVariant;

		// Token: 0x04001134 RID: 4404
		private static readonly int Rotation;
	}
}
