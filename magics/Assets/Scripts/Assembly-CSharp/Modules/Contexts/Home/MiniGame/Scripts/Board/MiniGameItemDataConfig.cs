using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.Board
{
	// Token: 0x02000864 RID: 2148
	[CreateAssetMenu(fileName = "MiniGameItemDataConfig", menuName = "Configs/MiniGameItemDataConfig")]
	public class MiniGameItemDataConfig : ScriptableObject
	{
		// Token: 0x060045AF RID: 17839 RVA: 0x00016D69 File Offset: 0x00014F69
		public MiniGameItemData GetItemData(MiniGameItemType itemType)
		{
			return null;
		}

		// Token: 0x040027C1 RID: 10177
		public List<MiniGameItemData> Items;
	}
}
