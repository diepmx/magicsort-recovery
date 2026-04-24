using System;
using Modules.Contexts.Application.RemoteConfig.Scripts;

namespace Modules.Contexts.Application.FirebaseNS.Scripts
{
	// Token: 0x02000BDF RID: 3039
	public class FirebaseRemoteConfigResolver
	{
		// Token: 0x060068D9 RID: 26841 RVA: 0x00021EF8 File Offset: 0x000200F8
		public FirebaseRemoteConfigResolver(FirebaseRemoteConfigFetcher firebaseRemoteConfigFetcher, FirebaseConfigPersistenceService firebaseConfigPersistenceService)
		{
		}

		// Token: 0x060068DA RID: 26842 RVA: 0x00021F00 File Offset: 0x00020100
		public FirebaseRemoteConfigs ResolveAndGetConfigService()
		{
			return null;
		}

		// Token: 0x060068DB RID: 26843 RVA: 0x00021F03 File Offset: 0x00020103
		private bool IsLevelConfigValid(BELevelConfig levelConfig)
		{
			return false;
		}

		// Token: 0x060068DC RID: 26844 RVA: 0x00021F06 File Offset: 0x00020106
		private void PrintAllConfigs()
		{
		}

		// Token: 0x060068DD RID: 26845 RVA: 0x00021F08 File Offset: 0x00020108
		private static void AddRootLevelConfigService(FirebaseRemoteConfigs remoteConfigs)
		{
		}

		// Token: 0x04003D1A RID: 15642
		private FirebaseRemoteConfigFetcher _firebaseRemoteConfigFetcher;

		// Token: 0x04003D1B RID: 15643
		private FirebaseConfigPersistenceService _firebaseConfigPersistenceService;
	}
}
