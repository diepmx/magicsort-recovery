using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Collection.Scripts
{
	// Token: 0x02000A7D RID: 2685
	public class CollectionRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06005AF4 RID: 23284 RVA: 0x0001DCDF File Offset: 0x0001BEDF
		public CollectionRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06005AF5 RID: 23285 RVA: 0x0001DCE7 File Offset: 0x0001BEE7
		public void Initialize()
		{
		}

		// Token: 0x06005AF6 RID: 23286 RVA: 0x0001DCE9 File Offset: 0x0001BEE9
		public void Dispose()
		{
		}

		// Token: 0x06005AF7 RID: 23287 RVA: 0x0001DCEB File Offset: 0x0001BEEB
		public Task<ApiResponse<CollectionResponseModel>> GetEventInfo(int eventType)
		{
			return null;
		}

		// Token: 0x06005AF8 RID: 23288 RVA: 0x0001DCEE File Offset: 0x0001BEEE
		public Task<GetCardHelpsResponseModel> GetCardHelps()
		{
			return null;
		}

		// Token: 0x04003429 RID: 13353
		private HttpProxy _httpProxy;

		// Token: 0x0400342A RID: 13354
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x0400342B RID: 13355
		private CancellationTokenSource _cancellationTokenSource;
	}
}
