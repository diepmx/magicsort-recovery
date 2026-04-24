using System;
using System.Collections.Generic;

namespace Modules.Contexts.Application.TrackingSystems.Scripts
{
	// Token: 0x02000B58 RID: 2904
	[Serializable]
	public class AdjustStatConfigModel
	{
		// Token: 0x170012D2 RID: 4818
		// (get) Token: 0x060063DF RID: 25567 RVA: 0x000207E8 File Offset: 0x0001E9E8
		// (set) Token: 0x060063E0 RID: 25568 RVA: 0x000207F0 File Offset: 0x0001E9F0
		public List<AdjustLevelStatModel> LevelStatModels { get; set; }

		// Token: 0x170012D3 RID: 4819
		// (get) Token: 0x060063E1 RID: 25569 RVA: 0x000207F9 File Offset: 0x0001E9F9
		// (set) Token: 0x060063E2 RID: 25570 RVA: 0x00020801 File Offset: 0x0001EA01
		public List<AdjustIAPStatModel> IAPStatModels { get; set; }
	}
}
