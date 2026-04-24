using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Duck
{
	// Token: 0x02000477 RID: 1143
	[Serializable]
	public class DuckItemModel : BlockerModel
	{
		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06001EDD RID: 7901 RVA: 0x0000A830 File Offset: 0x00008A30
		// (set) Token: 0x06001EDE RID: 7902 RVA: 0x0000A838 File Offset: 0x00008A38
		public DuckType DuckType { get; set; }
	}
}
