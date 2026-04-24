using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Application.Ban
{
	// Token: 0x02000C16 RID: 3094
	public class BanRemoteService : IService, IInitializable, IDisposable
	{
		// Token: 0x06006CAB RID: 27819 RVA: 0x00022DB0 File Offset: 0x00020FB0
		public BanRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06006CAC RID: 27820 RVA: 0x00022DB8 File Offset: 0x00020FB8
		public void Initialize()
		{
		}

		// Token: 0x06006CAD RID: 27821 RVA: 0x00022DBA File Offset: 0x00020FBA
		public void Dispose()
		{
		}

		// Token: 0x06006CAE RID: 27822 RVA: 0x00022DBC File Offset: 0x00020FBC
		public Task<ApiResponse<BanStateResponse>> GetBanState(string userId)
		{
			return null;
		}

		// Token: 0x04003E23 RID: 15907
		private HttpProxy _httpProxy;

		// Token: 0x04003E24 RID: 15908
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04003E25 RID: 15909
		private CancellationTokenSource _cts;
	}
}
