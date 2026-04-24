using System;

namespace Modules.Contexts.Home.ChampionsLeague.Services
{
	// Token: 0x02000ADD RID: 2781
	public class ChampionsLeagueSessionCacheModel
	{
		// Token: 0x17001185 RID: 4485
		// (get) Token: 0x06005DEA RID: 24042 RVA: 0x0001E87D File Offset: 0x0001CA7D
		// (set) Token: 0x06005DEB RID: 24043 RVA: 0x0001E885 File Offset: 0x0001CA85
		public bool IsForcedJoinPopupShown { get; set; }

		// Token: 0x17001186 RID: 4486
		// (get) Token: 0x06005DEC RID: 24044 RVA: 0x0001E88E File Offset: 0x0001CA8E
		// (set) Token: 0x06005DED RID: 24045 RVA: 0x0001E896 File Offset: 0x0001CA96
		public bool IsForcedClaimPopupShown { get; set; }

		// Token: 0x17001187 RID: 4487
		// (get) Token: 0x06005DEE RID: 24046 RVA: 0x0001E89F File Offset: 0x0001CA9F
		// (set) Token: 0x06005DEF RID: 24047 RVA: 0x0001E8A7 File Offset: 0x0001CAA7
		public bool IsForcedProgressIncreaseLeaderboardPopupShown { get; set; }
	}
}
