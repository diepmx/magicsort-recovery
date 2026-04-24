using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.WelcomeBack.Scripts
{
	// Token: 0x0200076E RID: 1902
	public class WelcomeBackRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06003BF0 RID: 15344 RVA: 0x00013BD7 File Offset: 0x00011DD7
		public WelcomeBackRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06003BF1 RID: 15345 RVA: 0x00013BDF File Offset: 0x00011DDF
		public void Initialize()
		{
		}

		// Token: 0x06003BF2 RID: 15346 RVA: 0x00013BE1 File Offset: 0x00011DE1
		public void Dispose()
		{
		}

		// Token: 0x06003BF3 RID: 15347 RVA: 0x00013BE3 File Offset: 0x00011DE3
		public Task<ApiResponse<GetWelcomeBackResponse>> SendGetWelcomeBackRequest()
		{
			return null;
		}

		// Token: 0x06003BF4 RID: 15348 RVA: 0x00013BE6 File Offset: 0x00011DE6
		public Task<ApiResponse<ClaimWelcomeBackResponse>> SendClaimWelcomeBackRequest(ClaimWelcomeBackRequest requestModel)
		{
			return null;
		}

		// Token: 0x04002270 RID: 8816
		private const string ServiceName = "WelcomeBackRemoteService";

		// Token: 0x04002271 RID: 8817
		private readonly HttpProxy _httpProxy;

		// Token: 0x04002272 RID: 8818
		private readonly BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04002273 RID: 8819
		private CancellationTokenSource _cancellationTokenSource;
	}
}
