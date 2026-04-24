using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000E9 RID: 233
	public class ReferralRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06000623 RID: 1571 RVA: 0x00003783 File Offset: 0x00001983
		public ReferralRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0000378B File Offset: 0x0000198B
		public void Initialize()
		{
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x0000378D File Offset: 0x0000198D
		public void Dispose()
		{
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x0000378F File Offset: 0x0000198F
		public void CancelRequests()
		{
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00003791 File Offset: 0x00001991
		public Task<ApiResponse<InviteDataResponse>> GetMyInviteData()
		{
			return null;
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00003794 File Offset: 0x00001994
		public Task<ApiResponse<ReferralWebResponse>> ConfirmReferralMilestone(string referrerPublicId)
		{
			return null;
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00003797 File Offset: 0x00001997
		public Task<ApiResponse<ClaimInviteRewardsResponse>> ClaimInviteRewards()
		{
			return null;
		}

		// Token: 0x04000350 RID: 848
		private readonly HttpProxy _httpProxy;

		// Token: 0x04000351 RID: 849
		private readonly BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04000352 RID: 850
		private CancellationTokenSource _cts;
	}
}
