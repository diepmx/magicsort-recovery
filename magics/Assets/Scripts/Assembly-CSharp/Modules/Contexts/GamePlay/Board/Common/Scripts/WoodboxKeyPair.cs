using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water;
using Modules.Contexts.GamePlay.Levels.Scripts.Cell;

namespace Modules.Contexts.GamePlay.Board.Common.Scripts
{
	// Token: 0x0200048A RID: 1162
	public class WoodboxKeyPair
	{
		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x0600203B RID: 8251 RVA: 0x0000AF52 File Offset: 0x00009152
		// (set) Token: 0x0600203C RID: 8252 RVA: 0x0000AF5A File Offset: 0x0000915A
		public BottleItem BottleOfKey { get; set; }

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x0600203D RID: 8253 RVA: 0x0000AF63 File Offset: 0x00009163
		// (set) Token: 0x0600203E RID: 8254 RVA: 0x0000AF6B File Offset: 0x0000916B
		public WaterItem WaterOfKey { get; set; }

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x0600203F RID: 8255 RVA: 0x0000AF74 File Offset: 0x00009174
		// (set) Token: 0x06002040 RID: 8256 RVA: 0x0000AF7C File Offset: 0x0000917C
		public Cell CellOfKey { get; set; }

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06002041 RID: 8257 RVA: 0x0000AF85 File Offset: 0x00009185
		public List<BottleItem> BottlesOfWoodbox { get; }
	}
}
