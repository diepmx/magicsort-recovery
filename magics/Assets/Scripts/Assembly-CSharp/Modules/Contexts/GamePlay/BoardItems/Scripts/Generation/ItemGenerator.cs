using System;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.Common.Scripts.Pool;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Generation
{
	// Token: 0x0200040E RID: 1038
	public class ItemGenerator : IGenerator<AItem>
	{
		// Token: 0x06001967 RID: 6503 RVA: 0x00008B64 File Offset: 0x00006D64
		public ItemGenerator(ItemType itemType, AItemView itemViewPrefab, ITransform parent)
		{
		}

		// Token: 0x06001968 RID: 6504 RVA: 0x00008B6C File Offset: 0x00006D6C
		public AItem Generate()
		{
			return null;
		}

		// Token: 0x04000DA5 RID: 3493
		private readonly ItemType _itemType;

		// Token: 0x04000DA6 RID: 3494
		private readonly AItemView _itemViewPrefab;

		// Token: 0x04000DA7 RID: 3495
		private readonly ITransform _parent;
	}
}
