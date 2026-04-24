using System;

namespace Modules.Contexts.Home.MiniGame.Scripts
{
	// Token: 0x0200083A RID: 2106
	[Serializable]
	public class MiniGameModel
	{
		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x060043AD RID: 17325 RVA: 0x00016530 File Offset: 0x00014730
		// (set) Token: 0x060043AE RID: 17326 RVA: 0x00016538 File Offset: 0x00014738
		public bool IsEventIntroducedEverInLifeTime { get; set; }

		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x060043AF RID: 17327 RVA: 0x00016541 File Offset: 0x00014741
		// (set) Token: 0x060043B0 RID: 17328 RVA: 0x00016549 File Offset: 0x00014749
		public MiniGameCacheModel CacheModel { get; set; }
	}
}
