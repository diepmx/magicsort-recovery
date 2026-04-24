using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox
{
	// Token: 0x0200042F RID: 1071
	[Serializable]
	public class WoodboxItemModel : OverlayBlockerModel
	{
		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06001AA4 RID: 6820 RVA: 0x0000929E File Offset: 0x0000749E
		// (set) Token: 0x06001AA5 RID: 6821 RVA: 0x000092A6 File Offset: 0x000074A6
		public WoodboxKeyType WoodboxKeyType { get; set; }
	}
}
