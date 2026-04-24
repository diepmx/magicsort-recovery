using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200051C RID: 1308
	[Serializable]
	public class TeamsDataModel
	{
		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06002744 RID: 10052 RVA: 0x0000D42E File Offset: 0x0000B62E
		// (set) Token: 0x06002745 RID: 10053 RVA: 0x0000D436 File Offset: 0x0000B636
		public TeamsSyncModel SyncModel { get; set; }

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06002746 RID: 10054 RVA: 0x0000D43F File Offset: 0x0000B63F
		// (set) Token: 0x06002747 RID: 10055 RVA: 0x0000D447 File Offset: 0x0000B647
		public List<LeaderboardTeam> CountryLeaderboard { get; set; }

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06002748 RID: 10056 RVA: 0x0000D450 File Offset: 0x0000B650
		// (set) Token: 0x06002749 RID: 10057 RVA: 0x0000D458 File Offset: 0x0000B658
		public List<LeaderboardTeam> GlobalLeaderboard { get; set; }

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x0600274A RID: 10058 RVA: 0x0000D461 File Offset: 0x0000B661
		// (set) Token: 0x0600274B RID: 10059 RVA: 0x0000D469 File Offset: 0x0000B669
		public string CountryCode { get; set; }

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x0600274C RID: 10060 RVA: 0x0000D472 File Offset: 0x0000B672
		// (set) Token: 0x0600274D RID: 10061 RVA: 0x0000D47A File Offset: 0x0000B67A
		public bool IsUserBelongsToTeam { get; set; }

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x0600274E RID: 10062 RVA: 0x0000D483 File Offset: 0x0000B683
		// (set) Token: 0x0600274F RID: 10063 RVA: 0x0000D48B File Offset: 0x0000B68B
		public List<string> HelpedMessages { get; set; }

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06002750 RID: 10064 RVA: 0x0000D494 File Offset: 0x0000B694
		// (set) Token: 0x06002751 RID: 10065 RVA: 0x0000D49C File Offset: 0x0000B69C
		public TeamsMessageCacheModel MessageCache { get; set; }
	}
}
