using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts
{
	// Token: 0x020007FB RID: 2043
	public class EndlessPortalRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x060040F3 RID: 16627 RVA: 0x0001554D File Offset: 0x0001374D
		public EndlessPortalRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x060040F4 RID: 16628 RVA: 0x00015555 File Offset: 0x00013755
		public void Initialize()
		{
		}

		// Token: 0x060040F5 RID: 16629 RVA: 0x00015557 File Offset: 0x00013757
		public void Dispose()
		{
		}

		// Token: 0x060040F6 RID: 16630 RVA: 0x00015559 File Offset: 0x00013759
		public void CancelRequests()
		{
		}

		// Token: 0x060040F7 RID: 16631 RVA: 0x0001555B File Offset: 0x0001375B
		public Task<ApiResponse<EndlessPortalResponse>> SendGetRequest(EndlessPortalRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x060040F8 RID: 16632 RVA: 0x0001555E File Offset: 0x0001375E
		public Task<ApiResponse<EndlessPortalResponse>> SendClaimRequest(EndlessPortalRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x060040F9 RID: 16633 RVA: 0x00015561 File Offset: 0x00013761
		private Task<ApiResponse<EndlessPortalResponse>> SendRequest(string url, EndlessPortalRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x04002502 RID: 9474
		private HttpProxy _httpProxy;

		// Token: 0x04002503 RID: 9475
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04002504 RID: 9476
		private CancellationTokenSource _cancellationTokenSource;
	}
}
