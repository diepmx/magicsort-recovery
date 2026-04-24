using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.WheelOfFortune
{
	// Token: 0x020004A2 RID: 1186
	public class WheelOfFortuneRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06002126 RID: 8486 RVA: 0x0000B4F7 File Offset: 0x000096F7
		public WheelOfFortuneRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06002127 RID: 8487 RVA: 0x0000B4FF File Offset: 0x000096FF
		public void Initialize()
		{
		}

		// Token: 0x06002128 RID: 8488 RVA: 0x0000B501 File Offset: 0x00009701
		public void Dispose()
		{
		}

		// Token: 0x06002129 RID: 8489 RVA: 0x0000B503 File Offset: 0x00009703
		public Task<ApiResponse<WheelOfFortuneInfoResponse>> GetEventInfo(int eventType)
		{
			return null;
		}

		// Token: 0x040011A9 RID: 4521
		private HttpProxy _httpProxy;

		// Token: 0x040011AA RID: 4522
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x040011AB RID: 4523
		private CancellationTokenSource _cancellationTokenSource;
	}
}
