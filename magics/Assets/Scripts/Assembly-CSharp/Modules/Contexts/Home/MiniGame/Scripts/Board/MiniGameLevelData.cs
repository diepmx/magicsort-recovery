using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.Board
{
	// Token: 0x02000869 RID: 2153
	[Serializable]
	public class MiniGameLevelData
	{
		// Token: 0x060045B7 RID: 17847 RVA: 0x00016D95 File Offset: 0x00014F95
		public int GetTotalCellHealth()
		{
			return 0;
		}

		// Token: 0x040027DE RID: 10206
		public Vector2Int BoardSize;

		// Token: 0x040027DF RID: 10207
		public List<MiniGameLevelItemPlacementData> ItemPlacements;
	}
}
