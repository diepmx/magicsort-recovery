using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Network.Http;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B7C RID: 2940
	public class SyncRemoteService
	{
		// Token: 0x0600645E RID: 25694 RVA: 0x00020A2B File Offset: 0x0001EC2B
		public SyncRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x0600645F RID: 25695 RVA: 0x00020A33 File Offset: 0x0001EC33
		public Task<ApiResponse<string>> AckForceFetched()
		{
			return null;
		}

		// Token: 0x06006460 RID: 25696 RVA: 0x00020A36 File Offset: 0x0001EC36
		public Task<ApiResponse<string>> SyncUserDataAsync(SyncRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06006461 RID: 25697 RVA: 0x00020A39 File Offset: 0x0001EC39
		public Task<ApiResponse<string>> DeleteUserDataAsync()
		{
			return null;
		}

		// Token: 0x06006462 RID: 25698 RVA: 0x00020A3C File Offset: 0x0001EC3C
		public Task<ApiResponse<string>> DeleteProdUserDataAsync()
		{
			return null;
		}

		// Token: 0x06006463 RID: 25699 RVA: 0x00020A3F File Offset: 0x0001EC3F
		public Task<ApiResponse<GetDataResponse>> GetDataAsync()
		{
			return null;
		}

		// Token: 0x06006464 RID: 25700 RVA: 0x00020A42 File Offset: 0x0001EC42
		public Task<ApiResponse<string>> ChangeProfileAsync(ChangeProfileRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06006465 RID: 25701 RVA: 0x00020A45 File Offset: 0x0001EC45
		public Task<ApiResponse<FacebookSyncResponse>> FacebookSync(FacebookSyncRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x06006466 RID: 25702 RVA: 0x00020A48 File Offset: 0x0001EC48
		public Task<ApiResponse<AppleSyncResponse>> AppleSync(AppleSyncRequestModel requestModel)
		{
			return null;
		}

		// Token: 0x04003A86 RID: 14982
		private readonly HttpProxy _httpProxy;

		// Token: 0x04003A87 RID: 14983
		private readonly BackendEnvironmentConfig _backendEnvironmentConfig;
	}
}
