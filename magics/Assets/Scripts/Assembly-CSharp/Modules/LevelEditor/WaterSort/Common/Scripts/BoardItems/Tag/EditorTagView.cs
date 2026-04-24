using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Tag
{
	// Token: 0x0200008A RID: 138
	public class EditorTagView : EditorAItemView
	{
		// Token: 0x06000303 RID: 771 RVA: 0x00002C1C File Offset: 0x00000E1C
		public override void Initialize()
		{
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00002C1E File Offset: 0x00000E1E
		public void Prepare(ColorAndColorId colorId, Sorting sorting)
		{
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00002C20 File Offset: 0x00000E20
		public override void Spawn()
		{
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00002C22 File Offset: 0x00000E22
		public override void Hide()
		{
		}

		// Token: 0x06000307 RID: 775 RVA: 0x00002C24 File Offset: 0x00000E24
		public override void Show()
		{
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00002C26 File Offset: 0x00000E26
		public void SetSortOrder(int sortOrder)
		{
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00002C28 File Offset: 0x00000E28
		public void SetSortingLayer(string sortingLayerName)
		{
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00002C2A File Offset: 0x00000E2A
		public int GetSortOrder()
		{
			return 0;
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00002C2D File Offset: 0x00000E2D
		public override void Recycle()
		{
		}

		// Token: 0x04000209 RID: 521
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x0400020A RID: 522
		[SerializeField]
		private SortingGroup _sortingGroup;
	}
}
