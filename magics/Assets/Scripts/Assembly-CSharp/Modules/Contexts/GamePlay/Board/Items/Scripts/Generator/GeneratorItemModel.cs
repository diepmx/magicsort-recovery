using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Generator
{
	// Token: 0x02000461 RID: 1121
	[Serializable]
	public class GeneratorItemModel : BlockerModel
	{
		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06001DA5 RID: 7589 RVA: 0x0000A09B File Offset: 0x0000829B
		// (set) Token: 0x06001DA6 RID: 7590 RVA: 0x0000A0A3 File Offset: 0x000082A3
		public ColorId[] ColorIds { get; set; }
	}
}
