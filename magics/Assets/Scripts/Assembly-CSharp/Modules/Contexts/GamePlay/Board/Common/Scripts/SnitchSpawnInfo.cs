using System;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Snitch;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water;
using Modules.Contexts.GamePlay.Levels.Scripts.Cell;

namespace Modules.Contexts.GamePlay.Board.Common.Scripts
{
	// Token: 0x0200048E RID: 1166
	public class SnitchSpawnInfo
	{
		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06002051 RID: 8273 RVA: 0x0000B009 File Offset: 0x00009209
		// (set) Token: 0x06002052 RID: 8274 RVA: 0x0000B011 File Offset: 0x00009211
		public BottleItem Bottle { get; set; }

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06002053 RID: 8275 RVA: 0x0000B01A File Offset: 0x0000921A
		// (set) Token: 0x06002054 RID: 8276 RVA: 0x0000B022 File Offset: 0x00009222
		public WaterItem Water { get; set; }

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06002055 RID: 8277 RVA: 0x0000B02B File Offset: 0x0000922B
		// (set) Token: 0x06002056 RID: 8278 RVA: 0x0000B033 File Offset: 0x00009233
		public Cell Cell { get; set; }

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06002057 RID: 8279 RVA: 0x0000B03C File Offset: 0x0000923C
		// (set) Token: 0x06002058 RID: 8280 RVA: 0x0000B044 File Offset: 0x00009244
		public SnitchItemType Type { get; set; }

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06002059 RID: 8281 RVA: 0x0000B04D File Offset: 0x0000924D
		// (set) Token: 0x0600205A RID: 8282 RVA: 0x0000B055 File Offset: 0x00009255
		public int[] TargetCellIndices { get; set; }

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x0600205B RID: 8283 RVA: 0x0000B05E File Offset: 0x0000925E
		// (set) Token: 0x0600205C RID: 8284 RVA: 0x0000B066 File Offset: 0x00009266
		public int[] TargetBottleIndices { get; set; }

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x0600205D RID: 8285 RVA: 0x0000B06F File Offset: 0x0000926F
		// (set) Token: 0x0600205E RID: 8286 RVA: 0x0000B077 File Offset: 0x00009277
		public SnitchItem SpawnedSnitchItem { get; set; }
	}
}
