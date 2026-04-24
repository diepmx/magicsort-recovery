using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts
{
	// Token: 0x020004CA RID: 1226
	public class ClaimWeeklyTournamentLeaderboardCommand : ICommand
	{
		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06002352 RID: 9042 RVA: 0x0000BF0D File Offset: 0x0000A10D
		// (set) Token: 0x06002353 RID: 9043 RVA: 0x0000BF15 File Offset: 0x0000A115
		public RewardModel ShownReward { get; set; }

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06002354 RID: 9044 RVA: 0x0000BF1E File Offset: 0x0000A11E
		// (set) Token: 0x06002355 RID: 9045 RVA: 0x0000BF26 File Offset: 0x0000A126
		public int Rank { get; set; }

		// Token: 0x06002356 RID: 9046 RVA: 0x0000BF2F File Offset: 0x0000A12F
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002357 RID: 9047 RVA: 0x0000BF32 File Offset: 0x0000A132
		private Task TryGiveRewardsAndShowUpdatedWeeklyTournamentAgain(List<RewardModel> rewards)
		{
			return null;
		}

		// Token: 0x06002358 RID: 9048 RVA: 0x0000BF35 File Offset: 0x0000A135
		public void Dispose()
		{
		}

		// Token: 0x040012E5 RID: 4837
		private const int PlayerNotInClaimStateStatusCode = 425;
	}
}
