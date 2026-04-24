using System;
using Modules.Contexts.Application.FirebaseNS.Scripts;

namespace Modules.Contexts.Application.RemoteConfig.Scripts
{
	// Token: 0x02000BE3 RID: 3043
	public class FirebaseConfigPersistenceService
	{
		// Token: 0x0600694C RID: 26956 RVA: 0x000222AF File Offset: 0x000204AF
		public void CacheConfigs(FirebaseRemoteConfigs remoteConfigs)
		{
		}

		// Token: 0x0600694D RID: 26957 RVA: 0x000222B1 File Offset: 0x000204B1
		public FirebaseRemoteConfigs GetRemoteConfigs()
		{
			return null;
		}

		// Token: 0x0600694E RID: 26958 RVA: 0x000222B4 File Offset: 0x000204B4
		public FirebaseRemoteConfigs GetDefaultConfigs()
		{
			return null;
		}

		// Token: 0x0600694F RID: 26959 RVA: 0x000222B7 File Offset: 0x000204B7
		private FirebaseRemoteConfigs LoadDefaultConfigs()
		{
			return null;
		}

		// Token: 0x06006950 RID: 26960 RVA: 0x0002ACFC File Offset: 0x00028EFC
		private T GetDefaultConfig<T>(string fileName, T defaultValue)
		{
			return default(T);
		}

		// Token: 0x06006951 RID: 26961 RVA: 0x000222BA File Offset: 0x000204BA
		private void Cache<T>(T model)
		{
		}

		// Token: 0x06006952 RID: 26962 RVA: 0x0002AD14 File Offset: 0x00028F14
		private T LoadCachedConfig<T>()
		{
			return default(T);
		}

		// Token: 0x06006953 RID: 26963 RVA: 0x000222BC File Offset: 0x000204BC
		private bool IsCached()
		{
			return false;
		}

		// Token: 0x06006954 RID: 26964 RVA: 0x000222BF File Offset: 0x000204BF
		public void Dispose()
		{
		}

		// Token: 0x04003D51 RID: 15697
		private const string CachedDirectoryName = "Configs";

		// Token: 0x04003D52 RID: 15698
		private const string CachedFileName = "CachedRemoteConfigs";

		// Token: 0x04003D53 RID: 15699
		private const string ResourcesDirectoryName = "DefaultConfigs";

		// Token: 0x04003D54 RID: 15700
		private FirebaseRemoteConfigs _defaultConfigs;
	}
}
