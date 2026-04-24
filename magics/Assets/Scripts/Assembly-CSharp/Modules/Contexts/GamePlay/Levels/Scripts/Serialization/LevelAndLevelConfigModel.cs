using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Contexts.Home.Daily.Scripts;

namespace Modules.Contexts.GamePlay.Levels.Scripts.Serialization
{
	// Token: 0x02000396 RID: 918
	public class LevelAndLevelConfigModel
	{
		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x060013E6 RID: 5094 RVA: 0x0000701E File Offset: 0x0000521E
		// (set) Token: 0x060013E7 RID: 5095 RVA: 0x00007026 File Offset: 0x00005226
		public string LevelNameForUsers { get; set; }

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x060013E8 RID: 5096 RVA: 0x0000702F File Offset: 0x0000522F
		// (set) Token: 0x060013E9 RID: 5097 RVA: 0x00007037 File Offset: 0x00005237
		public LevelConfigModel LevelConfigModel { get; set; }

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x060013EA RID: 5098 RVA: 0x00007040 File Offset: 0x00005240
		// (set) Token: 0x060013EB RID: 5099 RVA: 0x00007048 File Offset: 0x00005248
		public DailyLevelConfigModel DailyLevelConfigModel { get; set; }

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060013EC RID: 5100 RVA: 0x00007051 File Offset: 0x00005251
		// (set) Token: 0x060013ED RID: 5101 RVA: 0x00007059 File Offset: 0x00005259
		public LevelModel LevelModel { get; set; }

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060013EE RID: 5102 RVA: 0x00007062 File Offset: 0x00005262
		// (set) Token: 0x060013EF RID: 5103 RVA: 0x0000706A File Offset: 0x0000526A
		public List<LevelModel> LevelModels { get; set; }

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x060013F0 RID: 5104 RVA: 0x00007073 File Offset: 0x00005273
		// (set) Token: 0x060013F1 RID: 5105 RVA: 0x0000707B File Offset: 0x0000527B
		public string SelectedSeedId { get; set; }

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x060013F2 RID: 5106 RVA: 0x00007084 File Offset: 0x00005284
		// (set) Token: 0x060013F3 RID: 5107 RVA: 0x0000708C File Offset: 0x0000528C
		public DailyLevelInfo DailyLevelInfo { get; set; }

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x060013F4 RID: 5108 RVA: 0x00007095 File Offset: 0x00005295
		// (set) Token: 0x060013F5 RID: 5109 RVA: 0x0000709D File Offset: 0x0000529D
		public bool HasMagicBottle { get; set; }

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x060013F6 RID: 5110 RVA: 0x000070A6 File Offset: 0x000052A6
		// (set) Token: 0x060013F7 RID: 5111 RVA: 0x000070AE File Offset: 0x000052AE
		public bool HasSnitch { get; set; }

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060013F8 RID: 5112 RVA: 0x000070B7 File Offset: 0x000052B7
		// (set) Token: 0x060013F9 RID: 5113 RVA: 0x000070BF File Offset: 0x000052BF
		public int Attempt { get; set; }
	}
}
