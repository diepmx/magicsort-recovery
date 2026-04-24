using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B70 RID: 2928
	public class SegmentRemoteService : IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x06006443 RID: 25667 RVA: 0x0002099C File Offset: 0x0001EB9C
		public SegmentRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06006444 RID: 25668 RVA: 0x000209A4 File Offset: 0x0001EBA4
		public void Initialize()
		{
		}

		// Token: 0x06006445 RID: 25669 RVA: 0x000209A6 File Offset: 0x0001EBA6
		public void Dispose()
		{
		}

		// Token: 0x06006446 RID: 25670 RVA: 0x000209A8 File Offset: 0x0001EBA8
		public void CancelRequests()
		{
		}

		// Token: 0x06006447 RID: 25671 RVA: 0x000209AA File Offset: 0x0001EBAA
		public Task<ApiResponse<SegmentResponse>> SendGetSegmentResponse()
		{
			return null;
		}

		// Token: 0x06006448 RID: 25672 RVA: 0x000209AD File Offset: 0x0001EBAD
		public Task<ApiResponse<string>> ChangeUserType(string userType, string segment)
		{
			return null;
		}

		// Token: 0x04003A68 RID: 14952
		private HttpProxy _httpProxy;

		// Token: 0x04003A69 RID: 14953
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04003A6A RID: 14954
		private CancellationTokenSource _cancellationTokenSource;
	}
}
