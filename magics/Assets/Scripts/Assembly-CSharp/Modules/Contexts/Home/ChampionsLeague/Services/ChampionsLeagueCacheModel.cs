using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.ChampionsLeague.Services
{
	// Token: 0x02000ADC RID: 2780
	public class ChampionsLeagueCacheModel
	{
		// Token: 0x17001184 RID: 4484
		// (get) Token: 0x06005DE7 RID: 24039 RVA: 0x0001E864 File Offset: 0x0001CA64
		// (set) Token: 0x06005DE8 RID: 24040 RVA: 0x0001E86C File Offset: 0x0001CA6C
		public List<ChampionsLeagueLeaderboardPlayer> Players { get; set; }

		// Token: 0x040036BA RID: 14010
		public int? LastSeenRank;

		// Token: 0x040036BB RID: 14011
		public int? LastSeenScore;

		// Token: 0x040036BC RID: 14012
		public int PreviousScore;

		// Token: 0x040036BD RID: 14013
		public bool? LastSeenPromotionZoneState;

		// Token: 0x040036BE RID: 14014
		public bool IsPosterSelected;
	}
}
