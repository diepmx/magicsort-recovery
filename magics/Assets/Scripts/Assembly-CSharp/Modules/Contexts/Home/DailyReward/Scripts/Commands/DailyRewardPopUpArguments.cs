using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.DailyReward.Scripts.Commands
{
	// Token: 0x02000A60 RID: 2656
	public class DailyRewardPopUpArguments : PopUpArguments
	{
		// Token: 0x17001104 RID: 4356
		// (get) Token: 0x06005A21 RID: 23073 RVA: 0x0001D7FF File Offset: 0x0001B9FF
		// (set) Token: 0x06005A22 RID: 23074 RVA: 0x0001D807 File Offset: 0x0001BA07
		public DailyRewardPopUpImpressionSource ImpressionSource { get; set; }

		// Token: 0x06005A23 RID: 23075 RVA: 0x0001D810 File Offset: 0x0001BA10
		public DailyRewardPopUpArguments(DailyRewardPopUpImpressionSource impressionSource)
		{
		}
	}
}
