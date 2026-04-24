using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox
{
	// Token: 0x02000432 RID: 1074
	[Serializable]
	public class WoodboxKeyItemModel : BlockerModel
	{
		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06001AC0 RID: 6848 RVA: 0x000092FF File Offset: 0x000074FF
		// (set) Token: 0x06001AC1 RID: 6849 RVA: 0x00009307 File Offset: 0x00007507
		public WoodboxKeyType WoodboxKeyType { get; set; }
	}
}
