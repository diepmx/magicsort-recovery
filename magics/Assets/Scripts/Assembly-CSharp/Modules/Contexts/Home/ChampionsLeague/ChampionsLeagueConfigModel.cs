using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.ChampionsLeague
{
	// Token: 0x02000AA8 RID: 2728
	public class ChampionsLeagueConfigModel
	{
		// Token: 0x1700115F RID: 4447
		// (get) Token: 0x06005CC4 RID: 23748 RVA: 0x0001E3B1 File Offset: 0x0001C5B1
		// (set) Token: 0x06005CC5 RID: 23749 RVA: 0x0001E3B9 File Offset: 0x0001C5B9
		public bool IsEnabled { get; set; }

		// Token: 0x17001160 RID: 4448
		// (get) Token: 0x06005CC6 RID: 23750 RVA: 0x0001E3C2 File Offset: 0x0001C5C2
		// (set) Token: 0x06005CC7 RID: 23751 RVA: 0x0001E3CA File Offset: 0x0001C5CA
		public int FirstLevelToShow { get; set; }

		// Token: 0x17001161 RID: 4449
		// (get) Token: 0x06005CC8 RID: 23752 RVA: 0x0001E3D3 File Offset: 0x0001C5D3
		// (set) Token: 0x06005CC9 RID: 23753 RVA: 0x0001E3DB File Offset: 0x0001C5DB
		public Dictionary<int, List<RewardModel>> ChampionsLeagueRewardsByLeague { get; set; }

		// Token: 0x17001162 RID: 4450
		// (get) Token: 0x06005CCA RID: 23754 RVA: 0x0001E3E4 File Offset: 0x0001C5E4
		// (set) Token: 0x06005CCB RID: 23755 RVA: 0x0001E3EC File Offset: 0x0001C5EC
		public Dictionary<int, List<RewardModel>> ChampionsLeagueRewardsWithCollectionByLeague { get; set; }

		// Token: 0x17001163 RID: 4451
		// (get) Token: 0x06005CCC RID: 23756 RVA: 0x0001E3F5 File Offset: 0x0001C5F5
		// (set) Token: 0x06005CCD RID: 23757 RVA: 0x0001E3FD File Offset: 0x0001C5FD
		public int TournamentType { get; set; }

		// Token: 0x17001164 RID: 4452
		// (get) Token: 0x06005CCE RID: 23758 RVA: 0x0001E406 File Offset: 0x0001C606
		// (set) Token: 0x06005CCF RID: 23759 RVA: 0x0001E40E File Offset: 0x0001C60E
		public int PreJoinTargetScore { get; set; }
	}
}
