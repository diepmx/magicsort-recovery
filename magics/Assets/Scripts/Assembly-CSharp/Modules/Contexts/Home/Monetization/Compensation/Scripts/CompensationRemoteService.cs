using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.Compensation.Scripts
{
	// Token: 0x02000818 RID: 2072
	public class CompensationRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06004283 RID: 17027 RVA: 0x00015F0E File Offset: 0x0001410E
		public CompensationRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06004284 RID: 17028 RVA: 0x00015F16 File Offset: 0x00014116
		public void Initialize()
		{
		}

		// Token: 0x06004285 RID: 17029 RVA: 0x00015F18 File Offset: 0x00014118
		public void Dispose()
		{
		}

		// Token: 0x06004286 RID: 17030 RVA: 0x00015F1A File Offset: 0x0001411A
		public Task<ApiResponse<GetCompensationResponse>> SendGetCompensationRequest()
		{
			return null;
		}

		// Token: 0x06004287 RID: 17031 RVA: 0x00015F1D File Offset: 0x0001411D
		public Task<ApiResponse<ClaimCompensationResponse>> SendClaimCompensationRequest(ClaimCompensationRequest requestModel)
		{
			return null;
		}

		// Token: 0x040025DD RID: 9693
		private const string ServiceName = "CompensationRemoteService";

		// Token: 0x040025DE RID: 9694
		private readonly HttpProxy _httpProxy;

		// Token: 0x040025DF RID: 9695
		private readonly BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x040025E0 RID: 9696
		private CancellationTokenSource _cancellationTokenSource;
	}
}
