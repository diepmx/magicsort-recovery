using System;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Duck;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Duck
{
	// Token: 0x020000A1 RID: 161
	public class EditorDuckView : EditorAItemView
	{
		// Token: 0x06000411 RID: 1041 RVA: 0x00002F21 File Offset: 0x00001121
		public override void Initialize()
		{
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00002F23 File Offset: 0x00001123
		public override void Spawn()
		{
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00002F25 File Offset: 0x00001125
		public void Prepare(Sorting sorting, DuckType duckType)
		{
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00002F27 File Offset: 0x00001127
		public override void Recycle()
		{
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00002F29 File Offset: 0x00001129
		public override void Show()
		{
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x00002F2B File Offset: 0x0000112B
		public override void Hide()
		{
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00002F2D File Offset: 0x0000112D
		private void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x04000259 RID: 601
		[SerializeField]
		private SpriteRenderer _spriteRenderer;
	}
}
