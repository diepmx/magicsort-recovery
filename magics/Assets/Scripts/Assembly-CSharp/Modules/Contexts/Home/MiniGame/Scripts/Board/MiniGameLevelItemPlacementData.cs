using System;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.Board
{
	// Token: 0x0200086A RID: 2154
	[Serializable]
	public class MiniGameLevelItemPlacementData
	{
		// Token: 0x17000CD0 RID: 3280
		// (get) Token: 0x060045B9 RID: 17849 RVA: 0x00016DA0 File Offset: 0x00014FA0
		public bool IsOverItem
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040027E0 RID: 10208
		public MiniGameItemType ItemType;

		// Token: 0x040027E1 RID: 10209
		public int CellIndex;

		// Token: 0x040027E2 RID: 10210
		public Vector3 SlotPosition;

		// Token: 0x040027E3 RID: 10211
		public float SlotMoveScale;
	}
}
