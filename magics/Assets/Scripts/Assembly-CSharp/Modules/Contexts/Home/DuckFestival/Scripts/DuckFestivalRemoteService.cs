using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.DuckFestival.Scripts
{
	// Token: 0x02000A1E RID: 2590
	public class DuckFestivalRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06005783 RID: 22403 RVA: 0x0001CA9B File Offset: 0x0001AC9B
		public DuckFestivalRemoteService(BackendEnvironmentConfig backendEnvironmentConfig, HttpProxy httpProxy)
		{
		}

		// Token: 0x06005784 RID: 22404 RVA: 0x0001CAA3 File Offset: 0x0001ACA3
		public void Initialize()
		{
		}

		// Token: 0x06005785 RID: 22405 RVA: 0x0001CAA5 File Offset: 0x0001ACA5
		public Task<ApiResponse<DuckFestivalResponse>> SendPreJoinRequest(int tournamentType)
		{
			return null;
		}

		// Token: 0x06005786 RID: 22406 RVA: 0x0001CAA8 File Offset: 0x0001ACA8
		public Task<ApiResponse<DuckFestivalResponse>> SendJoinRequest(int tournamentType, int progress)
		{
			return null;
		}

		// Token: 0x06005787 RID: 22407 RVA: 0x0001CAAB File Offset: 0x0001ACAB
		public Task<ApiResponse<DuckFestivalResponse>> GetLeaderboardRequest(int tournamentType, string tournamentId, int score)
		{
			return null;
		}

		// Token: 0x06005788 RID: 22408 RVA: 0x0001CAAE File Offset: 0x0001ACAE
		public Task<ApiResponse<DuckFestivalResponse>> SendClaimRequest()
		{
			return null;
		}

		// Token: 0x06005789 RID: 22409 RVA: 0x0001CAB1 File Offset: 0x0001ACB1
		public void Dispose()
		{
		}

		// Token: 0x04003217 RID: 12823
		private HttpProxy _httpProxy;

		// Token: 0x04003218 RID: 12824
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04003219 RID: 12825
		private CancellationTokenSource _cancellationTokenSource;
	}
}
