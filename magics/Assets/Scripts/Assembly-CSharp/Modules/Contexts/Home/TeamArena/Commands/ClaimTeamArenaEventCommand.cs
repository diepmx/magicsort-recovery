using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.TeamArena.Commands
{
	// Token: 0x02000613 RID: 1555
	public class ClaimTeamArenaEventCommand : ICommand
	{
		// Token: 0x06002EC0 RID: 11968 RVA: 0x0000F715 File Offset: 0x0000D915
		public ClaimTeamArenaEventCommand(int teamRank, int playerRank, RewardModel teamArenaReward, RewardModel contributionReward)
		{
		}

		// Token: 0x06002EC1 RID: 11969 RVA: 0x0000F71D File Offset: 0x0000D91D
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002EC2 RID: 11970 RVA: 0x0000F720 File Offset: 0x0000D920
		public void Dispose()
		{
		}

		// Token: 0x06002EC3 RID: 11971 RVA: 0x0000F722 File Offset: 0x0000D922
		private Task GiveRewards()
		{
			return null;
		}

		// Token: 0x04001A79 RID: 6777
		private readonly TeamArenaService _teamArena;

		// Token: 0x04001A7A RID: 6778
		private readonly RewardService _rewardService;

		// Token: 0x04001A7B RID: 6779
		private readonly int _teamRank;

		// Token: 0x04001A7C RID: 6780
		private readonly int _playerRank;

		// Token: 0x04001A7D RID: 6781
		private readonly RewardModel _arenaReward;

		// Token: 0x04001A7E RID: 6782
		private readonly RewardModel _playerReward;
	}
}
