using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Duck
{
	// Token: 0x02000472 RID: 1138
	[Serializable]
	public class DuckHouseItemModel : OverlayBlockerModel
	{
		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06001EAB RID: 7851 RVA: 0x0000A798 File Offset: 0x00008998
		// (set) Token: 0x06001EAC RID: 7852 RVA: 0x0000A7A0 File Offset: 0x000089A0
		public DuckType DuckType { get; set; }
	}
}
