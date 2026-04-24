using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts
{
	// Token: 0x0200086D RID: 2157
	public abstract class BaseThreadWorker
	{
		// Token: 0x060045C8 RID: 17864
		protected abstract object DoWork(EventArgs args);

		// Token: 0x060045CA RID: 17866 RVA: 0x00016DD9 File Offset: 0x00014FD9
		private void Update()
		{
		}

		// Token: 0x060045CB RID: 17867 RVA: 0x00016DDB File Offset: 0x00014FDB
		public void Execute(EventArgs args)
		{
		}

		// Token: 0x060045CC RID: 17868 RVA: 0x00016DDD File Offset: 0x00014FDD
		public Task<bool> ExecuteAsync(EventArgs args)
		{
			return null;
		}

		// Token: 0x060045CD RID: 17869 RVA: 0x00016DE0 File Offset: 0x00014FE0
		public Task<T> ExecuteAsync<T>(EventArgs args)
		{
			return null;
		}

		// Token: 0x040027F3 RID: 10227
		private static int _threadIdCounter;

		// Token: 0x040027F4 RID: 10228
		private readonly Queue<QueueItem> _requestQueue;
	}
}
