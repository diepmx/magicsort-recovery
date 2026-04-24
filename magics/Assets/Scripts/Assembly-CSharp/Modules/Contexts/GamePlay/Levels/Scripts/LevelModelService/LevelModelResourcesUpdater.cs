using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService
{
	// Token: 0x020003A8 RID: 936
	public class LevelModelResourcesUpdater
	{
		// Token: 0x06001487 RID: 5255 RVA: 0x000073A1 File Offset: 0x000055A1
		private void SaveLevelNamesInResourcesToLevelCatalog()
		{
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x000073A3 File Offset: 0x000055A3
		private Task<bool> DownloadAndPersistLevelConfigModelsToResources(List<string> seeds)
		{
			return null;
		}

		// Token: 0x06001489 RID: 5257 RVA: 0x000073A6 File Offset: 0x000055A6
		private Task<bool> TryDownloadAndPersistLevelsToResources(List<string> fileNames)
		{
			return null;
		}

		// Token: 0x0600148A RID: 5258 RVA: 0x000073A9 File Offset: 0x000055A9
		public bool IsInResources(string seedName)
		{
			return false;
		}

		// Token: 0x04000B02 RID: 2818
		private const string _persistentDirectoryName = "Levels";

		// Token: 0x04000B03 RID: 2819
		private const string _resourcesDirectoryName = "DefaultLevels";

		// Token: 0x04000B04 RID: 2820
		private LevelModelRemoteService _levelModelRemoteService;

		// Token: 0x04000B05 RID: 2821
		private LevelCatalog _levelsInResources;

		// Token: 0x04000B06 RID: 2822
		private const int _maxTotalLevelCountForBulkDownload = 120;
	}
}
