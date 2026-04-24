using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Shelf
{
	// Token: 0x02000449 RID: 1097
	public static class ShelfUtil
	{
		// Token: 0x06001C6A RID: 7274 RVA: 0x00028D20 File Offset: 0x00026F20
		public static Bounds CalculateShelfBounds(List<BottleItem> belongingBottles, bool hasBottleLeftSideOfSegment, bool hasBottleRightSideOfSegment)
		{
			return default(Bounds);
		}

		// Token: 0x04000F55 RID: 3925
		private const float PaddingX = 1f;

		// Token: 0x04000F56 RID: 3926
		private const float PaddingXForEdge = 120f;
	}
}
