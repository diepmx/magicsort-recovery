using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Snitch
{
	// Token: 0x02000444 RID: 1092
	[Serializable]
	public class SnitchItemModel : BlockerModel
	{
		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06001C25 RID: 7205 RVA: 0x00009AD9 File Offset: 0x00007CD9
		// (set) Token: 0x06001C26 RID: 7206 RVA: 0x00009AE1 File Offset: 0x00007CE1
		public SnitchItemType ItemType { get; set; }

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06001C27 RID: 7207 RVA: 0x00009AEA File Offset: 0x00007CEA
		// (set) Token: 0x06001C28 RID: 7208 RVA: 0x00009AF2 File Offset: 0x00007CF2
		public int[] TargetCellIndices { get; set; }

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06001C29 RID: 7209 RVA: 0x00009AFB File Offset: 0x00007CFB
		// (set) Token: 0x06001C2A RID: 7210 RVA: 0x00009B03 File Offset: 0x00007D03
		public int[] TargetBottleIndices { get; set; }
	}
}
