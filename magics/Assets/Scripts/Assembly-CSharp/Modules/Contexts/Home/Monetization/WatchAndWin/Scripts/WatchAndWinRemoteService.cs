using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.WatchAndWin.Scripts
{
	// Token: 0x0200077A RID: 1914
	public class WatchAndWinRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06003C57 RID: 15447 RVA: 0x00013DCF File Offset: 0x00011FCF
		public WatchAndWinRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06003C58 RID: 15448 RVA: 0x00013DD7 File Offset: 0x00011FD7
		public void Initialize()
		{
		}

		// Token: 0x06003C59 RID: 15449 RVA: 0x00013DD9 File Offset: 0x00011FD9
		public void Dispose()
		{
		}

		// Token: 0x06003C5A RID: 15450 RVA: 0x00013DDB File Offset: 0x00011FDB
		public void CancelRequests()
		{
		}

		// Token: 0x06003C5B RID: 15451 RVA: 0x00013DDD File Offset: 0x00011FDD
		public Task<ApiResponse<WatchAndWinResponse>> SendGetRequest(WatchAndWinRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06003C5C RID: 15452 RVA: 0x00013DE0 File Offset: 0x00011FE0
		private Task<ApiResponse<WatchAndWinResponse>> SendRequest(string url, WatchAndWinRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x0400229E RID: 8862
		private HttpProxy _httpProxy;

		// Token: 0x0400229F RID: 8863
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x040022A0 RID: 8864
		private CancellationTokenSource _cancellationTokenSource;
	}
}
