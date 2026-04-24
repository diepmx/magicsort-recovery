using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;

namespace Modules.Contexts.GamePlay.Levels.Scripts.Serialization
{
	// Token: 0x02000395 RID: 917
	public class DailyLevelAndLevelConfigModel
	{
		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x060013DB RID: 5083 RVA: 0x00006FC1 File Offset: 0x000051C1
		// (set) Token: 0x060013DC RID: 5084 RVA: 0x00006FC9 File Offset: 0x000051C9
		public string LevelNameForUsers { get; set; }

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060013DD RID: 5085 RVA: 0x00006FD2 File Offset: 0x000051D2
		// (set) Token: 0x060013DE RID: 5086 RVA: 0x00006FDA File Offset: 0x000051DA
		public LevelConfigModel LevelConfigModel { get; set; }

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x060013DF RID: 5087 RVA: 0x00006FE3 File Offset: 0x000051E3
		// (set) Token: 0x060013E0 RID: 5088 RVA: 0x00006FEB File Offset: 0x000051EB
		public LevelModel LevelModel { get; set; }

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x060013E1 RID: 5089 RVA: 0x00006FF4 File Offset: 0x000051F4
		// (set) Token: 0x060013E2 RID: 5090 RVA: 0x00006FFC File Offset: 0x000051FC
		public List<LevelModel> LevelModels { get; set; }

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x060013E3 RID: 5091 RVA: 0x00007005 File Offset: 0x00005205
		// (set) Token: 0x060013E4 RID: 5092 RVA: 0x0000700D File Offset: 0x0000520D
		public string SelectedSeedId { get; set; }
	}
}
