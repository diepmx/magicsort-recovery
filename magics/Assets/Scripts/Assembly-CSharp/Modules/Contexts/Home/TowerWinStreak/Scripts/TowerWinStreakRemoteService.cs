using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts
{
	// Token: 0x020004F8 RID: 1272
	public class TowerWinStreakRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06002562 RID: 9570 RVA: 0x0000CB26 File Offset: 0x0000AD26
		public TowerWinStreakRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06002563 RID: 9571 RVA: 0x0000CB2E File Offset: 0x0000AD2E
		public void Initialize()
		{
		}

		// Token: 0x06002564 RID: 9572 RVA: 0x0000CB30 File Offset: 0x0000AD30
		public void Dispose()
		{
		}

		// Token: 0x06002565 RID: 9573 RVA: 0x0000CB32 File Offset: 0x0000AD32
		public Task<ApiResponse<TowerWinStreakEventInfoResponse>> GetEventInfo(int eventType)
		{
			return null;
		}

		// Token: 0x040013FA RID: 5114
		private HttpProxy _httpProxy;

		// Token: 0x040013FB RID: 5115
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x040013FC RID: 5116
		private CancellationTokenSource _cancellationTokenSource;
	}
}
