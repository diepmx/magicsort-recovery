using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle.Serialization;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Infrastructure.Common.Scripts.Component;

namespace Modules.Contexts.GamePlay.Board.Common.Scripts
{
	// Token: 0x0200048F RID: 1167
	public class BottleCollections
	{
		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06002060 RID: 8288 RVA: 0x0000B088 File Offset: 0x00009288
		// (set) Token: 0x06002061 RID: 8289 RVA: 0x0000B090 File Offset: 0x00009290
		public BottleCollection BottleCollection { get; private set; }

		// Token: 0x06002062 RID: 8290 RVA: 0x0000B099 File Offset: 0x00009299
		public void GenerateBottleCollections(LevelAndLevelConfigModel levelAndLevelConfigModel, bool isDaily)
		{
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x0000B09B File Offset: 0x0000929B
		private static BottleCollection GenerateBottleCollection(List<BottleItemModel> bottleModels, bool isDaily, LevelDifficultyType levelDifficultyType)
		{
			return null;
		}

		// Token: 0x06002064 RID: 8292 RVA: 0x0000B09E File Offset: 0x0000929E
		public int GetBottleCollectionIndex()
		{
			return 0;
		}

		// Token: 0x06002065 RID: 8293 RVA: 0x0000B0A1 File Offset: 0x000092A1
		public bool TryGetPreviousBottleCollection(out BottleCollection bottleCollection)
		{
			bottleCollection = null;
			return false;
		}

		// Token: 0x06002066 RID: 8294 RVA: 0x0000B0A7 File Offset: 0x000092A7
		public void NextBottleCollection()
		{
		}

		// Token: 0x06002067 RID: 8295 RVA: 0x0000B0A9 File Offset: 0x000092A9
		public bool IsLastCollection()
		{
			return false;
		}

		// Token: 0x06002068 RID: 8296 RVA: 0x0000B0AC File Offset: 0x000092AC
		public void Deinitialize()
		{
		}

		// Token: 0x06002069 RID: 8297 RVA: 0x0000B0AE File Offset: 0x000092AE
		public bool IsCollectionCleared()
		{
			return false;
		}

		// Token: 0x0600206A RID: 8298 RVA: 0x0000B0B1 File Offset: 0x000092B1
		public bool IsCollectionStuck()
		{
			return false;
		}

		// Token: 0x0600206B RID: 8299 RVA: 0x0000B0B4 File Offset: 0x000092B4
		public List<ABlockerItem> GetBlockers()
		{
			return null;
		}

		// Token: 0x0600206C RID: 8300 RVA: 0x0000B0B7 File Offset: 0x000092B7
		public bool HasLongBottle()
		{
			return false;
		}

		// Token: 0x04001167 RID: 4455
		private readonly List<BottleCollection> _bottleCollections;

		// Token: 0x04001168 RID: 4456
		private int _currentBottleCollectionIndex;
	}
}
