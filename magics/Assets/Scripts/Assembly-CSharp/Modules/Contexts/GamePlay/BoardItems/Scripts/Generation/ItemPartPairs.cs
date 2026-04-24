using System;
using System.Collections.Generic;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.Common.Scripts.Generation;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Generation
{
	// Token: 0x0200040B RID: 1035
	[CreateAssetMenu(fileName = "ItemPartPairs", menuName = "Factory/ItemPartPairs")]
	public class ItemPartPairs : ScriptableObject
	{
		// Token: 0x0600194A RID: 6474 RVA: 0x00008B07 File Offset: 0x00006D07
		public static AItemPart GenerateItemPart(ItemPartType itemPartType)
		{
			return null;
		}

		// Token: 0x04000D9A RID: 3482
		[SerializeField]
		public List<ItemPartPair> _pairs;
	}
}
