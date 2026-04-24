using System;
using System.Collections.Generic;
using Modules.Contexts.Application.GrandConfig.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService
{
	// Token: 0x020003A2 RID: 930
	public class LevelModelPersistenceService : IService, IInitializable, IDisposable, ISecondUpdate, IDataInitializable
	{
		// Token: 0x0600145F RID: 5215 RVA: 0x000072CE File Offset: 0x000054CE
		public LevelModelPersistenceService(IPlayerService playerService, RemoteConfigs remoteConfigs, LevelModelRemoteService levelModelRemoteService, CustomUpdater customUpdater)
		{
		}

		// Token: 0x06001460 RID: 5216 RVA: 0x000072D6 File Offset: 0x000054D6
		public void Initialize()
		{
		}

		// Token: 0x06001461 RID: 5217 RVA: 0x000072D8 File Offset: 0x000054D8
		public void ResetForDebugger()
		{
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x000072DA File Offset: 0x000054DA
		public void InitializeData()
		{
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x000072DC File Offset: 0x000054DC
		public void SecondUpdate()
		{
		}

		// Token: 0x06001464 RID: 5220 RVA: 0x000072DE File Offset: 0x000054DE
		private List<LevelBatch> GetBatchedFileNamesFromSeeds(HashSet<string> seeds, int fromLevel, int toLevel)
		{
			return null;
		}

		// Token: 0x06001465 RID: 5221 RVA: 0x000072E1 File Offset: 0x000054E1
		private HashSet<string> GetLevelSeedsBetweenLevelsIncluded(int fromLevel, int toLevel)
		{
			return null;
		}

		// Token: 0x06001466 RID: 5222 RVA: 0x000072E4 File Offset: 0x000054E4
		private LevelConfigModel GetLevelConfigModelAtLevel(int level)
		{
			return null;
		}

		// Token: 0x06001467 RID: 5223 RVA: 0x000072E7 File Offset: 0x000054E7
		private LevelConfigModel GetLevelConfigModel(GrandRemoteRegularLevelsConfigs remoteRegularLevelsConfigs, int level)
		{
			return null;
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x000072EA File Offset: 0x000054EA
		private LevelConfigModel GetRegularLevelConfigModel(GrandRemoteRegularLevelsConfigs remoteRegularLevelsConfigs, int level)
		{
			return null;
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x000072ED File Offset: 0x000054ED
		private LevelConfigModel GetLoopLevelConfigModel(GrandRemoteRegularLevelsConfigs remoteRegularLevelsConfigs, int level)
		{
			return null;
		}

		// Token: 0x0600146A RID: 5226 RVA: 0x000072F0 File Offset: 0x000054F0
		private void TryDownloadAndPersistBatch(LevelBatch levelBatch)
		{
		}

		// Token: 0x0600146B RID: 5227 RVA: 0x000072F2 File Offset: 0x000054F2
		public LevelModel GetDefaultLevelFromResources(string seed)
		{
			return null;
		}

		// Token: 0x0600146C RID: 5228 RVA: 0x000072F5 File Offset: 0x000054F5
		public bool TryGetLevelModelFromPersistentPath(string fileName, out LevelModel levelModel)
		{
			levelModel = null;
			return false;
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x000072FB File Offset: 0x000054FB
		private bool IsCached(string seedName)
		{
			return false;
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x000072FE File Offset: 0x000054FE
		public bool IsInResources(string seedName)
		{
			return false;
		}

		// Token: 0x0600146F RID: 5231 RVA: 0x00007301 File Offset: 0x00005501
		public bool IsInPersistentPath(string seedName)
		{
			return false;
		}

		// Token: 0x06001470 RID: 5232 RVA: 0x00007304 File Offset: 0x00005504
		public void Dispose()
		{
		}

		// Token: 0x04000AEA RID: 2794
		private IPlayerService _playerService;

		// Token: 0x04000AEB RID: 2795
		private CustomUpdater _customUpdater;

		// Token: 0x04000AEC RID: 2796
		private const string _persistentDirectoryName = "Levels";

		// Token: 0x04000AED RID: 2797
		private const string _resourcesDirectoryName = "DefaultLevels";

		// Token: 0x04000AEE RID: 2798
		private const string _levelCatalogResourcesFileName = "levelcatalog";

		// Token: 0x04000AEF RID: 2799
		private const string _levelCatalogPersistentFileName = "levelcatalog";

		// Token: 0x04000AF0 RID: 2800
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04000AF1 RID: 2801
		private LevelModelRemoteService _levelModelRemoteService;

		// Token: 0x04000AF2 RID: 2802
		private const int _maxTotalLevelCountForBulkDownload = 120;

		// Token: 0x04000AF3 RID: 2803
		private HashSet<string> _seedsFromRemote;

		// Token: 0x04000AF4 RID: 2804
		private LevelCatalog _levelsInResources;

		// Token: 0x04000AF5 RID: 2805
		private LevelCatalog _levelsInPersistentPath;

		// Token: 0x04000AF6 RID: 2806
		private LevelBatches _levelBatches;

		// Token: 0x04000AF7 RID: 2807
		private DateTime _coolDownEndTime;

		// Token: 0x04000AF8 RID: 2808
		private float _coolDownDurationAsSeconds;

		// Token: 0x04000AF9 RID: 2809
		private const float _maxCoolDownDurationAsSeconds = 200f;
	}
}
