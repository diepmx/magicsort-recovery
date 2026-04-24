using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water;
using Modules.Contexts.GamePlay.Levels.Scripts.Cell;

namespace Modules.Contexts.GamePlay.Board.Common.Scripts
{
	// Token: 0x0200048D RID: 1165
	public class DuckInfo
	{
		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x0600204A RID: 8266 RVA: 0x0000AFCE File Offset: 0x000091CE
		// (set) Token: 0x0600204B RID: 8267 RVA: 0x0000AFD6 File Offset: 0x000091D6
		public BottleItem BottleOfDuck { get; set; }

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x0600204C RID: 8268 RVA: 0x0000AFDF File Offset: 0x000091DF
		// (set) Token: 0x0600204D RID: 8269 RVA: 0x0000AFE7 File Offset: 0x000091E7
		public WaterItem WaterOfDuck { get; set; }

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x0600204E RID: 8270 RVA: 0x0000AFF0 File Offset: 0x000091F0
		// (set) Token: 0x0600204F RID: 8271 RVA: 0x0000AFF8 File Offset: 0x000091F8
		public Cell CellOfDuck { get; set; }
	}
}
