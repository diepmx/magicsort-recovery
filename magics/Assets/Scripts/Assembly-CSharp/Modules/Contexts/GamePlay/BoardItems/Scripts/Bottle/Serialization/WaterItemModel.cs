using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle.Serialization
{
	// Token: 0x02000408 RID: 1032
	public class WaterItemModel : ItemModel, IHaveWaterModel
	{
		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x0600193C RID: 6460 RVA: 0x00008AC6 File Offset: 0x00006CC6
		// (set) Token: 0x0600193D RID: 6461 RVA: 0x00008ACE File Offset: 0x00006CCE
		public ColorId ColorId { get; set; }
	}
}
