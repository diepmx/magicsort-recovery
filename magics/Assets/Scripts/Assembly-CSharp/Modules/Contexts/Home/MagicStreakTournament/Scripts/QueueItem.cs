using System;
using System.Threading.Tasks;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts
{
	// Token: 0x0200086E RID: 2158
	internal struct QueueItem
	{
		// Token: 0x040027F5 RID: 10229
		public EventArgs Args;

		// Token: 0x040027F6 RID: 10230
		public TaskCompletionSource<bool> CompletionSource;

		// Token: 0x040027F7 RID: 10231
		public object Result;
	}
}
