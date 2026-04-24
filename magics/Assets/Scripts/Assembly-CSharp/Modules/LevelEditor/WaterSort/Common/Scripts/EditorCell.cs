using System;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.QuestionMark;
using Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems.Water;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.Common.Scripts
{
	// Token: 0x02000070 RID: 112
	public class EditorCell
	{
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060001CA RID: 458 RVA: 0x0000283B File Offset: 0x00000A3B
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00002843 File Offset: 0x00000A43
		public Vector3 LocalPosition { get; private set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060001CC RID: 460 RVA: 0x0000284C File Offset: 0x00000A4C
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00002854 File Offset: 0x00000A54
		public EditorWaterItem WaterItem { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001CE RID: 462 RVA: 0x0000285D File Offset: 0x00000A5D
		// (set) Token: 0x060001CF RID: 463 RVA: 0x00002865 File Offset: 0x00000A65
		public EditorQuestionMarkItem QuestionMarkItem { get; set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x0000286E File Offset: 0x00000A6E
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x00002876 File Offset: 0x00000A76
		public EditorAItem OverBoardItem { get; set; }

		// Token: 0x060001D2 RID: 466 RVA: 0x0000287F File Offset: 0x00000A7F
		public EditorCell(Vector3 localPosition)
		{
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00002887 File Offset: 0x00000A87
		public void Recycle()
		{
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00002889 File Offset: 0x00000A89
		public bool HasQuestionMark()
		{
			return false;
		}
	}
}
