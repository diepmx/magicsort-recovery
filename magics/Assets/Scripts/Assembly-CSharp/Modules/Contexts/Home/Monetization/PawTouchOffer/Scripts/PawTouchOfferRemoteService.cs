using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.PawTouchOffer.Scripts
{
	// Token: 0x020007BC RID: 1980
	public class PawTouchOfferRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06003F33 RID: 16179 RVA: 0x00014D07 File Offset: 0x00012F07
		public PawTouchOfferRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06003F34 RID: 16180 RVA: 0x00014D0F File Offset: 0x00012F0F
		public void Initialize()
		{
		}

		// Token: 0x06003F35 RID: 16181 RVA: 0x00014D11 File Offset: 0x00012F11
		public void Dispose()
		{
		}

		// Token: 0x06003F36 RID: 16182 RVA: 0x00014D13 File Offset: 0x00012F13
		public void CancelRequests()
		{
		}

		// Token: 0x06003F37 RID: 16183 RVA: 0x00014D15 File Offset: 0x00012F15
		public Task<ApiResponse<GetPawTouchOfferResponse>> SendGetRequest(GetPawTouchOfferRequest request)
		{
			return null;
		}

		// Token: 0x06003F38 RID: 16184 RVA: 0x00014D18 File Offset: 0x00012F18
		public Task SendClaimRequest(ClaimPawTouchOfferRequest request)
		{
			return null;
		}

		// Token: 0x0400240A RID: 9226
		private readonly HttpProxy _httpProxy;

		// Token: 0x0400240B RID: 9227
		private readonly BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x0400240C RID: 9228
		private CancellationTokenSource _cancellationTokenSource;
	}
}
