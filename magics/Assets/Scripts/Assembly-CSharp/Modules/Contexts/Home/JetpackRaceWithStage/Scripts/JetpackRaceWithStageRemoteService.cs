using System;
using System.Threading;
using System.Threading.Tasks;
using magicsort.schemas.v1.liveops.jet_pack_v2;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts
{
	// Token: 0x02000985 RID: 2437
	public class JetpackRaceWithStageRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x0600516B RID: 20843 RVA: 0x0001A98F File Offset: 0x00018B8F
		public JetpackRaceWithStageRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x0600516C RID: 20844 RVA: 0x0001A997 File Offset: 0x00018B97
		public void Initialize()
		{
		}

		// Token: 0x0600516D RID: 20845 RVA: 0x0001A999 File Offset: 0x00018B99
		public void Dispose()
		{
		}

		// Token: 0x0600516E RID: 20846 RVA: 0x0001A99B File Offset: 0x00018B9B
		public void CancelRequests()
		{
		}

		// Token: 0x0600516F RID: 20847 RVA: 0x0001A99D File Offset: 0x00018B9D
		public Task<ApiResponse<JetpackRaceWithStageResponseModel>> Get(int eventType, string leaderboardId, int score)
		{
			return null;
		}

		// Token: 0x06005170 RID: 20848 RVA: 0x0001A9A0 File Offset: 0x00018BA0
		public Task<ApiResponse<JetpackRaceWithStageResponseModel>> GetWithFlatBuffer(int eventType, string leaderboardId, int score)
		{
			return null;
		}

		// Token: 0x06005171 RID: 20849 RVA: 0x0001A9A3 File Offset: 0x00018BA3
		public Task<ApiResponse<JetpackRaceWithStageResponseModel>> Join(int eventType)
		{
			return null;
		}

		// Token: 0x06005172 RID: 20850 RVA: 0x0001A9A6 File Offset: 0x00018BA6
		public Task<ApiResponse<JetpackRaceWithStageResponseModel>> JoinWithFlatBuffer(int eventType)
		{
			return null;
		}

		// Token: 0x06005173 RID: 20851 RVA: 0x0001A9A9 File Offset: 0x00018BA9
		public Task<ApiResponse<JetpackRaceWithStageResponseModel>> Claim(int eventType, string leaderboardId, int score)
		{
			return null;
		}

		// Token: 0x06005174 RID: 20852 RVA: 0x0001A9AC File Offset: 0x00018BAC
		public Task<ApiResponse<JetpackRaceWithStageResponseModel>> ClaimWithFlatBuffer(int eventType, string leaderboardId, int score)
		{
			return null;
		}

		// Token: 0x06005175 RID: 20853 RVA: 0x0001A9AF File Offset: 0x00018BAF
		public Task<ApiResponse<JetpackRaceWithStageGetNextRaceEndTimeResponseModel>> GetNextRaceEndTime(int eventType)
		{
			return null;
		}

		// Token: 0x06005176 RID: 20854 RVA: 0x0001A9B2 File Offset: 0x00018BB2
		public Task<ApiResponse<JetpackRaceWithStageGetNextRaceEndTimeResponseModel>> GetNextRaceEndTimeWithFlatBuffer(int eventType)
		{
			return null;
		}

		// Token: 0x06005177 RID: 20855 RVA: 0x0001A9B5 File Offset: 0x00018BB5
		private static JetpackRaceWithStageGetNextRaceEndTimeResponseModel ToModel(GetJetPackEndTimeResponseV2 flatBuffer)
		{
			return null;
		}

		// Token: 0x06005178 RID: 20856 RVA: 0x0001A9B8 File Offset: 0x00018BB8
		private static JetpackRaceWithStageResponseModel ToModel(JetPackResponseV2 flatBuffer)
		{
			return null;
		}

		// Token: 0x04002ED4 RID: 11988
		private HttpProxy _httpProxy;

		// Token: 0x04002ED5 RID: 11989
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04002ED6 RID: 11990
		private CancellationTokenSource _cancellationTokenSource;
	}
}
