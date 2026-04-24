using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.DailyReward.Scripts
{
	// Token: 0x02000A55 RID: 2645
	public class DailyRewardRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x060059CE RID: 22990 RVA: 0x0001D701 File Offset: 0x0001B901
		public DailyRewardRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x060059CF RID: 22991 RVA: 0x0001D709 File Offset: 0x0001B909
		public void Initialize()
		{
		}

		// Token: 0x060059D0 RID: 22992 RVA: 0x0001D70B File Offset: 0x0001B90B
		public void Dispose()
		{
		}

		// Token: 0x060059D1 RID: 22993 RVA: 0x0001D70D File Offset: 0x0001B90D
		public Task<ApiResponse<DailyRewardEventInfoResponse>> GetEventInfo(int eventType)
		{
			return null;
		}

		// Token: 0x0400337E RID: 13182
		private HttpProxy _httpProxy;

		// Token: 0x0400337F RID: 13183
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04003380 RID: 13184
		private CancellationTokenSource _cancellationTokenSource;
	}
}
