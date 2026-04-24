using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Ivy
{
	// Token: 0x02000096 RID: 150
	public class EditorIvyView : EditorAItemView
	{
		// Token: 0x06000390 RID: 912 RVA: 0x00002DAC File Offset: 0x00000FAC
		public override void Initialize()
		{
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00002DAE File Offset: 0x00000FAE
		public override void Spawn()
		{
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00002DB0 File Offset: 0x00000FB0
		public void Prepare(Sorting sorting, ColorAndColorId colorAndColorId)
		{
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00002DB2 File Offset: 0x00000FB2
		public override void Recycle()
		{
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00002DB4 File Offset: 0x00000FB4
		public override void Show()
		{
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00002DB6 File Offset: 0x00000FB6
		public override void Hide()
		{
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00002DB8 File Offset: 0x00000FB8
		private void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x04000232 RID: 562
		[SerializeField]
		private SpriteRenderer _spriteRendererForHeight1;

		// Token: 0x04000233 RID: 563
		[SerializeField]
		private SpriteRenderer _spriteRendererColor;
	}
}
