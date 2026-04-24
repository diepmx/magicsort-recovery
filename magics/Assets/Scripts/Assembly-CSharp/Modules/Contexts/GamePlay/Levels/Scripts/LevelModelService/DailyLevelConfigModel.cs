using System;
using System.Collections.Generic;

namespace Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService
{
	// Token: 0x020003AE RID: 942
	[Serializable]
	public class DailyLevelConfigModel
	{
		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x060014B0 RID: 5296 RVA: 0x000074D6 File Offset: 0x000056D6
		// (set) Token: 0x060014B1 RID: 5297 RVA: 0x000074DE File Offset: 0x000056DE
		public List<string> Seeds { get; set; }

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x060014B2 RID: 5298 RVA: 0x000074E7 File Offset: 0x000056E7
		// (set) Token: 0x060014B3 RID: 5299 RVA: 0x000074EF File Offset: 0x000056EF
		public int LevelDuration { get; set; }

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x060014B4 RID: 5300 RVA: 0x000074F8 File Offset: 0x000056F8
		// (set) Token: 0x060014B5 RID: 5301 RVA: 0x00007500 File Offset: 0x00005700
		public int EmptyBottleCount { get; set; }

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x060014B6 RID: 5302 RVA: 0x00007509 File Offset: 0x00005709
		// (set) Token: 0x060014B7 RID: 5303 RVA: 0x00007511 File Offset: 0x00005711
		public int FilledBottleCount { get; set; }
	}
}
