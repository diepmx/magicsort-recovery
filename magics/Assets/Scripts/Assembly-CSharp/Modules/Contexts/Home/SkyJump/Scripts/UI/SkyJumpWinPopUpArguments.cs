using System;
using System.Collections.Generic;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006D5 RID: 1749
	public class SkyJumpWinPopUpArguments : PopUpArguments
	{
		// Token: 0x060036EE RID: 14062 RVA: 0x000123FD File Offset: 0x000105FD
		public SkyJumpWinPopUpArguments(List<SkyJumpLeaderboardPlayerViewModel> sharingRewardsWith, int sharingRewardsWithCount, int rewardAmount)
		{
		}

		// Token: 0x04001ECE RID: 7886
		public List<SkyJumpLeaderboardPlayerViewModel> SharingRewardsWith;

		// Token: 0x04001ECF RID: 7887
		public int SharingRewardsWithCount;

		// Token: 0x04001ED0 RID: 7888
		public int RewardAmount;
	}
}
