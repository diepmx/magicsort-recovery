using System;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using Modules.Infrastructure.Common.Scripts.Pool;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems
{
	// Token: 0x0200007F RID: 127
	public class EditorItemGenerator : IGenerator<EditorAItem>
	{
		// Token: 0x06000297 RID: 663 RVA: 0x00002AE1 File Offset: 0x00000CE1
		public EditorItemGenerator(ItemType itemType, EditorAItemView itemViewPrefab, ITransform parent)
		{
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00002AE9 File Offset: 0x00000CE9
		public EditorAItem Generate()
		{
			return null;
		}

		// Token: 0x040001E2 RID: 482
		private readonly ItemType _itemType;

		// Token: 0x040001E3 RID: 483
		private readonly EditorAItemView _itemViewPrefab;

		// Token: 0x040001E4 RID: 484
		private readonly ITransform _parent;
	}
}
