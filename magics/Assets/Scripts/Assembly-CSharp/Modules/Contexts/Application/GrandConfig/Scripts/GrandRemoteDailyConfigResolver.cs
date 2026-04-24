using System;
using System.Threading.Tasks;
using Modules.Contexts.Application.FirebaseNS.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Infrastructure.Network.Http;

namespace Modules.Contexts.Application.GrandConfig.Scripts
{
	// Token: 0x02000BD6 RID: 3030
	public class GrandRemoteDailyConfigResolver
	{
		// Token: 0x060068A5 RID: 26789 RVA: 0x00021E14 File Offset: 0x00020014
		public GrandRemoteDailyConfigResolver(FirebaseRemoteConfigs firebaseRemoteConfigs, HttpProxy httpProxy, BackendEnvironmentConfig backendEnvironmentConfig, GrandConfigPersistenceService grandConfigPersistenceService)
		{
		}

		// Token: 0x060068A6 RID: 26790 RVA: 0x00021E1C File Offset: 0x0002001C
		public Task<GrandRemoteDailyLevelsConfig> FetchAndResolveConfig()
		{
			return null;
		}

		// Token: 0x060068A7 RID: 26791 RVA: 0x00021E1F File Offset: 0x0002001F
		private void ResolveAndCacheConfig()
		{
		}

		// Token: 0x04003CF5 RID: 15605
		private GrandRemoteConfigFetcher _configFetcher;

		// Token: 0x04003CF6 RID: 15606
		private GrandConfigPersistenceService _grandConfigPersistenceService;

		// Token: 0x04003CF7 RID: 15607
		private GrandRemoteDailyLevelsConfig _grandRemoteDailyLevelsConfig;
	}
}
