using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.Common.Scripts.Generation;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Generation
{
	// Token: 0x0200040F RID: 1039
	[CreateAssetMenu(fileName = "Items", menuName = "Factory/Items")]
	public class ItemPairs : ScriptableObject
	{
		// Token: 0x06001969 RID: 6505 RVA: 0x00008B6F File Offset: 0x00006D6F
		public static AItem GenerateItem(ItemType itemType)
		{
			return null;
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x00028B1C File Offset: 0x00026D1C
		public static ItemType ToItemType(int itemId)
		{
			return ItemType.None;
		}

		// Token: 0x0600196B RID: 6507 RVA: 0x00008B72 File Offset: 0x00006D72
		public static int ToItemId(ItemType itemType)
		{
			return 0;
		}

		// Token: 0x04000DA8 RID: 3496
		[SerializeField]
		public List<ItemPair> _pairs;
	}
}
