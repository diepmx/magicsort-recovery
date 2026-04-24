using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MagicLab.Scripts
{
	// Token: 0x02000923 RID: 2339
	public class MagicLabRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06004DF7 RID: 19959 RVA: 0x000197F7 File Offset: 0x000179F7
		public MagicLabRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06004DF8 RID: 19960 RVA: 0x000197FF File Offset: 0x000179FF
		public void Initialize()
		{
		}

		// Token: 0x06004DF9 RID: 19961 RVA: 0x00019801 File Offset: 0x00017A01
		public void Dispose()
		{
		}

		// Token: 0x06004DFA RID: 19962 RVA: 0x00019803 File Offset: 0x00017A03
		public Task<ApiResponse<MagicLabEventInfoResponse>> GetEventInfo(int eventType)
		{
			return null;
		}

		// Token: 0x04002CD8 RID: 11480
		private HttpProxy _httpProxy;

		// Token: 0x04002CD9 RID: 11481
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04002CDA RID: 11482
		private CancellationTokenSource _cancellationTokenSource;
	}
}
