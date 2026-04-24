using System;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;

namespace Modules.Contexts.Application.GrandConfig.Scripts
{
	// Token: 0x02000BCF RID: 3023
	public class GrandConfigPersistenceService
	{
		// Token: 0x06006877 RID: 26743 RVA: 0x00021CFF File Offset: 0x0001FEFF
		public void CacheRegularLevelsConfigs(GrandRemoteRegularLevelsConfigs remoteRegularLevelsConfigs)
		{
		}

		// Token: 0x06006878 RID: 26744 RVA: 0x00021D01 File Offset: 0x0001FF01
		public void CacheDailyLevelConfigs(GrandRemoteDailyLevelsConfig grandRemoteDailyLevelsConfig)
		{
		}

		// Token: 0x06006879 RID: 26745 RVA: 0x00021D03 File Offset: 0x0001FF03
		public bool TryGetCachedGrandRemoteRegularLevelsConfigsOrFallback(out GrandRemoteRegularLevelsConfigs remoteRegularLevelsConfigs)
		{
			remoteRegularLevelsConfigs = null;
			return false;
		}

		// Token: 0x0600687A RID: 26746 RVA: 0x00021D09 File Offset: 0x0001FF09
		public bool TryGetCachedGrandRemoteDailyLevelsConfigsOrFallback(out GrandRemoteDailyLevelsConfig remoteConfigs)
		{
			remoteConfigs = null;
			return false;
		}

		// Token: 0x0600687B RID: 26747 RVA: 0x00021D0F File Offset: 0x0001FF0F
		public GrandRemoteRegularLevelsConfigs GetDefaultRegularLevelsConfigs()
		{
			return null;
		}

		// Token: 0x0600687C RID: 26748 RVA: 0x00021D12 File Offset: 0x0001FF12
		public GrandRemoteDailyLevelsConfig GetDefaultDailyLevelsConfigs()
		{
			return null;
		}

		// Token: 0x0600687D RID: 26749 RVA: 0x00021D15 File Offset: 0x0001FF15
		private GrandRemoteRegularLevelsConfigs LoadDefaultRegularConfigs()
		{
			return null;
		}

		// Token: 0x0600687E RID: 26750 RVA: 0x0002AC6C File Offset: 0x00028E6C
		private T GetDefaultConfig<T>(string fileName, T defaultValue)
		{
			return default(T);
		}

		// Token: 0x0600687F RID: 26751 RVA: 0x00021D18 File Offset: 0x0001FF18
		private void Cache<T>(T model, string fileName)
		{
		}

		// Token: 0x06006880 RID: 26752 RVA: 0x0002AC84 File Offset: 0x00028E84
		private T LoadCachedConfig<T>(string fileName)
		{
			return default(T);
		}

		// Token: 0x06006881 RID: 26753 RVA: 0x00021D1A File Offset: 0x0001FF1A
		private bool IsCached(string fileName)
		{
			return false;
		}

		// Token: 0x06006882 RID: 26754 RVA: 0x00021D1D File Offset: 0x0001FF1D
		public void Dispose()
		{
		}

		// Token: 0x04003CDD RID: 15581
		private const string CachedDirectoryName = "GrandConfigs";

		// Token: 0x04003CDE RID: 15582
		private const string CachedRegularLevelsFileName = "GrandCachedRemoteConfigs";

		// Token: 0x04003CDF RID: 15583
		private const string CachedDailyLevelsFileName = "GrandCachedDailyLevelsRemoteConfigs";

		// Token: 0x04003CE0 RID: 15584
		private const string ResourcesDirectoryName = "DefaultConfigs";

		// Token: 0x04003CE1 RID: 15585
		private GrandRemoteRegularLevelsConfigs _defaultRegularLevelsRegularLevelsConfigs;

		// Token: 0x04003CE2 RID: 15586
		private GrandRemoteDailyLevelsConfig _defaultDailyLevelsConfig;
	}
}
