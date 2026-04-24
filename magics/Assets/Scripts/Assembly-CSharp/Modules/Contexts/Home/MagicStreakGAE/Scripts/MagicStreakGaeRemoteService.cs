using System;
using System.Threading;
using System.Threading.Tasks;
using magicsort.schemas.v1.liveops.gae;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008D4 RID: 2260
	public class MagicStreakGaeRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06004A4A RID: 19018 RVA: 0x00018577 File Offset: 0x00016777
		public MagicStreakGaeRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06004A4B RID: 19019 RVA: 0x0001857F File Offset: 0x0001677F
		public void Initialize()
		{
		}

		// Token: 0x06004A4C RID: 19020 RVA: 0x00018581 File Offset: 0x00016781
		public void Dispose()
		{
		}

		// Token: 0x06004A4D RID: 19021 RVA: 0x00018583 File Offset: 0x00016783
		public Task<ApiResponse<MagicStreakGaeResponseModel>> SendRequest(MagicStreakGaeRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06004A4E RID: 19022 RVA: 0x00018586 File Offset: 0x00016786
		public Task<ApiResponse<MagicStreakGaeResponseModel>> SendRequestWithFlatBuffer(MagicStreakGaeRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06004A4F RID: 19023 RVA: 0x00018589 File Offset: 0x00016789
		private static MagicStreakGaeResponseModel ToModel(GetGAEEventResponse flatBuffer)
		{
			return null;
		}

		// Token: 0x04002AC3 RID: 10947
		private HttpProxy _httpProxy;

		// Token: 0x04002AC4 RID: 10948
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04002AC5 RID: 10949
		private CancellationTokenSource _cancellationTokenSource;
	}
}
