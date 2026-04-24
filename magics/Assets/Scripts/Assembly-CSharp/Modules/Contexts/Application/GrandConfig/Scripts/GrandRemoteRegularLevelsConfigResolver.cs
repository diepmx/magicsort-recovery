using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.FirebaseNS.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.Network.Http;

namespace Modules.Contexts.Application.GrandConfig.Scripts
{
	// Token: 0x02000BD7 RID: 3031
	public class GrandRemoteRegularLevelsConfigResolver
	{
		// Token: 0x060068A8 RID: 26792 RVA: 0x00021E21 File Offset: 0x00020021
		public GrandRemoteRegularLevelsConfigResolver(FirebaseRemoteConfigs firebaseRemoteConfigs, HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig, GrandConfigPersistenceService grandConfigPersistenceService)
		{
		}

		// Token: 0x060068A9 RID: 26793 RVA: 0x00021E29 File Offset: 0x00020029
		public Task<GrandRemoteRegularLevelsConfigs> FetchAndResolveConfig(int progress)
		{
			return null;
		}

		// Token: 0x060068AA RID: 26794 RVA: 0x00021E2C File Offset: 0x0002002C
		private void ResolveAndCacheConfig()
		{
		}

		// Token: 0x04003CF8 RID: 15608
		private GrandRemoteConfigFetcher _configFetcher;

		// Token: 0x04003CF9 RID: 15609
		private GrandConfigPersistenceService _grandConfigPersistenceService;

		// Token: 0x04003CFA RID: 15610
		private GrandRemoteRegularLevelsConfigs _grandRemoteRegularLevelsConfigs;
	}
}
