using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.Network.Http;

namespace Modules.Contexts.Application.GrandConfig.Scripts
{
	// Token: 0x02000BD5 RID: 3029
	public class GrandRemoteConfigRemoteService
	{
		// Token: 0x060068A2 RID: 26786 RVA: 0x00021E06 File Offset: 0x00020006
		public GrandRemoteConfigRemoteService(HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig)
		{
		}

		// Token: 0x060068A3 RID: 26787 RVA: 0x00021E0E File Offset: 0x0002000E
		public Task<ApiResponse<GrandRemoteConfigResponse>> GetConfigs(string configName, int configType, int progress)
		{
			return null;
		}

		// Token: 0x060068A4 RID: 26788 RVA: 0x00021E11 File Offset: 0x00020011
		public Task<ApiResponse<GrandRemoteDailyLevelsConfigResponse>> GetDailyConfig(string configName)
		{
			return null;
		}

		// Token: 0x04003CF3 RID: 15603
		private HttpProxy _httpProxy;

		// Token: 0x04003CF4 RID: 15604
		private BackendEnvironmentConfig _backendEnvironmentConfig;
	}
}
