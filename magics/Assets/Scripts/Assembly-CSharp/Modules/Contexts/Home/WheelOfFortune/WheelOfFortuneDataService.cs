using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.Home.WheelOfFortune.Scripts.UI;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.WheelOfFortune
{
	// Token: 0x0200049D RID: 1181
	public class WheelOfFortuneDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x060020D8 RID: 8408 RVA: 0x0000B391 File Offset: 0x00009591
		public WheelOfFortuneDataService(ISaveLoad<WheelOfFortuneDataModel> saveLoad)
		{
		}

		// Token: 0x060020D9 RID: 8409 RVA: 0x0000B399 File Offset: 0x00009599
		public void Initialize()
		{
		}

		// Token: 0x060020DA RID: 8410 RVA: 0x0000B39B File Offset: 0x0000959B
		public void Dispose()
		{
		}

		// Token: 0x060020DB RID: 8411 RVA: 0x00028FD4 File Offset: 0x000271D4
		public WheelOfFortuneRewardType? GetRewardTypeByIndex(int index, bool isLastStage)
		{
			return null;
		}

		// Token: 0x060020DC RID: 8412 RVA: 0x0000B39D File Offset: 0x0000959D
		public void LateUpdate()
		{
		}

		// Token: 0x060020DD RID: 8413 RVA: 0x0000B39F File Offset: 0x0000959F
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x060020DE RID: 8414 RVA: 0x0000B3A2 File Offset: 0x000095A2
		public void DataSynced()
		{
		}

		// Token: 0x060020DF RID: 8415 RVA: 0x0000B3A4 File Offset: 0x000095A4
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x060020E0 RID: 8416 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x060020E1 RID: 8417 RVA: 0x0000B3AA File Offset: 0x000095AA
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x060020E2 RID: 8418 RVA: 0x0000B3AC File Offset: 0x000095AC
		public void DeleteData()
		{
		}

		// Token: 0x060020E3 RID: 8419 RVA: 0x0000B3AE File Offset: 0x000095AE
		public void StartNewEvent(WheelOfFortuneInfoResponse wheelOfFortuneInfoResponse)
		{
		}

		// Token: 0x060020E4 RID: 8420 RVA: 0x0000B3B0 File Offset: 0x000095B0
		private List<RewardModel> ReorderRewardsForWheel(List<RewardModel> backendRewards, bool isLastStage)
		{
			return null;
		}

		// Token: 0x060020E5 RID: 8421 RVA: 0x0000B3B3 File Offset: 0x000095B3
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x060020E6 RID: 8422 RVA: 0x0000B3B6 File Offset: 0x000095B6
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x060020E7 RID: 8423 RVA: 0x0000B3B8 File Offset: 0x000095B8
		public void IncreaseProgress()
		{
		}

		// Token: 0x060020E8 RID: 8424 RVA: 0x0000B3BA File Offset: 0x000095BA
		public void SetLastSeenProgress(int progress)
		{
		}

		// Token: 0x060020E9 RID: 8425 RVA: 0x0000B3BC File Offset: 0x000095BC
		public int GetConsecutiveStrategyCheckCount()
		{
			return 0;
		}

		// Token: 0x060020EA RID: 8426 RVA: 0x0000B3BF File Offset: 0x000095BF
		public List<WheelOfFortuneStageModel> GetStages()
		{
			return null;
		}

		// Token: 0x060020EB RID: 8427 RVA: 0x0000B3C2 File Offset: 0x000095C2
		public bool SpinAlertSeenOnLobbyButton()
		{
			return false;
		}

		// Token: 0x060020EC RID: 8428 RVA: 0x0000B3C5 File Offset: 0x000095C5
		public int LastSeenLobbyButtonProgress()
		{
			return 0;
		}

		// Token: 0x060020ED RID: 8429 RVA: 0x00028FEC File Offset: 0x000271EC
		private WheelOfFortuneUserType GetUserTypeFromAdConfig()
		{
			return (WheelOfFortuneUserType)0;
		}

		// Token: 0x060020EE RID: 8430 RVA: 0x0000B3C8 File Offset: 0x000095C8
		public void SetSpinAlertSeenOnLobbyButton()
		{
		}

		// Token: 0x060020EF RID: 8431 RVA: 0x0000B3CA File Offset: 0x000095CA
		public void ResetSpinAlertSeenOnLobbyButton()
		{
		}

		// Token: 0x060020F0 RID: 8432 RVA: 0x0000B3CC File Offset: 0x000095CC
		public void SetLastSeenLobbyButtonProgress(int currentProgress)
		{
		}

		// Token: 0x060020F1 RID: 8433 RVA: 0x0000B3CE File Offset: 0x000095CE
		private void SetStageAsClaimed(int stage)
		{
		}

		// Token: 0x060020F2 RID: 8434 RVA: 0x0000B3D0 File Offset: 0x000095D0
		private void SetStageSpinResultIndex(int spinIndex)
		{
		}

		// Token: 0x060020F3 RID: 8435 RVA: 0x0000B3D2 File Offset: 0x000095D2
		private void SetStageSpinStrategy(WheelOfFortuneSpinStrategy strategy)
		{
		}

		// Token: 0x060020F4 RID: 8436 RVA: 0x0000B3D4 File Offset: 0x000095D4
		public bool IsStageClaimed(int stage)
		{
			return false;
		}

		// Token: 0x060020F5 RID: 8437 RVA: 0x0000B3D7 File Offset: 0x000095D7
		public int GetStageSpinResultIndex(int stage)
		{
			return 0;
		}

		// Token: 0x060020F6 RID: 8438 RVA: 0x00029004 File Offset: 0x00027204
		public WheelOfFortuneSpinStrategy GetClaimedSpinStrategy(int stage)
		{
			return WheelOfFortuneSpinStrategy.Fallback;
		}

		// Token: 0x060020F7 RID: 8439 RVA: 0x0000B3DA File Offset: 0x000095DA
		public List<WheelOfFortuneSpinStrategy> GetClaimedSpinStrategies()
		{
			return null;
		}

		// Token: 0x060020F8 RID: 8440 RVA: 0x0000B3DD File Offset: 0x000095DD
		public List<int> GetClaimedStages()
		{
			return null;
		}

		// Token: 0x060020F9 RID: 8441 RVA: 0x0000B3E0 File Offset: 0x000095E0
		public WheelOfFortuneCacheModel GetCachedModel()
		{
			return null;
		}

		// Token: 0x060020FA RID: 8442 RVA: 0x0000B3E3 File Offset: 0x000095E3
		public bool IsClaimed()
		{
			return false;
		}

		// Token: 0x060020FB RID: 8443 RVA: 0x0002901C File Offset: 0x0002721C
		public WheelOfFortuneUserType GetUserTypeFromCache()
		{
			return (WheelOfFortuneUserType)0;
		}

		// Token: 0x060020FC RID: 8444 RVA: 0x0000B3E6 File Offset: 0x000095E6
		public bool IsEventIntroducedEverInLifeTime()
		{
			return false;
		}

		// Token: 0x060020FD RID: 8445 RVA: 0x0000B3E9 File Offset: 0x000095E9
		public void MarkEventIntroducedEverInLifeTime()
		{
		}

		// Token: 0x060020FE RID: 8446 RVA: 0x0000B3EB File Offset: 0x000095EB
		public WheelOfFortuneCacheModel GetCachedEventInfo()
		{
			return null;
		}

		// Token: 0x060020FF RID: 8447 RVA: 0x0000B3EE File Offset: 0x000095EE
		public int GetLastSeenProgress()
		{
			return 0;
		}

		// Token: 0x06002100 RID: 8448 RVA: 0x0000B3F1 File Offset: 0x000095F1
		public int GetCurrentProgress()
		{
			return 0;
		}

		// Token: 0x06002101 RID: 8449 RVA: 0x0000B3F4 File Offset: 0x000095F4
		public int GetMaxProgress()
		{
			return 0;
		}

		// Token: 0x06002102 RID: 8450 RVA: 0x0000B3F7 File Offset: 0x000095F7
		public void SyncLastSeen()
		{
		}

		// Token: 0x06002103 RID: 8451 RVA: 0x0000B3F9 File Offset: 0x000095F9
		public bool ClaimStageAndSetSpinResultIndex(int stageIndex, int spinResultIndex, WheelOfFortuneSpinStrategy strategy)
		{
			return false;
		}

		// Token: 0x06002104 RID: 8452 RVA: 0x0000B3FC File Offset: 0x000095FC
		public void ClaimEvent()
		{
		}

		// Token: 0x06002105 RID: 8453 RVA: 0x0000B3FE File Offset: 0x000095FE
		public void SetClosedByCollectionReward(bool value)
		{
		}

		// Token: 0x06002106 RID: 8454 RVA: 0x0000B400 File Offset: 0x00009600
		public bool IsClosedByCollectionReward()
		{
			return false;
		}

		// Token: 0x06002107 RID: 8455 RVA: 0x0000B403 File Offset: 0x00009603
		public bool IsLastStage(int stageIndex)
		{
			return false;
		}

		// Token: 0x06002108 RID: 8456 RVA: 0x0000B406 File Offset: 0x00009606
		public void CacheConfigType(int validConfigType)
		{
		}

		// Token: 0x06002109 RID: 8457 RVA: 0x0000B408 File Offset: 0x00009608
		public int GetCachedEventType()
		{
			return 0;
		}

		// Token: 0x04001196 RID: 4502
		private readonly ISaveLoad<WheelOfFortuneDataModel> _saveLoad;

		// Token: 0x04001197 RID: 4503
		private WheelOfFortuneDataModel _model;

		// Token: 0x04001198 RID: 4504
		private bool _isDataChangedSinceLastSave;

		// Token: 0x04001199 RID: 4505
		private bool _isMarkedForLateUpdate;

		// Token: 0x0400119A RID: 4506
		private const int ConsecutiveStrategyCheckCount = 2;

		// Token: 0x0400119B RID: 4507
		public readonly Dictionary<WheelOfFortuneRewardType, List<int>> RewardTypeToIndexesMap;
	}
}
