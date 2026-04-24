using System;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.Board
{
	// Token: 0x02000865 RID: 2149
	[Serializable]
	public class MiniGameItemData
	{
		// Token: 0x040027C2 RID: 10178
		public MiniGameItemType Type;

		// Token: 0x040027C3 RID: 10179
		public int Width;

		// Token: 0x040027C4 RID: 10180
		public int Height;

		// Token: 0x040027C5 RID: 10181
		public Sprite Sprite;

		// Token: 0x040027C6 RID: 10182
		public Sprite SlotSprite;

		// Token: 0x040027C7 RID: 10183
		public MiniGameBoardItem ItemPrefab;

		// Token: 0x040027C8 RID: 10184
		public MiniGameBoardItemSlot ItemSlotPrefab;
	}
}
