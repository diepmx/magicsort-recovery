using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.ItemParts.Scripts.Shadow
{
	// Token: 0x02000484 RID: 1156
	public class ShadowView : AItemPartView
	{
		// Token: 0x06001FCB RID: 8139 RVA: 0x0000AE13 File Offset: 0x00009013
		public override void Initialize()
		{
		}

		// Token: 0x06001FCC RID: 8140 RVA: 0x0000AE15 File Offset: 0x00009015
		public override void Spawn()
		{
		}

		// Token: 0x06001FCD RID: 8141 RVA: 0x0000AE17 File Offset: 0x00009017
		public void Prepare()
		{
		}

		// Token: 0x06001FCE RID: 8142 RVA: 0x0000AE19 File Offset: 0x00009019
		public override void Recycle()
		{
		}

		// Token: 0x06001FCF RID: 8143 RVA: 0x0000AE1B File Offset: 0x0000901B
		public void PlayBottleSelectedAnimation()
		{
		}

		// Token: 0x06001FD0 RID: 8144 RVA: 0x0000AE1D File Offset: 0x0000901D
		public void PlayBottleDeselectedAnimation()
		{
		}

		// Token: 0x06001FD1 RID: 8145 RVA: 0x0000AE1F File Offset: 0x0000901F
		public void PlayBottleMove()
		{
		}

		// Token: 0x06001FD2 RID: 8146 RVA: 0x0000AE21 File Offset: 0x00009021
		public void PlayBottleMoveEnd()
		{
		}

		// Token: 0x06001FD3 RID: 8147 RVA: 0x0000AE23 File Offset: 0x00009023
		public void Hide()
		{
		}

		// Token: 0x06001FD4 RID: 8148 RVA: 0x0000AE25 File Offset: 0x00009025
		public void Show()
		{
		}

		// Token: 0x04001138 RID: 4408
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04001139 RID: 4409
		private Color _initialColor;

		// Token: 0x0400113A RID: 4410
		private Color _selectedColor;

		// Token: 0x0400113B RID: 4411
		private Color _movedColor;
	}
}
