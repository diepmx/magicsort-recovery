using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts
{
	// Token: 0x02000881 RID: 2177
	public class MagicStreakRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06004648 RID: 17992 RVA: 0x000170D1 File Offset: 0x000152D1
		public MagicStreakRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06004649 RID: 17993 RVA: 0x000170D9 File Offset: 0x000152D9
		public void Initialize()
		{
		}

		// Token: 0x0600464A RID: 17994 RVA: 0x000170DB File Offset: 0x000152DB
		public void Dispose()
		{
		}

		// Token: 0x0600464B RID: 17995 RVA: 0x000170DD File Offset: 0x000152DD
		public Task<ApiResponse<MagicStreakTournamentResponse>> SendGetRequest(MagicStreakTournamentRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x0600464C RID: 17996 RVA: 0x000170E0 File Offset: 0x000152E0
		public Task<ApiResponse<MagicStreakTournamentResponse>> SendClaimRequest(MagicStreakTournamentRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x0600464D RID: 17997 RVA: 0x000170E3 File Offset: 0x000152E3
		public Task<ApiResponse<string>> SendSetScoreRequest(MagicStreakTournamentRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x0600464E RID: 17998 RVA: 0x000170E6 File Offset: 0x000152E6
		private Task<ApiResponse<MagicStreakTournamentResponse>> SendRequest(string url, MagicStreakTournamentRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x0600464F RID: 17999 RVA: 0x000170E9 File Offset: 0x000152E9
		private Task<ApiResponse<string>> SendSetRequest(string url, MagicStreakTournamentRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x0400283A RID: 10298
		private HttpProxy _httpProxy;

		// Token: 0x0400283B RID: 10299
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x0400283C RID: 10300
		private CancellationTokenSource _cancellationTokenSource;
	}
}
