using System;
using System.Threading;
using System.Threading.Tasks;
using magicsort.schemas.v1.liveops.global_leaderboard;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.PermanentLeaderboard.Scripts
{
	// Token: 0x02000757 RID: 1879
	public class PermanentLeaderboardRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06003B22 RID: 15138 RVA: 0x00013879 File Offset: 0x00011A79
		public PermanentLeaderboardRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06003B23 RID: 15139 RVA: 0x00013881 File Offset: 0x00011A81
		public void Initialize()
		{
		}

		// Token: 0x06003B24 RID: 15140 RVA: 0x00013883 File Offset: 0x00011A83
		public void Dispose()
		{
		}

		// Token: 0x06003B25 RID: 15141 RVA: 0x00013885 File Offset: 0x00011A85
		public Task<ApiResponse<PermanentLeaderboardResponse>> GetLeaderboard()
		{
			return null;
		}

		// Token: 0x06003B26 RID: 15142 RVA: 0x00013888 File Offset: 0x00011A88
		public Task<ApiResponse<GetLeaderboardsResponse>> GetLeaderboardAsFlatBuffer()
		{
			return null;
		}

		// Token: 0x040021E9 RID: 8681
		private HttpProxy _httpProxy;

		// Token: 0x040021EA RID: 8682
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x040021EB RID: 8683
		private CancellationTokenSource _cancellationTokenSource;
	}
}
