using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI
{
	// Token: 0x02000A2C RID: 2604
	public class DuckFestivalProgressModel
	{
		// Token: 0x06005865 RID: 22629 RVA: 0x0001CF86 File Offset: 0x0001B186
		public int GetSeenProgress(bool forLobby = false)
		{
			return 0;
		}

		// Token: 0x0400328C RID: 12940
		public int SeenMainProgress;

		// Token: 0x0400328D RID: 12941
		public int SeenLobbyProgress;

		// Token: 0x0400328E RID: 12942
		public int ActiveProgress;

		// Token: 0x0400328F RID: 12943
		public int RequiredProgress;

		// Token: 0x04003290 RID: 12944
		public int StepIndex;

		// Token: 0x04003291 RID: 12945
		public int TotalStepCount;

		// Token: 0x04003292 RID: 12946
		public RewardModel RewardModel;
	}
}
