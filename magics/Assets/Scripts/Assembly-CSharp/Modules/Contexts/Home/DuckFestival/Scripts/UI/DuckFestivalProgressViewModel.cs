using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI
{
	// Token: 0x02000A2D RID: 2605
	public class DuckFestivalProgressViewModel
	{
		// Token: 0x06005867 RID: 22631 RVA: 0x0001CF91 File Offset: 0x0001B191
		public int GetSeenProgress(bool forLobby = false)
		{
			return 0;
		}

		// Token: 0x04003293 RID: 12947
		public int SeenMainProgress;

		// Token: 0x04003294 RID: 12948
		public int SeenLobbyProgress;

		// Token: 0x04003295 RID: 12949
		public int ActiveProgress;

		// Token: 0x04003296 RID: 12950
		public int RequiredProgress;

		// Token: 0x04003297 RID: 12951
		public int StepIndex;

		// Token: 0x04003298 RID: 12952
		public int TotalStepCount;

		// Token: 0x04003299 RID: 12953
		public RewardModel RewardModel;
	}
}
