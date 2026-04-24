using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MagicPass.Scripts
{
	// Token: 0x020008ED RID: 2285
	public class MagicPassRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06004B85 RID: 19333 RVA: 0x00018C3F File Offset: 0x00016E3F
		public MagicPassRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06004B86 RID: 19334 RVA: 0x00018C47 File Offset: 0x00016E47
		public void Initialize()
		{
		}

		// Token: 0x06004B87 RID: 19335 RVA: 0x00018C49 File Offset: 0x00016E49
		public void Dispose()
		{
		}

		// Token: 0x06004B88 RID: 19336 RVA: 0x00018C4B File Offset: 0x00016E4B
		public Task<ApiResponse<MagicPassEventInfoResponse>> GetEventInfo(int eventType)
		{
			return null;
		}

		// Token: 0x06004B89 RID: 19337 RVA: 0x00018C4E File Offset: 0x00016E4E
		public Task<ApiResponse<MagicPassEventInfoResponse>> Claim(string eventId, int eventType)
		{
			return null;
		}

		// Token: 0x04002B5B RID: 11099
		private HttpProxy _httpProxy;

		// Token: 0x04002B5C RID: 11100
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04002B5D RID: 11101
		private CancellationTokenSource _cancellationTokenSource;
	}
}
