using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Snitch;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle.Serialization;

namespace Modules.Contexts.GamePlay.Levels.Scripts.Serialization
{
	// Token: 0x02000397 RID: 919
	[Serializable]
	public class LevelModel
	{
		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060013FB RID: 5115 RVA: 0x000070D0 File Offset: 0x000052D0
		// (set) Token: 0x060013FC RID: 5116 RVA: 0x000070D8 File Offset: 0x000052D8
		public int ColorCount { get; set; }

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060013FD RID: 5117 RVA: 0x000070E1 File Offset: 0x000052E1
		// (set) Token: 0x060013FE RID: 5118 RVA: 0x000070E9 File Offset: 0x000052E9
		public int UniqueCurtainColorCount { get; set; }

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060013FF RID: 5119 RVA: 0x000070F2 File Offset: 0x000052F2
		// (set) Token: 0x06001400 RID: 5120 RVA: 0x000070FA File Offset: 0x000052FA
		public string LevelId { get; set; }

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06001401 RID: 5121 RVA: 0x00007103 File Offset: 0x00005303
		// (set) Token: 0x06001402 RID: 5122 RVA: 0x0000710B File Offset: 0x0000530B
		public List<BottleItemModel> BottleModels { get; set; }

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06001403 RID: 5123 RVA: 0x00007114 File Offset: 0x00005314
		// (set) Token: 0x06001404 RID: 5124 RVA: 0x0000711C File Offset: 0x0000531C
		public List<ExternalSnitchObject> ExternalSnitches { get; set; }
	}
}
