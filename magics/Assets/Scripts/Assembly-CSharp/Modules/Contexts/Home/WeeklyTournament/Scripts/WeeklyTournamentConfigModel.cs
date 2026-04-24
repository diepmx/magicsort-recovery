using System;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts
{
	// Token: 0x020004CC RID: 1228
	[Serializable]
	public class WeeklyTournamentConfigModel
	{
		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06002361 RID: 9057 RVA: 0x0000BF7A File Offset: 0x0000A17A
		// (set) Token: 0x06002362 RID: 9058 RVA: 0x0000BF82 File Offset: 0x0000A182
		public bool IsTournamentEnable { get; set; }

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06002363 RID: 9059 RVA: 0x0000BF8B File Offset: 0x0000A18B
		// (set) Token: 0x06002364 RID: 9060 RVA: 0x0000BF93 File Offset: 0x0000A193
		public int FirstLevelToShow { get; set; }

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06002365 RID: 9061 RVA: 0x0000BF9C File Offset: 0x0000A19C
		// (set) Token: 0x06002366 RID: 9062 RVA: 0x0000BFA4 File Offset: 0x0000A1A4
		public WeeklyTournamentRewards Rewards { get; set; }

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06002367 RID: 9063 RVA: 0x0000BFAD File Offset: 0x0000A1AD
		// (set) Token: 0x06002368 RID: 9064 RVA: 0x0000BFB5 File Offset: 0x0000A1B5
		public bool ShouldOpenAutomaticallyOnLobbyReturnOnResult { get; set; }

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06002369 RID: 9065 RVA: 0x0000BFBE File Offset: 0x0000A1BE
		// (set) Token: 0x0600236A RID: 9066 RVA: 0x0000BFC6 File Offset: 0x0000A1C6
		public bool ShouldOpenAutomaticallyOnSessionStartOnResult { get; set; }
	}
}
