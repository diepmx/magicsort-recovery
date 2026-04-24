using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.NoAdsOffer.Scripts
{
	// Token: 0x020007E8 RID: 2024
	public class NoAdsOfferRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06004087 RID: 16519 RVA: 0x00015354 File Offset: 0x00013554
		public NoAdsOfferRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig, RemoteConfigs remoteConfigs)
		{
		}

		// Token: 0x06004088 RID: 16520 RVA: 0x0001535C File Offset: 0x0001355C
		public void Initialize()
		{
		}

		// Token: 0x06004089 RID: 16521 RVA: 0x0001535E File Offset: 0x0001355E
		public void Dispose()
		{
		}

		// Token: 0x0600408A RID: 16522 RVA: 0x00015360 File Offset: 0x00013560
		public Task<ApiResponse<NoAdsOfferResponse>> SendGetRequest()
		{
			return null;
		}

		// Token: 0x0600408B RID: 16523 RVA: 0x00015363 File Offset: 0x00013563
		private Task<ApiResponse<NoAdsOfferResponse>> SendRequest(string url, NoAdsOfferRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x040024BD RID: 9405
		private HttpProxy _httpProxy;

		// Token: 0x040024BE RID: 9406
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x040024BF RID: 9407
		private readonly RemoteConfigs _remoteConfigs;

		// Token: 0x040024C0 RID: 9408
		private CancellationTokenSource _cancellationTokenSource;
	}
}
