using System;
using System.Threading.Tasks;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Network.Http;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Application.ServerCommunication.Scripts
{
	// Token: 0x02000B6B RID: 2923
	public class RemoteTimeService : IService, IInitializable, IDisposable, ISecondUpdate
	{
		// Token: 0x170012DA RID: 4826
		// (get) Token: 0x0600642B RID: 25643 RVA: 0x00020924 File Offset: 0x0001EB24
		// (set) Token: 0x0600642C RID: 25644 RVA: 0x0002092C File Offset: 0x0001EB2C
		public DateTime RemoteTime { get; private set; }

		// Token: 0x170012DB RID: 4827
		// (get) Token: 0x0600642D RID: 25645 RVA: 0x00020935 File Offset: 0x0001EB35
		// (set) Token: 0x0600642E RID: 25646 RVA: 0x0002093D File Offset: 0x0001EB3D
		public bool ByPassRemoteTimeCheck { get; set; }

		// Token: 0x0600642F RID: 25647 RVA: 0x00020946 File Offset: 0x0001EB46
		public RemoteTimeService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig, CustomUpdater customUpdater)
		{
		}

		// Token: 0x06006430 RID: 25648 RVA: 0x0002094E File Offset: 0x0001EB4E
		public void Initialize()
		{
		}

		// Token: 0x06006431 RID: 25649 RVA: 0x00020950 File Offset: 0x0001EB50
		public void Dispose()
		{
		}

		// Token: 0x06006432 RID: 25650 RVA: 0x00020952 File Offset: 0x0001EB52
		public void SecondUpdate()
		{
		}

		// Token: 0x06006433 RID: 25651 RVA: 0x00020954 File Offset: 0x0001EB54
		public bool IsRemoteDaySameWithLocalDay()
		{
			return false;
		}

		// Token: 0x06006434 RID: 25652 RVA: 0x00020957 File Offset: 0x0001EB57
		private void GetAndSetRemoteTime()
		{
		}

		// Token: 0x06006435 RID: 25653 RVA: 0x00020959 File Offset: 0x0001EB59
		private Task<ApiResponse<RemoteTimeResponse>> GetRemoteTime()
		{
			return null;
		}

		// Token: 0x04003A58 RID: 14936
		private HttpProxy _httpProxy;

		// Token: 0x04003A59 RID: 14937
		private BackendEnvironmentConfig _backendEnvironmentConfig;

		// Token: 0x04003A5A RID: 14938
		private CustomUpdater _customUpdater;

		// Token: 0x04003A5C RID: 14940
		private int _coolDownDurationAsSeconds;

		// Token: 0x04003A5D RID: 14941
		private int _elapsedCoolDown;

		// Token: 0x04003A5E RID: 14942
		private int _maxCoolDownDurationAsSeconds;
	}
}
