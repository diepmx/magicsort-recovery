using System;
using System.Threading;
using System.Threading.Tasks;
using magicsort.schemas.v1.liveops.champions_league;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.ChampionsLeague.Services
{
	// Token: 0x02000AE9 RID: 2793
	public class ChampionsLeagueRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06005EA2 RID: 24226 RVA: 0x0001ED12 File Offset: 0x0001CF12
		public ChampionsLeagueRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06005EA3 RID: 24227 RVA: 0x0001ED1A File Offset: 0x0001CF1A
		public void Initialize()
		{
		}

		// Token: 0x06005EA4 RID: 24228 RVA: 0x0001ED1C File Offset: 0x0001CF1C
		public void Dispose()
		{
		}

		// Token: 0x06005EA5 RID: 24229 RVA: 0x0001ED1E File Offset: 0x0001CF1E
		public Task<ApiResponse<GetPreJoinLeagueLeaderboardResponse>> PreJoin(long tournamentType)
		{
			return null;
		}

		// Token: 0x06005EA6 RID: 24230 RVA: 0x0001ED21 File Offset: 0x0001CF21
		public Task<ApiResponse<GetPreJoinLeagueLeaderboardResponse>> PreJoinWithFlatBuffer(long tournamentType)
		{
			return null;
		}

		// Token: 0x06005EA7 RID: 24231 RVA: 0x0001ED24 File Offset: 0x0001CF24
		public Task<ApiResponse<GetPreJoinLeagueLeaderboardResponse>> GetPreJoinScore(string tournamentId, long score)
		{
			return null;
		}

		// Token: 0x06005EA8 RID: 24232 RVA: 0x0001ED27 File Offset: 0x0001CF27
		public Task<ApiResponse<GetPreJoinLeagueLeaderboardResponse>> GetPreJoinScoreWithFlatBuffer(string tournamentId, long score)
		{
			return null;
		}

		// Token: 0x06005EA9 RID: 24233 RVA: 0x0001ED2A File Offset: 0x0001CF2A
		public Task<ApiResponse<GetChampionsLeagueLeaderboardResponse>> Join(long tournamentType)
		{
			return null;
		}

		// Token: 0x06005EAA RID: 24234 RVA: 0x0001ED2D File Offset: 0x0001CF2D
		public Task<ApiResponse<GetChampionsLeagueLeaderboardResponse>> JoinWithFlatBuffer(long tournamentType)
		{
			return null;
		}

		// Token: 0x06005EAB RID: 24235 RVA: 0x0001ED30 File Offset: 0x0001CF30
		public Task<ApiResponse<GetChampionsLeagueLeaderboardResponse>> GetLeaderboard(string tournamentId, long tournamentType, long score)
		{
			return null;
		}

		// Token: 0x06005EAC RID: 24236 RVA: 0x0001ED33 File Offset: 0x0001CF33
		public Task<ApiResponse<GetChampionsLeagueLeaderboardResponse>> GetLeaderboardWithFlatBuffer(string tournamentId, long tournamentType, long score)
		{
			return null;
		}

		// Token: 0x06005EAD RID: 24237 RVA: 0x0001ED36 File Offset: 0x0001CF36
		public Task<ApiResponse<GetPreJoinLeagueLeaderboardResponse>> Claim()
		{
			return null;
		}

		// Token: 0x06005EAE RID: 24238 RVA: 0x0001ED39 File Offset: 0x0001CF39
		public Task<ApiResponse<GetPreJoinLeagueLeaderboardResponse>> ClaimWithFlatBuffer()
		{
			return null;
		}

		// Token: 0x06005EAF RID: 24239 RVA: 0x0001ED3C File Offset: 0x0001CF3C
		private static GetPreJoinLeagueLeaderboardResponse ToModel(GetPreJoinLeagueLeaderboardResponse flatBuffer)
		{
			return null;
		}

		// Token: 0x06005EB0 RID: 24240 RVA: 0x0001ED3F File Offset: 0x0001CF3F
		private static GetChampionsLeagueLeaderboardResponse ToModel(GetChampionsLeagueLeaderboardResponse flatBuffer)
		{
			return null;
		}

		// Token: 0x04003707 RID: 14087
		private HttpProxy _httpProxy;

		// Token: 0x04003708 RID: 14088
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04003709 RID: 14089
		private CancellationTokenSource _cancellationTokenSource;
	}
}
