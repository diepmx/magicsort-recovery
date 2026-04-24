using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005E6 RID: 1510
	public class TeamArenaRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06002DB0 RID: 11696 RVA: 0x0000F37E File Offset: 0x0000D57E
		public TeamArenaRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06002DB1 RID: 11697 RVA: 0x0000F386 File Offset: 0x0000D586
		public void Initialize()
		{
		}

		// Token: 0x06002DB2 RID: 11698 RVA: 0x0000F388 File Offset: 0x0000D588
		public void Dispose()
		{
		}

		// Token: 0x06002DB3 RID: 11699 RVA: 0x0000F38A File Offset: 0x0000D58A
		public void CancelRequests()
		{
		}

		// Token: 0x06002DB4 RID: 11700 RVA: 0x0000F38C File Offset: 0x0000D58C
		public Task<ApiResponse<TeamArenaEventResponse>> FetchEvent(TeamArenaRequestModel request)
		{
			return null;
		}

		// Token: 0x06002DB5 RID: 11701 RVA: 0x0000F38F File Offset: 0x0000D58F
		public Task<ApiResponse<TeamArenaEventResponse>> JoinEvent(TeamArenaRequestModel request)
		{
			return null;
		}

		// Token: 0x06002DB6 RID: 11702 RVA: 0x0000F392 File Offset: 0x0000D592
		public Task<ApiResponse<TeamArenaEventResponse>> ClaimEvent(TeamArenaRequestModel request)
		{
			return null;
		}

		// Token: 0x04001972 RID: 6514
		private readonly HttpProxy _httpProxy;

		// Token: 0x04001973 RID: 6515
		private readonly BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04001974 RID: 6516
		private CancellationTokenSource _cts;
	}
}
