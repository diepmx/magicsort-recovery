using System;

namespace Modules.Contexts.Home.TeamQuest.Scripts.UI
{
	// Token: 0x020005C6 RID: 1478
	public class TeamQuestTeamChatElementViewModel
	{
		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06002CC1 RID: 11457 RVA: 0x0000EDC4 File Offset: 0x0000CFC4
		// (set) Token: 0x06002CC2 RID: 11458 RVA: 0x0000EDCC File Offset: 0x0000CFCC
		public bool IsVisible { get; set; }

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06002CC3 RID: 11459 RVA: 0x0000EDD5 File Offset: 0x0000CFD5
		// (set) Token: 0x06002CC4 RID: 11460 RVA: 0x0000EDDD File Offset: 0x0000CFDD
		public int CurrentMaps { get; set; }

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06002CC5 RID: 11461 RVA: 0x0000EDE6 File Offset: 0x0000CFE6
		// (set) Token: 0x06002CC6 RID: 11462 RVA: 0x0000EDEE File Offset: 0x0000CFEE
		public int TotalMaps { get; set; }

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06002CC7 RID: 11463 RVA: 0x0000EDF7 File Offset: 0x0000CFF7
		// (set) Token: 0x06002CC8 RID: 11464 RVA: 0x0000EDFF File Offset: 0x0000CFFF
		public DateTime EndDate { get; set; }

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06002CC9 RID: 11465 RVA: 0x0000EE08 File Offset: 0x0000D008
		// (set) Token: 0x06002CCA RID: 11466 RVA: 0x0000EE10 File Offset: 0x0000D010
		public bool IsExpanded { get; set; }
	}
}
