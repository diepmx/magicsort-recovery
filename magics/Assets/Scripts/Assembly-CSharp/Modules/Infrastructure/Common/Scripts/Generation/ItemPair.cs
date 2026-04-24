using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;

namespace Modules.Infrastructure.Common.Scripts.Generation
{
	// Token: 0x020002C5 RID: 709
	[Serializable]
	public class ItemPair
	{
		// Token: 0x040005FF RID: 1535
		public ItemType _type;

		// Token: 0x04000600 RID: 1536
		public AItemView _prefab;

		// Token: 0x04000601 RID: 1537
		public int _size;
	}
}
