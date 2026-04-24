using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.BroomStreak.Scripts
{
	// Token: 0x02000AFC RID: 2812
	public class BroomStreakRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06006052 RID: 24658 RVA: 0x0001F743 File Offset: 0x0001D943
		public BroomStreakRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06006053 RID: 24659 RVA: 0x0001F74B File Offset: 0x0001D94B
		public void Initialize()
		{
		}

		// Token: 0x06006054 RID: 24660 RVA: 0x0001F74D File Offset: 0x0001D94D
		public void Dispose()
		{
		}

		// Token: 0x06006055 RID: 24661 RVA: 0x0001F74F File Offset: 0x0001D94F
		public Task<ApiResponse<BroomStreakEventInfoResponse>> GetEventInfo(int eventType)
		{
			return null;
		}

		// Token: 0x040037B3 RID: 14259
		private HttpProxy _httpProxy;

		// Token: 0x040037B4 RID: 14260
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x040037B5 RID: 14261
		private CancellationTokenSource _cancellationTokenSource;
	}
}
