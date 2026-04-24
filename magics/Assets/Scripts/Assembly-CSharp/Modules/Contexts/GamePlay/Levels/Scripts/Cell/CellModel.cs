using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Levels.Scripts.Cell
{
	// Token: 0x020003B6 RID: 950
	public class CellModel
	{
		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06001519 RID: 5401 RVA: 0x000076BA File Offset: 0x000058BA
		// (set) Token: 0x0600151A RID: 5402 RVA: 0x000076C2 File Offset: 0x000058C2
		public Vector3 LocalPosition { get; set; }

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x0600151B RID: 5403 RVA: 0x000076CB File Offset: 0x000058CB
		// (set) Token: 0x0600151C RID: 5404 RVA: 0x000076D3 File Offset: 0x000058D3
		public ItemModel ItemModel { get; set; }

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x0600151D RID: 5405 RVA: 0x000076DC File Offset: 0x000058DC
		// (set) Token: 0x0600151E RID: 5406 RVA: 0x000076E4 File Offset: 0x000058E4
		public BlockerModel BlockerModel { get; set; }
	}
}
