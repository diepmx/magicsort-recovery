using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Frog
{
	// Token: 0x0200009C RID: 156
	public class EditorFrogView : EditorAItemView
	{
		// Token: 0x060003D8 RID: 984 RVA: 0x00002E76 File Offset: 0x00001076
		public override void Initialize()
		{
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00002E78 File Offset: 0x00001078
		public override void Spawn()
		{
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00002E7A File Offset: 0x0000107A
		public void Prepare(Sorting sorting, int id)
		{
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00002E7C File Offset: 0x0000107C
		public override void Recycle()
		{
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00002E7E File Offset: 0x0000107E
		public override void Show()
		{
		}

		// Token: 0x060003DD RID: 989 RVA: 0x00002E80 File Offset: 0x00001080
		public override void Hide()
		{
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00002E82 File Offset: 0x00001082
		private void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x04000245 RID: 581
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04000246 RID: 582
		[SerializeField]
		private SortingGroup _sortingGroup;

		// Token: 0x04000247 RID: 583
		[SerializeField]
		private TextMeshPro _idText;
	}
}
