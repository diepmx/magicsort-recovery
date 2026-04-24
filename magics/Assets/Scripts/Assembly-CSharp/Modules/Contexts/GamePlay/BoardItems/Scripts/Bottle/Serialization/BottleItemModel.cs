using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.Levels.Scripts.Cell;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle.Serialization
{
	// Token: 0x02000407 RID: 1031
	public class BottleItemModel : ItemModel
	{
		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06001933 RID: 6451 RVA: 0x00008A7A File Offset: 0x00006C7A
		// (set) Token: 0x06001934 RID: 6452 RVA: 0x00008A82 File Offset: 0x00006C82
		public Vector3 Position { get; set; }

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06001935 RID: 6453 RVA: 0x00008A8B File Offset: 0x00006C8B
		// (set) Token: 0x06001936 RID: 6454 RVA: 0x00008A93 File Offset: 0x00006C93
		public List<CellModel> Cells { get; set; }

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06001937 RID: 6455 RVA: 0x00008A9C File Offset: 0x00006C9C
		// (set) Token: 0x06001938 RID: 6456 RVA: 0x00008AA4 File Offset: 0x00006CA4
		public List<BlockerModel> OverItemModels { get; set; }

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06001939 RID: 6457 RVA: 0x00008AAD File Offset: 0x00006CAD
		// (set) Token: 0x0600193A RID: 6458 RVA: 0x00008AB5 File Offset: 0x00006CB5
		public OverlayBlockerModel OverlayItemModel { get; set; }
	}
}
