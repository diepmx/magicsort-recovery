using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Water
{
	// Token: 0x02000086 RID: 134
	public class EditorWaterView : EditorAItemView
	{
		// Token: 0x060002D6 RID: 726 RVA: 0x00002B9E File Offset: 0x00000D9E
		public override void Initialize()
		{
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00002BA0 File Offset: 0x00000DA0
		public override void Spawn()
		{
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00002BA2 File Offset: 0x00000DA2
		public void ShowRainbow()
		{
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00002BA4 File Offset: 0x00000DA4
		public void HideRainbow()
		{
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00002BA6 File Offset: 0x00000DA6
		public void SetSortingLayer(string sortingLayer)
		{
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00002BA8 File Offset: 0x00000DA8
		public void SetSortOrder(Sorting sorting)
		{
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00002BAA File Offset: 0x00000DAA
		public int GetSortOrder()
		{
			return 0;
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00002BAD File Offset: 0x00000DAD
		public void SetColor(ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00002BAF File Offset: 0x00000DAF
		public override void Recycle()
		{
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00002BB1 File Offset: 0x00000DB1
		public override void Show()
		{
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00002BB3 File Offset: 0x00000DB3
		public override void Hide()
		{
		}

		// Token: 0x040001FC RID: 508
		private Tween _tween;

		// Token: 0x040001FD RID: 509
		[SerializeField]
		private SpriteRenderer _belowWaterColorRenderer;

		// Token: 0x040001FE RID: 510
		[SerializeField]
		private SpriteRenderer _eclipseColorRenderer;

		// Token: 0x040001FF RID: 511
		[SerializeField]
		private SpriteRenderer _rainbowRenderer;
	}
}
