using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts
{
	// Token: 0x02000824 RID: 2084
	public class ChooseOneSpecialOfferRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x060042F3 RID: 17139 RVA: 0x000161A4 File Offset: 0x000143A4
		public ChooseOneSpecialOfferRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x060042F4 RID: 17140 RVA: 0x000161AC File Offset: 0x000143AC
		public void Initialize()
		{
		}

		// Token: 0x060042F5 RID: 17141 RVA: 0x000161AE File Offset: 0x000143AE
		public void Dispose()
		{
		}

		// Token: 0x060042F6 RID: 17142 RVA: 0x000161B0 File Offset: 0x000143B0
		public void CancelRequests()
		{
		}

		// Token: 0x060042F7 RID: 17143 RVA: 0x000161B2 File Offset: 0x000143B2
		public Task<ApiResponse<ChooseOneSpecialOfferResponse>> SendGetRequest(ChooseOneSpecialOfferRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x060042F8 RID: 17144 RVA: 0x000161B5 File Offset: 0x000143B5
		public Task<ApiResponse<ChooseOneSpecialOfferResponse>> SendClaimRequest(ChooseOneSpecialOfferRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x060042F9 RID: 17145 RVA: 0x000161B8 File Offset: 0x000143B8
		private Task<ApiResponse<ChooseOneSpecialOfferResponse>> SendRequest(string url, ChooseOneSpecialOfferRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x0400260B RID: 9739
		private HttpProxy _httpProxy;

		// Token: 0x0400260C RID: 9740
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x0400260D RID: 9741
		private CancellationTokenSource _cancellationTokenSource;
	}
}
