using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Safe
{
	// Token: 0x0200044E RID: 1102
	[Serializable]
	public class SafeItemModel : OverlayBlockerModel
	{
		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06001CBC RID: 7356 RVA: 0x00009DE1 File Offset: 0x00007FE1
		// (set) Token: 0x06001CBD RID: 7357 RVA: 0x00009DE9 File Offset: 0x00007FE9
		public SafeType SafeType { get; set; }

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06001CBE RID: 7358 RVA: 0x00009DF2 File Offset: 0x00007FF2
		// (set) Token: 0x06001CBF RID: 7359 RVA: 0x00009DFA File Offset: 0x00007FFA
		public int RequiredAmount { get; set; }
	}
}
