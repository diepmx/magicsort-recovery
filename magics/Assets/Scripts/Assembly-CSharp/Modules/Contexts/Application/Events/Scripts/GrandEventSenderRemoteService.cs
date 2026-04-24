using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Application.Events.Scripts
{
	// Token: 0x02000BF0 RID: 3056
	public class GrandEventSenderRemoteService : IService, IInitializable, IDisposable
	{
		// Token: 0x06006B31 RID: 27441 RVA: 0x000229A9 File Offset: 0x00020BA9
		public GrandEventSenderRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06006B32 RID: 27442 RVA: 0x000229B1 File Offset: 0x00020BB1
		public void Initialize()
		{
		}

		// Token: 0x06006B33 RID: 27443 RVA: 0x000229B3 File Offset: 0x00020BB3
		public void Dispose()
		{
		}

		// Token: 0x06006B34 RID: 27444 RVA: 0x000229B5 File Offset: 0x00020BB5
		public Task<ApiResponse<string>> SendEvent(string eventName)
		{
			return null;
		}

		// Token: 0x04003DAB RID: 15787
		private HttpProxy _httpProxy;

		// Token: 0x04003DAC RID: 15788
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04003DAD RID: 15789
		private CancellationTokenSource _cancellationTokenSource;
	}
}
