using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Switch
{
	// Token: 0x02000439 RID: 1081
	[Serializable]
	public class ToggleItemModel : BlockerModel
	{
		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06001AE9 RID: 6889 RVA: 0x0000938C File Offset: 0x0000758C
		// (set) Token: 0x06001AEA RID: 6890 RVA: 0x00009394 File Offset: 0x00007594
		public bool IsOn { get; set; }
	}
}
