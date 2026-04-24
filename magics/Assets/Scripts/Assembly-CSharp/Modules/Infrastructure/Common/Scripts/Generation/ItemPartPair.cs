using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;

namespace Modules.Infrastructure.Common.Scripts.Generation
{
	// Token: 0x020002C4 RID: 708
	[Serializable]
	public class ItemPartPair
	{
		// Token: 0x040005FC RID: 1532
		public ItemPartType _type;

		// Token: 0x040005FD RID: 1533
		public AItemPartView _prefab;

		// Token: 0x040005FE RID: 1534
		public int _size;
	}
}
