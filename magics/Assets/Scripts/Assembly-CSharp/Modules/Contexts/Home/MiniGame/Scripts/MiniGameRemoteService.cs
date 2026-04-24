using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MiniGame.Scripts
{
	// Token: 0x0200083F RID: 2111
	public class MiniGameRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06004400 RID: 17408 RVA: 0x00016707 File Offset: 0x00014907
		public MiniGameRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06004401 RID: 17409 RVA: 0x0001670F File Offset: 0x0001490F
		public void Initialize()
		{
		}

		// Token: 0x06004402 RID: 17410 RVA: 0x00016711 File Offset: 0x00014911
		public void Dispose()
		{
		}

		// Token: 0x06004403 RID: 17411 RVA: 0x00016713 File Offset: 0x00014913
		public Task<ApiResponse<MiniGameEventInfoResponse>> GetEventInfo(int eventType)
		{
			return null;
		}

		// Token: 0x040026DB RID: 9947
		private HttpProxy _httpProxy;

		// Token: 0x040026DC RID: 9948
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x040026DD RID: 9949
		private CancellationTokenSource _cancellationTokenSource;
	}
}
