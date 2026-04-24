using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Tag
{
	// Token: 0x02000440 RID: 1088
	[Serializable]
	public class TagItemModel : BlockerModel
	{
		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06001BF4 RID: 7156 RVA: 0x00009A0B File Offset: 0x00007C0B
		// (set) Token: 0x06001BF5 RID: 7157 RVA: 0x00009A13 File Offset: 0x00007C13
		public ColorId ColorId { get; set; }
	}
}
