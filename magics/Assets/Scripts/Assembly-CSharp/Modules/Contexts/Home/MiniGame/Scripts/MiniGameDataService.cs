using System;
using System.Collections.Generic;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MiniGame.Scripts
{
	// Token: 0x0200083C RID: 2108
	public class MiniGameDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, IDeletable, ISyncable
	{
		// Token: 0x060043CD RID: 17357 RVA: 0x0001663F File Offset: 0x0001483F
		public MiniGameDataService(ISaveLoad<MiniGameModel> saveLoad)
		{
		}

		// Token: 0x060043CE RID: 17358 RVA: 0x00016647 File Offset: 0x00014847
		public void Initialize()
		{
		}

		// Token: 0x060043CF RID: 17359 RVA: 0x00016649 File Offset: 0x00014849
		public void LateUpdate()
		{
		}

		// Token: 0x060043D0 RID: 17360 RVA: 0x0001664B File Offset: 0x0001484B
		public void Dispose()
		{
		}

		// Token: 0x060043D1 RID: 17361 RVA: 0x0001664D File Offset: 0x0001484D
		public void DeleteData()
		{
		}

		// Token: 0x060043D2 RID: 17362 RVA: 0x0001664F File Offset: 0x0001484F
		public void StartNewEvent(MiniGameEventInfoResponse response)
		{
		}

		// Token: 0x060043D3 RID: 17363 RVA: 0x00016651 File Offset: 0x00014851
		public MiniGameCacheModel GetCachedEventInfo()
		{
			return null;
		}

		// Token: 0x060043D4 RID: 17364 RVA: 0x00016654 File Offset: 0x00014854
		public void ClaimEvent()
		{
		}

		// Token: 0x060043D5 RID: 17365 RVA: 0x00016656 File Offset: 0x00014856
		public bool IsClaimed()
		{
			return false;
		}

		// Token: 0x060043D6 RID: 17366 RVA: 0x00016659 File Offset: 0x00014859
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x060043D7 RID: 17367 RVA: 0x0001665B File Offset: 0x0001485B
		public void MarkEventIntroducedEverInLifeTime()
		{
		}

		// Token: 0x060043D8 RID: 17368 RVA: 0x0001665D File Offset: 0x0001485D
		public void ResetEventIntroducedEverInLifeTime()
		{
		}

		// Token: 0x060043D9 RID: 17369 RVA: 0x0001665F File Offset: 0x0001485F
		public bool IsEventIntroducedEverInLifeTime()
		{
			return false;
		}

		// Token: 0x060043DA RID: 17370 RVA: 0x00016662 File Offset: 0x00014862
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x060043DB RID: 17371 RVA: 0x00016665 File Offset: 0x00014865
		public void DataSynced()
		{
		}

		// Token: 0x060043DC RID: 17372 RVA: 0x00016667 File Offset: 0x00014867
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x060043DD RID: 17373 RVA: 0x0001666A File Offset: 0x0001486A
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x060043DE RID: 17374 RVA: 0x0001666D File Offset: 0x0001486D
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x060043DF RID: 17375 RVA: 0x0001666F File Offset: 0x0001486F
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x060043E0 RID: 17376 RVA: 0x00016672 File Offset: 0x00014872
		public int GetTridentCount()
		{
			return 0;
		}

		// Token: 0x060043E1 RID: 17377 RVA: 0x00016675 File Offset: 0x00014875
		public void ChangeTridentCount(int changeAmount)
		{
		}

		// Token: 0x060043E2 RID: 17378 RVA: 0x00016677 File Offset: 0x00014877
		public int GetLastTridentIncreaseCount()
		{
			return 0;
		}

		// Token: 0x060043E3 RID: 17379 RVA: 0x0001667A File Offset: 0x0001487A
		public void SetLastTridentIncreaseCount(int count)
		{
		}

		// Token: 0x060043E4 RID: 17380 RVA: 0x0001667C File Offset: 0x0001487C
		public int GetCurrentStage()
		{
			return 0;
		}

		// Token: 0x060043E5 RID: 17381 RVA: 0x0001667F File Offset: 0x0001487F
		public void SetCurrentStage(int stage)
		{
		}

		// Token: 0x060043E6 RID: 17382 RVA: 0x00016681 File Offset: 0x00014881
		public int GetCurrentStageSeedIndex()
		{
			return 0;
		}

		// Token: 0x060043E7 RID: 17383 RVA: 0x00016684 File Offset: 0x00014884
		public void SetCurrentStageSeedIndex(int seedIndex)
		{
		}

		// Token: 0x060043E8 RID: 17384 RVA: 0x00016686 File Offset: 0x00014886
		public List<int> GetCurrentStageHitCells()
		{
			return null;
		}

		// Token: 0x060043E9 RID: 17385 RVA: 0x00016689 File Offset: 0x00014889
		public void AddCurrentStageHitCell(int cellId)
		{
		}

		// Token: 0x060043EA RID: 17386 RVA: 0x0001668B File Offset: 0x0001488B
		public void ResetCurrentStageHitCells()
		{
		}

		// Token: 0x060043EB RID: 17387 RVA: 0x0001668D File Offset: 0x0001488D
		public int GetCurrentStageBoosterHitPercentage()
		{
			return 0;
		}

		// Token: 0x060043EC RID: 17388 RVA: 0x00016690 File Offset: 0x00014890
		public void SetCurrentStageBoosterHitPercentage(int percentage)
		{
		}

		// Token: 0x060043ED RID: 17389 RVA: 0x00016692 File Offset: 0x00014892
		public void ResetCurrentStageBoosterHitPercentage()
		{
		}

		// Token: 0x060043EE RID: 17390 RVA: 0x00016694 File Offset: 0x00014894
		public List<int> GetClaimedStages()
		{
			return null;
		}

		// Token: 0x060043EF RID: 17391 RVA: 0x00016697 File Offset: 0x00014897
		public void AddClaimedStage(int stageIndex)
		{
		}

		// Token: 0x060043F0 RID: 17392 RVA: 0x00016699 File Offset: 0x00014899
		public void ResetClaimedStages()
		{
		}

		// Token: 0x060043F1 RID: 17393 RVA: 0x0001669B File Offset: 0x0001489B
		public int GetCurrentStageUsedTridentCount()
		{
			return 0;
		}

		// Token: 0x060043F2 RID: 17394 RVA: 0x0001669E File Offset: 0x0001489E
		public void IncreaseCurrentStageUsedTridentCount(int count)
		{
		}

		// Token: 0x060043F3 RID: 17395 RVA: 0x000166A0 File Offset: 0x000148A0
		public void ResetCurrentStageUsedTridentCount()
		{
		}

		// Token: 0x040026D1 RID: 9937
		private MiniGameModel _model;

		// Token: 0x040026D2 RID: 9938
		private ISaveLoad<MiniGameModel> _saveLoad;

		// Token: 0x040026D3 RID: 9939
		private bool _isMarkedForLateUpdate;

		// Token: 0x040026D4 RID: 9940
		private bool _isDataChangedSinceLastSave;
	}
}
