using System;

namespace Modules.Contexts.Home.TeamQuest.Scripts
{
	// Token: 0x020005A7 RID: 1447
	[Serializable]
	public class TeamQuestTournamentProgress
	{
		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06002BA7 RID: 11175 RVA: 0x0000E8EB File Offset: 0x0000CAEB
		// (set) Token: 0x06002BA8 RID: 11176 RVA: 0x0000E8F3 File Offset: 0x0000CAF3
		public string[] OpenedChestTeamIds { get; set; }

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06002BA9 RID: 11177 RVA: 0x0000E8FC File Offset: 0x0000CAFC
		// (set) Token: 0x06002BAA RID: 11178 RVA: 0x0000E904 File Offset: 0x0000CB04
		public int LobbyProgressCount { get; set; }

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06002BAB RID: 11179 RVA: 0x0000E90D File Offset: 0x0000CB0D
		// (set) Token: 0x06002BAC RID: 11180 RVA: 0x0000E915 File Offset: 0x0000CB15
		public int LastSeenProgress { get; set; }
	}
}
