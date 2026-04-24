using System;
using System.Threading;
using System.Threading.Tasks;
using magicsort.schemas.v1.liveops.skyjump;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x0200067A RID: 1658
	public class SkyJumpWithStageRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x060031CE RID: 12750 RVA: 0x0001074C File Offset: 0x0000E94C
		public SkyJumpWithStageRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x060031CF RID: 12751 RVA: 0x00010754 File Offset: 0x0000E954
		public void Initialize()
		{
		}

		// Token: 0x060031D0 RID: 12752 RVA: 0x00010756 File Offset: 0x0000E956
		public void Dispose()
		{
		}

		// Token: 0x060031D1 RID: 12753 RVA: 0x00010758 File Offset: 0x0000E958
		public void CancelRequests()
		{
		}

		// Token: 0x060031D2 RID: 12754 RVA: 0x0001075A File Offset: 0x0000E95A
		public Task<ApiResponse<SkyJumpWithStageResponseModel>> Get(int eventType, string tournamentId, int score)
		{
			return null;
		}

		// Token: 0x060031D3 RID: 12755 RVA: 0x0001075D File Offset: 0x0000E95D
		public Task<ApiResponse<SkyJumpWithStageResponseModel>> GetWithFlatBuffer(int eventType, string tournamentId, int score)
		{
			return null;
		}

		// Token: 0x060031D4 RID: 12756 RVA: 0x00010760 File Offset: 0x0000E960
		public Task<ApiResponse<SkyJumpWithStageResponseModel>> Join(int eventType)
		{
			return null;
		}

		// Token: 0x060031D5 RID: 12757 RVA: 0x00010763 File Offset: 0x0000E963
		public Task<ApiResponse<SkyJumpWithStageResponseModel>> JoinWithFlatBuffer(int eventType)
		{
			return null;
		}

		// Token: 0x060031D6 RID: 12758 RVA: 0x00010766 File Offset: 0x0000E966
		public Task<ApiResponse<SkyJumpWithStageResponseModel>> Claim(int eventType, string tournamentId, int score)
		{
			return null;
		}

		// Token: 0x060031D7 RID: 12759 RVA: 0x00010769 File Offset: 0x0000E969
		public Task<ApiResponse<SkyJumpWithStageResponseModel>> ClaimWithFlatBuffer(int eventType, string tournamentId, int score)
		{
			return null;
		}

		// Token: 0x060031D8 RID: 12760 RVA: 0x0001076C File Offset: 0x0000E96C
		public Task<ApiResponse<SkyJumpWithStageGetNextTournamentStartTimeResponseModel>> GetNextTournamentStartTime(int eventType)
		{
			return null;
		}

		// Token: 0x060031D9 RID: 12761 RVA: 0x0001076F File Offset: 0x0000E96F
		public Task<ApiResponse<SkyJumpWithStageGetNextTournamentStartTimeResponseModel>> GetNextTournamentStartTimeWithFlatBuffer(int eventType)
		{
			return null;
		}

		// Token: 0x060031DA RID: 12762 RVA: 0x00010772 File Offset: 0x0000E972
		private static SkyJumpWithStageResponseModel ToModel(StagedSkyJumpTournamentLeaderboardResponse flatBuffer)
		{
			return null;
		}

		// Token: 0x060031DB RID: 12763 RVA: 0x00010775 File Offset: 0x0000E975
		private static SkyJumpWithStageGetNextTournamentStartTimeResponseModel ToModel(GetStagedSkyJumpTournamentEndTimeResponse flatBuffer)
		{
			return null;
		}

		// Token: 0x04001C2B RID: 7211
		private HttpProxy _httpProxy;

		// Token: 0x04001C2C RID: 7212
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04001C2D RID: 7213
		private CancellationTokenSource _cancellationTokenSource;
	}
}
