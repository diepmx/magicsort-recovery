using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Contexts.Home.Collection.Scripts;
using Modules.Contexts.Home.MagicLab.Scripts;
using Modules.Contexts.Home.MiniGame.Scripts.Board;
using Modules.Contexts.Home.MiniGame.Scripts.UI;
using Modules.Contexts.Home.UI.Common.Scripts.LobbyEventController;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MiniGame.Scripts
{
	// Token: 0x02000840 RID: 2112
	public class MiniGameService : IRestartableService, IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable, ILobbyShownService
	{
		// Token: 0x06004404 RID: 17412 RVA: 0x00016716 File Offset: 0x00014916
		public MiniGameService(MiniGameDataService dataService, MiniGameRemoteService remoteService, MiniGameStateService stateService, RemoteConfigs remoteConfigs, CustomUpdater customUpdater, RewardService rewardService, CollectionService collectionService, IPlayerService playerService, MagicLabService magicLabService)
		{
		}

		// Token: 0x06004405 RID: 17413 RVA: 0x0001671E File Offset: 0x0001491E
		public void Initialize()
		{
		}

		// Token: 0x06004406 RID: 17414 RVA: 0x00016720 File Offset: 0x00014920
		public void InitializeData()
		{
		}

		// Token: 0x06004407 RID: 17415 RVA: 0x00016722 File Offset: 0x00014922
		public void IntervalUpdate()
		{
		}

		// Token: 0x06004408 RID: 17416 RVA: 0x00016724 File Offset: 0x00014924
		public void Dispose()
		{
		}

		// Token: 0x06004409 RID: 17417 RVA: 0x00016726 File Offset: 0x00014926
		public void TryFetchCurrentEvent()
		{
		}

		// Token: 0x0600440A RID: 17418 RVA: 0x00016728 File Offset: 0x00014928
		private Task FetchCurrentEvent()
		{
			return null;
		}

		// Token: 0x0600440B RID: 17419 RVA: 0x0001672B File Offset: 0x0001492B
		private void TryStartNewEvent(MiniGameEventInfoResponse response)
		{
		}

		// Token: 0x0600440C RID: 17420 RVA: 0x0001672D File Offset: 0x0001492D
		private void TryClaimEventAutomatically()
		{
		}

		// Token: 0x0600440D RID: 17421 RVA: 0x0001672F File Offset: 0x0001492F
		private void OnEventStateChanged()
		{
		}

		// Token: 0x0600440E RID: 17422 RVA: 0x00016731 File Offset: 0x00014931
		private MiniGameConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x0600440F RID: 17423 RVA: 0x00016734 File Offset: 0x00014934
		public MiniGameCacheModel GetCacheEventInfo()
		{
			return null;
		}

		// Token: 0x06004410 RID: 17424 RVA: 0x00016737 File Offset: 0x00014937
		public long GetRemainingSeconds()
		{
			return 0L;
		}

		// Token: 0x06004411 RID: 17425 RVA: 0x00029DCC File Offset: 0x00027FCC
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x06004412 RID: 17426 RVA: 0x0001673B File Offset: 0x0001493B
		public long GetStartTimeAsUnix()
		{
			return 0L;
		}

		// Token: 0x06004413 RID: 17427 RVA: 0x00029DE4 File Offset: 0x00027FE4
		private DateTime ConvertToUtc(long time)
		{
			return default(DateTime);
		}

		// Token: 0x06004414 RID: 17428 RVA: 0x0001673F File Offset: 0x0001493F
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x06004415 RID: 17429 RVA: 0x00016742 File Offset: 0x00014942
		public string GetEventId()
		{
			return null;
		}

		// Token: 0x06004416 RID: 17430 RVA: 0x00016745 File Offset: 0x00014945
		public bool IsEventActive()
		{
			return false;
		}

		// Token: 0x06004417 RID: 17431 RVA: 0x00016748 File Offset: 0x00014948
		public bool IsEligible()
		{
			return false;
		}

		// Token: 0x06004418 RID: 17432 RVA: 0x0001674B File Offset: 0x0001494B
		public bool IsEventIntroducedEverInLifeTime()
		{
			return false;
		}

		// Token: 0x06004419 RID: 17433 RVA: 0x0001674E File Offset: 0x0001494E
		public void MarkEventIntroducedEverInLifeTime()
		{
		}

		// Token: 0x0600441A RID: 17434 RVA: 0x00016750 File Offset: 0x00014950
		public void ResetEventIntroducedEverInLifeTime()
		{
		}

		// Token: 0x0600441B RID: 17435 RVA: 0x00016752 File Offset: 0x00014952
		public void ClaimEvent()
		{
		}

		// Token: 0x0600441C RID: 17436 RVA: 0x00016754 File Offset: 0x00014954
		public bool IsLobbyIconVisible()
		{
			return false;
		}

		// Token: 0x0600441D RID: 17437 RVA: 0x00016757 File Offset: 0x00014957
		public bool IsLobbyIconAlertVisible()
		{
			return false;
		}

		// Token: 0x0600441E RID: 17438 RVA: 0x0001675A File Offset: 0x0001495A
		public bool ShouldShowCollectibleEarnAnimationOnLobbyReturn()
		{
			return false;
		}

		// Token: 0x0600441F RID: 17439 RVA: 0x0001675D File Offset: 0x0001495D
		public bool ShouldShowForceOpenPopUp()
		{
			return false;
		}

		// Token: 0x06004420 RID: 17440 RVA: 0x00016760 File Offset: 0x00014960
		public bool ShouldShowTutorial()
		{
			return false;
		}

		// Token: 0x06004421 RID: 17441 RVA: 0x00016763 File Offset: 0x00014963
		public bool IsTimeUp()
		{
			return false;
		}

		// Token: 0x06004422 RID: 17442 RVA: 0x00016766 File Offset: 0x00014966
		public bool ShouldShowFinishedAreYouSurePopUp()
		{
			return false;
		}

		// Token: 0x06004423 RID: 17443 RVA: 0x00016769 File Offset: 0x00014969
		private bool ShouldClaimEventAutomatically()
		{
			return false;
		}

		// Token: 0x06004424 RID: 17444 RVA: 0x0001676C File Offset: 0x0001496C
		public bool ShouldClaimEvent()
		{
			return false;
		}

		// Token: 0x06004425 RID: 17445 RVA: 0x0001676F File Offset: 0x0001496F
		private List<RewardModel> GetStageRewards()
		{
			return null;
		}

		// Token: 0x06004426 RID: 17446 RVA: 0x00016772 File Offset: 0x00014972
		private RewardModel GetStageReward(int stageIndex)
		{
			return null;
		}

		// Token: 0x06004427 RID: 17447 RVA: 0x00016775 File Offset: 0x00014975
		public int GetTridentCount()
		{
			return 0;
		}

		// Token: 0x06004428 RID: 17448 RVA: 0x00016778 File Offset: 0x00014978
		public void AddTrident(int amount)
		{
		}

		// Token: 0x06004429 RID: 17449 RVA: 0x0001677A File Offset: 0x0001497A
		public void SpendTrident()
		{
		}

		// Token: 0x0600442A RID: 17450 RVA: 0x0001677C File Offset: 0x0001497C
		public void TryIncreaseTridentCount(LevelDifficultyType difficulty, bool isFirstTry)
		{
		}

		// Token: 0x0600442B RID: 17451 RVA: 0x0001677E File Offset: 0x0001497E
		private int GetTridentIncreaseCountByLevelDifficulty(LevelDifficultyType difficulty, bool isFirstTry)
		{
			return 0;
		}

		// Token: 0x0600442C RID: 17452 RVA: 0x00016781 File Offset: 0x00014981
		public int GetLastTridentIncreaseCount()
		{
			return 0;
		}

		// Token: 0x0600442D RID: 17453 RVA: 0x00016784 File Offset: 0x00014984
		private void SetLastTridentIncreaseCount(int count)
		{
		}

		// Token: 0x0600442E RID: 17454 RVA: 0x00016786 File Offset: 0x00014986
		public void TrySetLastSeenLobbyButtonProgress()
		{
		}

		// Token: 0x0600442F RID: 17455 RVA: 0x00016788 File Offset: 0x00014988
		public int GetCurrentStage()
		{
			return 0;
		}

		// Token: 0x06004430 RID: 17456 RVA: 0x0001678B File Offset: 0x0001498B
		public void SetCurrentStage(int stage)
		{
		}

		// Token: 0x06004431 RID: 17457 RVA: 0x0001678D File Offset: 0x0001498D
		public void CompleteCurrentStage()
		{
		}

		// Token: 0x06004432 RID: 17458 RVA: 0x0001678F File Offset: 0x0001498F
		private void IncreaseCurrentStage()
		{
		}

		// Token: 0x06004433 RID: 17459 RVA: 0x00016791 File Offset: 0x00014991
		public int GetTotalStageCount()
		{
			return 0;
		}

		// Token: 0x06004434 RID: 17460 RVA: 0x00016794 File Offset: 0x00014994
		public bool AllStagesCompleted()
		{
			return false;
		}

		// Token: 0x06004435 RID: 17461 RVA: 0x00016797 File Offset: 0x00014997
		public int GetCurrentStageSeedIndex()
		{
			return 0;
		}

		// Token: 0x06004436 RID: 17462 RVA: 0x0001679A File Offset: 0x0001499A
		public void SetCurrentStageSeedIndex(int seedIndex)
		{
		}

		// Token: 0x06004437 RID: 17463 RVA: 0x0001679C File Offset: 0x0001499C
		public List<int> GetCurrentStageHitCells()
		{
			return null;
		}

		// Token: 0x06004438 RID: 17464 RVA: 0x0001679F File Offset: 0x0001499F
		public void AddCurrentStageHitCell(int cellId)
		{
		}

		// Token: 0x06004439 RID: 17465 RVA: 0x000167A1 File Offset: 0x000149A1
		public int GetCurrentStageBoosterHitPercentage()
		{
			return 0;
		}

		// Token: 0x0600443A RID: 17466 RVA: 0x000167A4 File Offset: 0x000149A4
		public void IncreaseCurrentStageBoosterHitPercentage()
		{
		}

		// Token: 0x0600443B RID: 17467 RVA: 0x000167A6 File Offset: 0x000149A6
		public void MarkAsCurrentStageDynamicBoosterActivated()
		{
		}

		// Token: 0x0600443C RID: 17468 RVA: 0x000167A8 File Offset: 0x000149A8
		public bool IsCurrentStageDynamicBoosterActivated()
		{
			return false;
		}

		// Token: 0x0600443D RID: 17469 RVA: 0x000167AB File Offset: 0x000149AB
		private void ClaimStage(int stageIndex)
		{
		}

		// Token: 0x0600443E RID: 17470 RVA: 0x000167AD File Offset: 0x000149AD
		private bool IsStageRewardClaimed(int stageIndex)
		{
			return false;
		}

		// Token: 0x0600443F RID: 17471 RVA: 0x000167B0 File Offset: 0x000149B0
		private bool AllStageRewardsClaimed()
		{
			return false;
		}

		// Token: 0x06004440 RID: 17472 RVA: 0x000167B3 File Offset: 0x000149B3
		private List<int> GetClaimedStages()
		{
			return null;
		}

		// Token: 0x06004441 RID: 17473 RVA: 0x000167B6 File Offset: 0x000149B6
		public void AddClaimedStage(int stageIndex)
		{
		}

		// Token: 0x06004442 RID: 17474 RVA: 0x000167B8 File Offset: 0x000149B8
		public void ResetClaimedStages()
		{
		}

		// Token: 0x06004443 RID: 17475 RVA: 0x000167BA File Offset: 0x000149BA
		private void GiveStageRewards(int stageIndex)
		{
		}

		// Token: 0x06004444 RID: 17476 RVA: 0x000167BC File Offset: 0x000149BC
		public bool HasBulkRewardInQueue()
		{
			return false;
		}

		// Token: 0x06004445 RID: 17477 RVA: 0x000167BF File Offset: 0x000149BF
		public Task GiveBulkRewardInQueue()
		{
			return null;
		}

		// Token: 0x06004446 RID: 17478 RVA: 0x000167C2 File Offset: 0x000149C2
		private int GetCurrentStageTotalCellCount()
		{
			return 0;
		}

		// Token: 0x06004447 RID: 17479 RVA: 0x000167C5 File Offset: 0x000149C5
		public MiniGameViewModel GetViewModel()
		{
			return null;
		}

		// Token: 0x06004448 RID: 17480 RVA: 0x000167C8 File Offset: 0x000149C8
		public bool IsLobbyShown()
		{
			return false;
		}

		// Token: 0x06004449 RID: 17481 RVA: 0x000167CB File Offset: 0x000149CB
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x040026DE RID: 9950
		private MiniGameDataService _dataService;

		// Token: 0x040026DF RID: 9951
		private MiniGameStateService _stateService;

		// Token: 0x040026E0 RID: 9952
		private MiniGameRemoteService _remoteService;

		// Token: 0x040026E1 RID: 9953
		private RewardService _rewardService;

		// Token: 0x040026E2 RID: 9954
		private CollectionService _collectionService;

		// Token: 0x040026E3 RID: 9955
		private IPlayerService _playerService;

		// Token: 0x040026E4 RID: 9956
		private RemoteConfigs _remoteConfigs;

		// Token: 0x040026E5 RID: 9957
		private CustomUpdater _customUpdater;

		// Token: 0x040026E6 RID: 9958
		private MiniGameLevelsConfig _levelsConfig;

		// Token: 0x040026E7 RID: 9959
		private MiniGameViewModel _viewModel;

		// Token: 0x040026E8 RID: 9960
		private readonly MagicLabService _magicLabService;
	}
}
