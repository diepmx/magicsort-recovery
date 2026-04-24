using System;
using System.Collections.Generic;

namespace Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService
{
	// Token: 0x020003AF RID: 943
	[Serializable]
	public class LevelSeedCacheData
	{
		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x060014B9 RID: 5305 RVA: 0x00007522 File Offset: 0x00005722
		// (set) Token: 0x060014BA RID: 5306 RVA: 0x0000752A File Offset: 0x0000572A
		public List<string> DlbSeeds { get; set; }

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x060014BB RID: 5307 RVA: 0x00007533 File Offset: 0x00005733
		// (set) Token: 0x060014BC RID: 5308 RVA: 0x0000753B File Offset: 0x0000573B
		public List<string> Seeds { get; set; }

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x060014BD RID: 5309 RVA: 0x00007544 File Offset: 0x00005744
		// (set) Token: 0x060014BE RID: 5310 RVA: 0x0000754C File Offset: 0x0000574C
		public int DlbCap { get; set; }

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x060014BF RID: 5311 RVA: 0x00007555 File Offset: 0x00005755
		// (set) Token: 0x060014C0 RID: 5312 RVA: 0x0000755D File Offset: 0x0000575D
		public string SlSeed { get; set; }
	}
}
