using System;
using System.Collections.Generic;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x0200069F RID: 1695
	public class SkyJumpWithStageWinPopUpArguments : PopUpArguments
	{
		// Token: 0x06003415 RID: 13333 RVA: 0x000113A0 File Offset: 0x0000F5A0
		public SkyJumpWithStageWinPopUpArguments(List<SkyJumpWithStageLeaderboardPlayerViewModel> sharingRewardsWith, int sharingRewardsWithCount, int rewardAmount)
		{
		}

		// Token: 0x04001D61 RID: 7521
		public List<SkyJumpWithStageLeaderboardPlayerViewModel> SharingRewardsWith;

		// Token: 0x04001D62 RID: 7522
		public int SharingRewardsWithCount;

		// Token: 0x04001D63 RID: 7523
		public int RewardAmount;
	}
}
