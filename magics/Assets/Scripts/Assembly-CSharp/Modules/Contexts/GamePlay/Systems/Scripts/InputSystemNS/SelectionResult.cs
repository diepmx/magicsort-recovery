using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water;
using Modules.Contexts.GamePlay.Levels.Scripts.Cell;

namespace Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS
{
	// Token: 0x02000336 RID: 822
	public class SelectionResult
	{
		// Token: 0x06000FA2 RID: 4002 RVA: 0x00005A13 File Offset: 0x00003C13
		public static SelectionResult GetSelectionResult(WaterItem originBottleTopWater, List<Cell> cells, BottleItem targetBottle)
		{
			return null;
		}

		// Token: 0x0400088D RID: 2189
		public ColorAndColorId WaterColorAndColorId;

		// Token: 0x0400088E RID: 2190
		public int WaterHeightToMove;

		// Token: 0x0400088F RID: 2191
		public int TargetBottleWaterHeightOld;

		// Token: 0x04000890 RID: 2192
		public int TargetBottleWaterHeightNew;

		// Token: 0x04000891 RID: 2193
		public int OriginBottleWaterHeightOld;

		// Token: 0x04000892 RID: 2194
		public int OriginBottleWaterHeightNew;
	}
}
