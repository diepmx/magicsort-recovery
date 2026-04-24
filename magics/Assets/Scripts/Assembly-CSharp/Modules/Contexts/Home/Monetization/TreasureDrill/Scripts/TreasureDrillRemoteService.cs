using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts
{
	// Token: 0x02000796 RID: 1942
	public class TreasureDrillRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06003D71 RID: 15729 RVA: 0x00014416 File Offset: 0x00012616
		public TreasureDrillRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06003D72 RID: 15730 RVA: 0x0001441E File Offset: 0x0001261E
		public void Initialize()
		{
		}

		// Token: 0x06003D73 RID: 15731 RVA: 0x00014420 File Offset: 0x00012620
		public void Dispose()
		{
		}

		// Token: 0x06003D74 RID: 15732 RVA: 0x00014422 File Offset: 0x00012622
		public Task<ApiResponse<TreasureDrillInfoResponse>> GetEventInfo(int eventType)
		{
			return null;
		}

		// Token: 0x0400231B RID: 8987
		private HttpProxy _httpProxy;

		// Token: 0x0400231C RID: 8988
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x0400231D RID: 8989
		private CancellationTokenSource _cancellationTokenSource;
	}
}
