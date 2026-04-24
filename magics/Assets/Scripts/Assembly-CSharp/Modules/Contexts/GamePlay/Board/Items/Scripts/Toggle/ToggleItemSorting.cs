using System;
using Modules.Infrastructure.UI.Common.Scripts;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Toggle
{
	// Token: 0x0200043D RID: 1085
	public struct ToggleItemSorting
	{
		// Token: 0x06001B72 RID: 7026 RVA: 0x00028C3C File Offset: 0x00026E3C
		public ToggleItemSorting(Sorting toggleItemOpened, Sorting toggleItemClosed, Sorting capLid, Sorting neckRope, Sorting shortRope, Sorting curvedRope)
		{
			this.ToggleItemOpened = default(Sorting);
			this.ToggleItemClosed = default(Sorting);
			this.CapLid = default(Sorting);
			this.NeckRope = default(Sorting);
			this.ShortRope = default(Sorting);
			this.CurvedRope = default(Sorting);
		}

		// Token: 0x04000ED7 RID: 3799
		public Sorting ToggleItemOpened;

		// Token: 0x04000ED8 RID: 3800
		public Sorting ToggleItemClosed;

		// Token: 0x04000ED9 RID: 3801
		public Sorting CapLid;

		// Token: 0x04000EDA RID: 3802
		public Sorting NeckRope;

		// Token: 0x04000EDB RID: 3803
		public Sorting ShortRope;

		// Token: 0x04000EDC RID: 3804
		public Sorting CurvedRope;
	}
}
