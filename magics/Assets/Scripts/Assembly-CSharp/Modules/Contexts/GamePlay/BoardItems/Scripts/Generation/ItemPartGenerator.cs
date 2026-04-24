using System;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.Common.Scripts.Pool;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Generation
{
	// Token: 0x0200040A RID: 1034
	public class ItemPartGenerator : IGenerator<AItemPart>
	{
		// Token: 0x06001948 RID: 6472 RVA: 0x00008AFC File Offset: 0x00006CFC
		public ItemPartGenerator(ItemPartType itemPartType, AItemPartView itemPartViewPrefab, ITransform parent)
		{
		}

		// Token: 0x06001949 RID: 6473 RVA: 0x00008B04 File Offset: 0x00006D04
		public AItemPart Generate()
		{
			return null;
		}

		// Token: 0x04000D97 RID: 3479
		private readonly ItemPartType _itemPartType;

		// Token: 0x04000D98 RID: 3480
		private readonly AItemPartView _itemPartViewPrefab;

		// Token: 0x04000D99 RID: 3481
		private readonly ITransform _parent;
	}
}
