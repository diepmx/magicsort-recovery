using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Application.Events.Scripts
{
	// Token: 0x02000BF1 RID: 3057
	public class GrandScreenShotRemoteService : IService, IInitializable, IDisposable
	{
		// Token: 0x06006B35 RID: 27445 RVA: 0x000229B8 File Offset: 0x00020BB8
		public GrandScreenShotRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x06006B36 RID: 27446 RVA: 0x000229C0 File Offset: 0x00020BC0
		public void Initialize()
		{
		}

		// Token: 0x06006B37 RID: 27447 RVA: 0x000229C2 File Offset: 0x00020BC2
		public void Dispose()
		{
		}

		// Token: 0x06006B38 RID: 27448 RVA: 0x000229C4 File Offset: 0x00020BC4
		public Task<ApiResponse<string>> SendScreenShot(byte[] screenShotAsBytes)
		{
			return null;
		}

		// Token: 0x04003DAE RID: 15790
		private HttpProxy _httpProxy;

		// Token: 0x04003DAF RID: 15791
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04003DB0 RID: 15792
		private CancellationTokenSource _cancellationTokenSource;
	}
}
