using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.TeamQuest.Scripts
{
	// Token: 0x020005B1 RID: 1457
	public class TeamQuestRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06002BDA RID: 11226 RVA: 0x0000E9BD File Offset: 0x0000CBBD
		public TeamQuestRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06002BDB RID: 11227 RVA: 0x0000E9C5 File Offset: 0x0000CBC5
		public void Initialize()
		{
		}

		// Token: 0x06002BDC RID: 11228 RVA: 0x0000E9C7 File Offset: 0x0000CBC7
		public void Dispose()
		{
		}

		// Token: 0x06002BDD RID: 11229 RVA: 0x0000E9C9 File Offset: 0x0000CBC9
		public void CancelRequests()
		{
		}

		// Token: 0x06002BDE RID: 11230 RVA: 0x0000E9CB File Offset: 0x0000CBCB
		public Task<ApiResponse<TeamQuestResponseModel>> SendJoinRequest(TeamQuestTournamentRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06002BDF RID: 11231 RVA: 0x0000E9CE File Offset: 0x0000CBCE
		public Task<ApiResponse<TeamQuestResponseModel>> SendGetRequest(TeamQuestTournamentRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06002BE0 RID: 11232 RVA: 0x0000E9D1 File Offset: 0x0000CBD1
		public Task<ApiResponse<TeamQuestResponseModel>> SendClaimRequest(TeamQuestTournamentRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06002BE1 RID: 11233 RVA: 0x0000E9D4 File Offset: 0x0000CBD4
		private Task<ApiResponse<TeamQuestResponseModel>> SendRequest(string url, TeamQuestTournamentRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x04001824 RID: 6180
		private readonly HttpProxy _httpProxy;

		// Token: 0x04001825 RID: 6181
		private readonly BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04001826 RID: 6182
		private CancellationTokenSource _cancellationTokenSource;
	}
}
