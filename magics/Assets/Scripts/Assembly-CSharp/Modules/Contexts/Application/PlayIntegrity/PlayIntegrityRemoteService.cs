using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.Network.Http;

namespace Modules.Contexts.Application.PlayIntegrity
{
	// Token: 0x02000B94 RID: 2964
	public class PlayIntegrityRemoteService
	{
		// Token: 0x06006555 RID: 25941 RVA: 0x00020DB6 File Offset: 0x0001EFB6
		public PlayIntegrityRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06006556 RID: 25942 RVA: 0x00020DBE File Offset: 0x0001EFBE
		public void Initialize()
		{
		}

		// Token: 0x06006557 RID: 25943 RVA: 0x00020DC0 File Offset: 0x0001EFC0
		public void CancelRequests()
		{
		}

		// Token: 0x06006558 RID: 25944 RVA: 0x00020DC2 File Offset: 0x0001EFC2
		public void Dispose()
		{
		}

		// Token: 0x06006559 RID: 25945 RVA: 0x00020DC4 File Offset: 0x0001EFC4
		public Task<ApiResponse<string>> SendTrackerToken(string token)
		{
			return null;
		}

		// Token: 0x04003B0D RID: 15117
		private HttpProxy _httpProxy;

		// Token: 0x04003B0E RID: 15118
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04003B0F RID: 15119
		private CancellationTokenSource _cancellationTokenSource;
	}
}
