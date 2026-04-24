using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200051D RID: 1309
	[Serializable]
	public class TeamsSyncModel
	{
		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06002753 RID: 10067 RVA: 0x0000D4AD File Offset: 0x0000B6AD
		// (set) Token: 0x06002754 RID: 10068 RVA: 0x0000D4B5 File Offset: 0x0000B6B5
		public bool IsIntroduced { get; set; }

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06002755 RID: 10069 RVA: 0x0000D4BE File Offset: 0x0000B6BE
		// (set) Token: 0x06002756 RID: 10070 RVA: 0x0000D4C6 File Offset: 0x0000B6C6
		public bool UserJoined { get; set; }

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06002757 RID: 10071 RVA: 0x0000D4CF File Offset: 0x0000B6CF
		// (set) Token: 0x06002758 RID: 10072 RVA: 0x0000D4D7 File Offset: 0x0000B6D7
		public List<TeamFreeLifeModel> FreeLives { get; set; }

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06002759 RID: 10073 RVA: 0x0000D4E0 File Offset: 0x0000B6E0
		// (set) Token: 0x0600275A RID: 10074 RVA: 0x0000D4E8 File Offset: 0x0000B6E8
		public bool UserTeamInfoSent { get; set; }
	}
}
