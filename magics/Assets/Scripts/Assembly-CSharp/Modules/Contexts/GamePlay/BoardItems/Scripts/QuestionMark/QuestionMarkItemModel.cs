using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.QuestionMark
{
	// Token: 0x020003DD RID: 989
	public class QuestionMarkItemModel : BlockerModel, IHaveWaterModel
	{
		// Token: 0x17000339 RID: 825
		// (get) Token: 0x060016A2 RID: 5794 RVA: 0x00007E71 File Offset: 0x00006071
		// (set) Token: 0x060016A3 RID: 5795 RVA: 0x00007E79 File Offset: 0x00006079
		public ColorId ColorId { get; set; }
	}
}
