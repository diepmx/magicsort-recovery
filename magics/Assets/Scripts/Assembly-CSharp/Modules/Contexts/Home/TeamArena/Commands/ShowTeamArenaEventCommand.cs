using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.TeamArena.Commands
{
	// Token: 0x02000616 RID: 1558
	public class ShowTeamArenaEventCommand : ICommand
	{
		// Token: 0x06002ECA RID: 11978 RVA: 0x0000F73F File Offset: 0x0000D93F
		public ShowTeamArenaEventCommand(int directory)
		{
		}

		// Token: 0x06002ECB RID: 11979 RVA: 0x0000F747 File Offset: 0x0000D947
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002ECC RID: 11980 RVA: 0x0000F74A File Offset: 0x0000D94A
		public void Dispose()
		{
		}

		// Token: 0x06002ECD RID: 11981 RVA: 0x0000F74C File Offset: 0x0000D94C
		private Task TryGiveRewards()
		{
			return null;
		}

		// Token: 0x04001A87 RID: 6791
		private readonly IPopUpService _popUpService;

		// Token: 0x04001A88 RID: 6792
		private readonly RewardService _rewardService;

		// Token: 0x04001A89 RID: 6793
		private readonly TeamArenaService _teamArenaService;

		// Token: 0x04001A8A RID: 6794
		private readonly int _directory;
	}
}
