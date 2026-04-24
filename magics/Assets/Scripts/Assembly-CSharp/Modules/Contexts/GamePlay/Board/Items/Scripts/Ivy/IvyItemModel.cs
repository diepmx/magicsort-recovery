using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Ivy
{
	// Token: 0x0200045A RID: 1114
	[Serializable]
	public class IvyItemModel : BlockerModel
	{
		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06001D42 RID: 7490 RVA: 0x00009F8A File Offset: 0x0000818A
		// (set) Token: 0x06001D43 RID: 7491 RVA: 0x00009F92 File Offset: 0x00008192
		public ColorId ColorId { get; set; }
	}
}
