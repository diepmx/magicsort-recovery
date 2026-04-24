using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts
{
	// Token: 0x020007CC RID: 1996
	public class SpecialOfferRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06003FB2 RID: 16306 RVA: 0x00014F8D File Offset: 0x0001318D
		public SpecialOfferRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06003FB3 RID: 16307 RVA: 0x00014F95 File Offset: 0x00013195
		public void Initialize()
		{
		}

		// Token: 0x06003FB4 RID: 16308 RVA: 0x00014F97 File Offset: 0x00013197
		public void Dispose()
		{
		}

		// Token: 0x06003FB5 RID: 16309 RVA: 0x00014F99 File Offset: 0x00013199
		public void CancelRequests()
		{
		}

		// Token: 0x06003FB6 RID: 16310 RVA: 0x00014F9B File Offset: 0x0001319B
		public Task<ApiResponse<SpecialOfferResponse>> SendGetRequest(SpecialOfferRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06003FB7 RID: 16311 RVA: 0x00014F9E File Offset: 0x0001319E
		public Task<ApiResponse<SpecialOfferResponse>> SendClaimRequest(SpecialOfferRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06003FB8 RID: 16312 RVA: 0x00014FA1 File Offset: 0x000131A1
		private Task<ApiResponse<SpecialOfferResponse>> SendRequest(string url, SpecialOfferRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x04002450 RID: 9296
		private HttpProxy _httpProxy;

		// Token: 0x04002451 RID: 9297
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04002452 RID: 9298
		private CancellationTokenSource _cancellationTokenSource;
	}
}
