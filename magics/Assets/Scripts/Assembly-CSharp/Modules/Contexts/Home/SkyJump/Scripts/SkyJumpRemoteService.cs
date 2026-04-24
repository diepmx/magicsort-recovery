using System;
using System.Threading;
using System.Threading.Tasks;
using magicsort.schemas.v1.liveops.lava_leaderboard;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006B1 RID: 1713
	public class SkyJumpRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x060034AD RID: 13485 RVA: 0x000117C0 File Offset: 0x0000F9C0
		public SkyJumpRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x060034AE RID: 13486 RVA: 0x000117C8 File Offset: 0x0000F9C8
		public void Initialize()
		{
		}

		// Token: 0x060034AF RID: 13487 RVA: 0x000117CA File Offset: 0x0000F9CA
		public void Dispose()
		{
		}

		// Token: 0x060034B0 RID: 13488 RVA: 0x000117CC File Offset: 0x0000F9CC
		public void CancelRequests()
		{
		}

		// Token: 0x060034B1 RID: 13489 RVA: 0x000117CE File Offset: 0x0000F9CE
		public Task<ApiResponse<SkyJumpResponseModel>> Get(int eventType, string tournamentId, int score)
		{
			return null;
		}

		// Token: 0x060034B2 RID: 13490 RVA: 0x000117D1 File Offset: 0x0000F9D1
		public Task<ApiResponse<SkyJumpResponseModel>> GetWithFlatBuffer(int eventType, string tournamentId, int score)
		{
			return null;
		}

		// Token: 0x060034B3 RID: 13491 RVA: 0x000117D4 File Offset: 0x0000F9D4
		public Task<ApiResponse<SkyJumpResponseModel>> Join(int eventType)
		{
			return null;
		}

		// Token: 0x060034B4 RID: 13492 RVA: 0x000117D7 File Offset: 0x0000F9D7
		public Task<ApiResponse<SkyJumpResponseModel>> JoinWithFlatBuffer(int eventType)
		{
			return null;
		}

		// Token: 0x060034B5 RID: 13493 RVA: 0x000117DA File Offset: 0x0000F9DA
		public Task<ApiResponse<SkyJumpResponseModel>> Claim(int eventType, string tournamentId, int score)
		{
			return null;
		}

		// Token: 0x060034B6 RID: 13494 RVA: 0x000117DD File Offset: 0x0000F9DD
		public Task<ApiResponse<SkyJumpResponseModel>> ClaimWithFlatBuffer(int eventType, string tournamentId, int score)
		{
			return null;
		}

		// Token: 0x060034B7 RID: 13495 RVA: 0x000117E0 File Offset: 0x0000F9E0
		public Task<ApiResponse<SkyJumpGetNextTournamentStartTimeResponseModel>> GetNextTournamentStartTime(int eventType)
		{
			return null;
		}

		// Token: 0x060034B8 RID: 13496 RVA: 0x000117E3 File Offset: 0x0000F9E3
		public Task<ApiResponse<SkyJumpGetNextTournamentStartTimeResponseModel>> GetNextTournamentStartTimeWithFlatBuffer(int eventType)
		{
			return null;
		}

		// Token: 0x060034B9 RID: 13497 RVA: 0x000117E6 File Offset: 0x0000F9E6
		private static SkyJumpResponseModel ToModel(LavaTournamentData flatBuffer)
		{
			return null;
		}

		// Token: 0x060034BA RID: 13498 RVA: 0x000117E9 File Offset: 0x0000F9E9
		private static SkyJumpGetNextTournamentStartTimeResponseModel ToModel(LavaTournamentStartTime flatBuffer)
		{
			return null;
		}

		// Token: 0x04001DB5 RID: 7605
		private HttpProxy _httpProxy;

		// Token: 0x04001DB6 RID: 7606
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04001DB7 RID: 7607
		private CancellationTokenSource _cancellationTokenSource;
	}
}
