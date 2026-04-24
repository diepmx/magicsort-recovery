using System;
using Modules.Infrastructure.UI.Common.Scripts;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.MagicSeal
{
	// Token: 0x02000458 RID: 1112
	public struct SealViewSorting
	{
		// Token: 0x06001D2E RID: 7470 RVA: 0x00028DC8 File Offset: 0x00026FC8
		public SealViewSorting(Sorting front, Sorting top, Sorting bottom, bool isBottomCell)
		{
			this.Front = default(Sorting);
			this.Top = default(Sorting);
			this.Bottom = default(Sorting);
			this.IsBottomCell = false;
		}

		// Token: 0x04000FC3 RID: 4035
		public Sorting Front;

		// Token: 0x04000FC4 RID: 4036
		public Sorting Top;

		// Token: 0x04000FC5 RID: 4037
		public Sorting Bottom;

		// Token: 0x04000FC6 RID: 4038
		public bool IsBottomCell;
	}
}
