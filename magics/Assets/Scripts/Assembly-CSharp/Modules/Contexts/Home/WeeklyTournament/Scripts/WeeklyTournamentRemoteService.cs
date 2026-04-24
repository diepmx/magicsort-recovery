using System;
using System.Threading;
using System.Threading.Tasks;
using magicsort.schemas.v1.liveops.weekly_leaderboard;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts
{
	// Token: 0x020004D8 RID: 1240
	public class WeeklyTournamentRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x060023B3 RID: 9139 RVA: 0x0000C16D File Offset: 0x0000A36D
		public WeeklyTournamentRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x060023B4 RID: 9140 RVA: 0x0000C175 File Offset: 0x0000A375
		public void Initialize()
		{
		}

		// Token: 0x060023B5 RID: 9141 RVA: 0x0000C177 File Offset: 0x0000A377
		public void Dispose()
		{
		}

		// Token: 0x060023B6 RID: 9142 RVA: 0x0000C179 File Offset: 0x0000A379
		public Task<ApiResponse<WeeklyGetLeaderboardResponse>> GetLeaderboard(int progress)
		{
			return null;
		}

		// Token: 0x060023B7 RID: 9143 RVA: 0x0000C17C File Offset: 0x0000A37C
		public Task<ApiResponse<WeeklyGetLeaderboardResponse>> GetLeaderboardWithFlatBuffer(int progress)
		{
			return null;
		}

		// Token: 0x060023B8 RID: 9144 RVA: 0x0000C17F File Offset: 0x0000A37F
		public Task<ApiResponse<WeeklyLeaderboardClaimResponse>> ClaimWeeklyLeaderboard(int progress)
		{
			return null;
		}

		// Token: 0x060023B9 RID: 9145 RVA: 0x0000C182 File Offset: 0x0000A382
		public Task<ApiResponse<WeeklyLeaderboardClaimResponse>> ClaimWeeklyLeaderboardWithFlatBuffer(int progress)
		{
			return null;
		}

		// Token: 0x060023BA RID: 9146 RVA: 0x0000C185 File Offset: 0x0000A385
		public Task<ApiResponse<string>> SetScore(int score, int playerProgress, string tournamentId)
		{
			return null;
		}

		// Token: 0x060023BB RID: 9147 RVA: 0x0000C188 File Offset: 0x0000A388
		private static WeeklyGetLeaderboardResponse ToModel(GetWeeklyLeaderboardResponse flatBuffer)
		{
			return null;
		}

		// Token: 0x060023BC RID: 9148 RVA: 0x0000C18B File Offset: 0x0000A38B
		private static WeeklyLeaderboardClaimResponse ClaimToModel(GetWeeklyLeaderboardResponse flatBuffer)
		{
			return null;
		}

		// Token: 0x0400131B RID: 4891
		private HttpProxy _httpProxy;

		// Token: 0x0400131C RID: 4892
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x0400131D RID: 4893
		private CancellationTokenSource _cancellationTokenSource;
	}
}
