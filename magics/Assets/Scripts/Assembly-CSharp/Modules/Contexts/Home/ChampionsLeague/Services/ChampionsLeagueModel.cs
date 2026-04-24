using System;

namespace Modules.Contexts.Home.ChampionsLeague.Services
{
	// Token: 0x02000ADF RID: 2783
	public class ChampionsLeagueModel
	{
		// Token: 0x17001195 RID: 4501
		// (get) Token: 0x06005E0C RID: 24076 RVA: 0x0001E99D File Offset: 0x0001CB9D
		// (set) Token: 0x06005E0D RID: 24077 RVA: 0x0001E9A5 File Offset: 0x0001CBA5
		public ChampionsLeagueSyncModel SyncModel { get; set; }

		// Token: 0x17001196 RID: 4502
		// (get) Token: 0x06005E0E RID: 24078 RVA: 0x0001E9AE File Offset: 0x0001CBAE
		// (set) Token: 0x06005E0F RID: 24079 RVA: 0x0001E9B6 File Offset: 0x0001CBB6
		public ChampionsLeagueCacheModel CacheModel { get; set; }
	}
}
