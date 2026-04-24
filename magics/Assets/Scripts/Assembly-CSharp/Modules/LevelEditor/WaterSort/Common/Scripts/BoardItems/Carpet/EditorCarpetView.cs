using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using TMPro;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Carpet
{
	// Token: 0x020000A7 RID: 167
	public class EditorCarpetView : EditorAItemView
	{
		// Token: 0x06000454 RID: 1108 RVA: 0x00002FDA File Offset: 0x000011DA
		public override void Initialize()
		{
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00002FDC File Offset: 0x000011DC
		public void Prepare(int id)
		{
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00002FDE File Offset: 0x000011DE
		public override void Spawn()
		{
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00002FE0 File Offset: 0x000011E0
		public void HideStaticView()
		{
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00002FE2 File Offset: 0x000011E2
		public override void Hide()
		{
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00002FE4 File Offset: 0x000011E4
		public override void Show()
		{
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00002FE6 File Offset: 0x000011E6
		public void SetSortOrder(int sortOrder)
		{
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00002FE8 File Offset: 0x000011E8
		public void SetSortingLayer(string sortingLayerName)
		{
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00002FEA File Offset: 0x000011EA
		public int GetSortOrder()
		{
			return 0;
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00002FED File Offset: 0x000011ED
		public override void Recycle()
		{
		}

		// Token: 0x04000265 RID: 613
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04000266 RID: 614
		[SerializeField]
		private TextMeshPro _textMeshPro;
	}
}
