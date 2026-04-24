using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Application.Reward.Scripts
{
	// Token: 0x02000B8F RID: 2959
	public class RewardPopupArguments : PopUpArguments
	{
		// Token: 0x0600652D RID: 25901 RVA: 0x00020D23 File Offset: 0x0001EF23
		public RewardPopupArguments(List<RewardModel> rewardModels, EarnReason earnReason)
		{
		}

		// Token: 0x04003AFD RID: 15101
		public List<RewardModel> RewardModels;

		// Token: 0x04003AFE RID: 15102
		public EarnReason EarnReason;
	}
}
