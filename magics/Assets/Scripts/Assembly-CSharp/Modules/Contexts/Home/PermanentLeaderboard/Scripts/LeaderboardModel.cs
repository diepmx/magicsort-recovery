using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.PermanentLeaderboard.Scripts
{
	// Token: 0x02000753 RID: 1875
	[Serializable]
	public class LeaderboardModel
	{
		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x06003AF0 RID: 15088 RVA: 0x0001371E File Offset: 0x0001191E
		// (set) Token: 0x06003AF1 RID: 15089 RVA: 0x00013726 File Offset: 0x00011926
		public List<LeaderboardPlayer> WorldLeaderboard { get; set; }

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x06003AF2 RID: 15090 RVA: 0x0001372F File Offset: 0x0001192F
		// (set) Token: 0x06003AF3 RID: 15091 RVA: 0x00013737 File Offset: 0x00011937
		public List<LeaderboardPlayer> CountryLeaderboard { get; set; }

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x06003AF4 RID: 15092 RVA: 0x00013740 File Offset: 0x00011940
		// (set) Token: 0x06003AF5 RID: 15093 RVA: 0x00013748 File Offset: 0x00011948
		public string Country { get; set; }
	}
}
