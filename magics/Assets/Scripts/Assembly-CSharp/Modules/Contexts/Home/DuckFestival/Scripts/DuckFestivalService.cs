using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Contexts.Home.DuckFestival.Scripts.UI;
using Modules.Contexts.Home.DuckFestival.Scripts.UI.Leaderboard;
using Modules.Contexts.Home.DuckFestival.Scripts.UI.Rewards;
using Modules.Contexts.Home.MagicLab.Scripts;
using Modules.Contexts.Home.MagicStreakTournament.Scripts;
using Modules.Contexts.Home.UI.Common.Scripts.LobbyEventController;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.DuckFestival.Scripts
{
	// Token: 0x02000A1F RID: 2591
	public class DuckFestivalService : IRestartableService, IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable, ILobbyShownService
	{
		// Token: 0x0600578A RID: 22410 RVA: 0x0001CAB3 File Offset: 0x0001ACB3
		public DuckFestivalService(DuckFestivalStateService stateService, DuckFestivalDataService dataService, DuckFestivalRemoteService remoteService, CustomUpdater customUpdater, IPlayerService playerService, ProfileSpriteCacheService cacheService, InventoryService inventoryService, LobbyEventsService lobbyEventsService, MagicLabService magicLabService)
		{
		}

		// Token: 0x0600578B RID: 22411 RVA: 0x0001CABB File Offset: 0x0001ACBB
		public void Initialize()
		{
		}

		// Token: 0x0600578C RID: 22412 RVA: 0x0001CABD File Offset: 0x0001ACBD
		public void InitializeData()
		{
		}

		// Token: 0x0600578D RID: 22413 RVA: 0x0001CABF File Offset: 0x0001ACBF
		public void IntervalUpdate()
		{
		}

		// Token: 0x0600578E RID: 22414 RVA: 0x0001CAC1 File Offset: 0x0001ACC1
		public void TryIncreaseScore(LevelDifficultyType levelDifficultyType)
		{
		}

		// Token: 0x0600578F RID: 22415 RVA: 0x0001CAC3 File Offset: 0x0001ACC3
		private void TryFetchCurrentEvent()
		{
		}

		// Token: 0x06005790 RID: 22416 RVA: 0x0001CAC5 File Offset: 0x0001ACC5
		private Task TryFetchCurrentEventAsync()
		{
			return null;
		}

		// Token: 0x06005791 RID: 22417 RVA: 0x0001CAC8 File Offset: 0x0001ACC8
		private void TryUpdateEventDataFromResponse(ApiResponse<DuckFestivalResponse> apiResponse, bool isJoinResponse = false, bool isPreJoinResponse = false)
		{
		}

		// Token: 0x06005792 RID: 22418 RVA: 0x0001CACA File Offset: 0x0001ACCA
		private void UpdateEventData(DuckFestivalResponse responseData)
		{
		}

		// Token: 0x06005793 RID: 22419 RVA: 0x0001CACC File Offset: 0x0001ACCC
		public int GetRemainingSeconds()
		{
			return 0;
		}

		// Token: 0x06005794 RID: 22420 RVA: 0x0002A4A4 File Offset: 0x000286A4
		public DuckFestivalPopupStateType GetPopUpType()
		{
			return DuckFestivalPopupStateType.Disable;
		}

		// Token: 0x06005795 RID: 22421 RVA: 0x0001CACF File Offset: 0x0001ACCF
		public bool ShouldShowForcePopUp()
		{
			return false;
		}

		// Token: 0x06005796 RID: 22422 RVA: 0x0001CAD2 File Offset: 0x0001ACD2
		public void Dispose()
		{
		}

		// Token: 0x06005797 RID: 22423 RVA: 0x0001CAD4 File Offset: 0x0001ACD4
		public bool ShouldShowLobbyIcon()
		{
			return false;
		}

		// Token: 0x06005798 RID: 22424 RVA: 0x0002A4BC File Offset: 0x000286BC
		public DateTime GetShownEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x06005799 RID: 22425 RVA: 0x0001CAD7 File Offset: 0x0001ACD7
		public int GetTargetPreJoinScore()
		{
			return 0;
		}

		// Token: 0x0600579A RID: 22426 RVA: 0x0001CADA File Offset: 0x0001ACDA
		public bool ShouldShowForceInfo()
		{
			return false;
		}

		// Token: 0x0600579B RID: 22427 RVA: 0x0001CADD File Offset: 0x0001ACDD
		public void MarkInfoShown()
		{
		}

		// Token: 0x0600579C RID: 22428 RVA: 0x0001CADF File Offset: 0x0001ACDF
		public void OnPreJoinPopUpShow()
		{
		}

		// Token: 0x0600579D RID: 22429 RVA: 0x0001CAE1 File Offset: 0x0001ACE1
		public List<DuckFestivalProgressViewModel> GetUnseenProgressViewModels(bool forLobby)
		{
			return null;
		}

		// Token: 0x0600579E RID: 22430 RVA: 0x0001CAE4 File Offset: 0x0001ACE4
		public List<DuckFestivalLeaderboardViewModel> GetLeaderboardPlayerViewModels()
		{
			return null;
		}

		// Token: 0x0600579F RID: 22431 RVA: 0x0001CAE7 File Offset: 0x0001ACE7
		private RewardModel GetRewardOfRank(int playerRank)
		{
			return null;
		}

		// Token: 0x060057A0 RID: 22432 RVA: 0x0001CAEA File Offset: 0x0001ACEA
		public int GetMyPlayerRank()
		{
			return 0;
		}

		// Token: 0x060057A1 RID: 22433 RVA: 0x0001CAED File Offset: 0x0001ACED
		public bool ShouldShowCollectibleEarnAnimationOnLobbyReturn()
		{
			return false;
		}

		// Token: 0x060057A2 RID: 22434 RVA: 0x0001CAF0 File Offset: 0x0001ACF0
		private bool IsLobbyButtonProgressIncreased()
		{
			return false;
		}

		// Token: 0x060057A3 RID: 22435 RVA: 0x0001CAF3 File Offset: 0x0001ACF3
		public void TrySetLastSeenLobbyButtonProgress()
		{
		}

		// Token: 0x060057A4 RID: 22436 RVA: 0x0001CAF5 File Offset: 0x0001ACF5
		public int GetTotalProgressToAddForLobby()
		{
			return 0;
		}

		// Token: 0x060057A5 RID: 22437 RVA: 0x0001CAF8 File Offset: 0x0001ACF8
		public List<RewardModel> GetGaeRewardsToGive()
		{
			return null;
		}

		// Token: 0x060057A6 RID: 22438 RVA: 0x0001CAFB File Offset: 0x0001ACFB
		public int GetUnclaimCount()
		{
			return 0;
		}

		// Token: 0x060057A7 RID: 22439 RVA: 0x0001CAFE File Offset: 0x0001ACFE
		public int GetCurrentProgressbarRewardIndex()
		{
			return 0;
		}

		// Token: 0x060057A8 RID: 22440 RVA: 0x0001CB01 File Offset: 0x0001AD01
		public List<DuckFestivalProgressbarRewardElementViewModel> GetProgressbarAllRewards()
		{
			return null;
		}

		// Token: 0x060057A9 RID: 22441 RVA: 0x0001CB04 File Offset: 0x0001AD04
		public DuckFestivalProgressViewModel GetPreJoinProgressModel()
		{
			return null;
		}

		// Token: 0x060057AA RID: 22442 RVA: 0x0001CB07 File Offset: 0x0001AD07
		public DuckFestivalProgressViewModel GetLastSeenProgressViewModel(bool forLobby)
		{
			return null;
		}

		// Token: 0x060057AB RID: 22443 RVA: 0x0001CB0A File Offset: 0x0001AD0A
		public bool TryGetLeaderboardRewards(out RewardModel rewardModel)
		{
			rewardModel = null;
			return false;
		}

		// Token: 0x060057AC RID: 22444 RVA: 0x0001CB10 File Offset: 0x0001AD10
		public bool IsClaimed()
		{
			return false;
		}

		// Token: 0x060057AD RID: 22445 RVA: 0x0001CB13 File Offset: 0x0001AD13
		public Task<bool> SendClaimRequestAsync()
		{
			return null;
		}

		// Token: 0x060057AE RID: 22446 RVA: 0x0001CB16 File Offset: 0x0001AD16
		public bool CanClaim()
		{
			return false;
		}

		// Token: 0x060057AF RID: 22447 RVA: 0x0001CB19 File Offset: 0x0001AD19
		public bool TryGetMyPlayerRank(out int rank)
		{
			rank = 0;
			return false;
		}

		// Token: 0x060057B0 RID: 22448 RVA: 0x0001CB23 File Offset: 0x0001AD23
		public int GetMyPlayerLastSeenRank()
		{
			return 0;
		}

		// Token: 0x060057B1 RID: 22449 RVA: 0x0001CB26 File Offset: 0x0001AD26
		public int GetMyPlayerLastSeenLeaderboardProgress()
		{
			return 0;
		}

		// Token: 0x060057B2 RID: 22450 RVA: 0x0001CB29 File Offset: 0x0001AD29
		public int GetProgress()
		{
			return 0;
		}

		// Token: 0x060057B3 RID: 22451 RVA: 0x0001CB2C File Offset: 0x0001AD2C
		public void SetMyPlayerLastSeenRank(int currentRank)
		{
		}

		// Token: 0x060057B4 RID: 22452 RVA: 0x0001CB2E File Offset: 0x0001AD2E
		public void MarkProgressSeen()
		{
		}

		// Token: 0x060057B5 RID: 22453 RVA: 0x0001CB30 File Offset: 0x0001AD30
		public void SetMyPlayerLastSeenLeaderboardProgress(int progress)
		{
		}

		// Token: 0x060057B6 RID: 22454 RVA: 0x0001CB32 File Offset: 0x0001AD32
		public int GetTotalUserCount()
		{
			return 0;
		}

		// Token: 0x060057B7 RID: 22455 RVA: 0x0001CB35 File Offset: 0x0001AD35
		public int GetTournamentStartTime()
		{
			return 0;
		}

		// Token: 0x060057B8 RID: 22456 RVA: 0x0001CB38 File Offset: 0x0001AD38
		public int GetRealUserCount()
		{
			return 0;
		}

		// Token: 0x060057B9 RID: 22457 RVA: 0x0001CB3B File Offset: 0x0001AD3B
		public int GetBotUserCount()
		{
			return 0;
		}

		// Token: 0x060057BA RID: 22458 RVA: 0x0001CB3E File Offset: 0x0001AD3E
		public string GetTournamentId()
		{
			return null;
		}

		// Token: 0x060057BB RID: 22459 RVA: 0x0001CB41 File Offset: 0x0001AD41
		public int GetRewardStage()
		{
			return 0;
		}

		// Token: 0x060057BC RID: 22460 RVA: 0x0001CB44 File Offset: 0x0001AD44
		public int GetLeaderScore()
		{
			return 0;
		}

		// Token: 0x060057BD RID: 22461 RVA: 0x0001CB47 File Offset: 0x0001AD47
		public long GetAvgProgress()
		{
			return 0L;
		}

		// Token: 0x060057BE RID: 22462 RVA: 0x0001CB4B File Offset: 0x0001AD4B
		public int GetElo()
		{
			return 0;
		}

		// Token: 0x060057BF RID: 22463 RVA: 0x0001CB4E File Offset: 0x0001AD4E
		public void FinishEvent(DuckFestivalFinishEventParameters parameterCache)
		{
		}

		// Token: 0x060057C0 RID: 22464 RVA: 0x0001CB50 File Offset: 0x0001AD50
		public bool ShouldShowLobbyRewardText()
		{
			return false;
		}

		// Token: 0x060057C1 RID: 22465 RVA: 0x0001CB53 File Offset: 0x0001AD53
		public string GetLeaderboardId()
		{
			return null;
		}

		// Token: 0x060057C2 RID: 22466 RVA: 0x0001CB56 File Offset: 0x0001AD56
		public int GetPreviousElo()
		{
			return 0;
		}

		// Token: 0x060057C3 RID: 22467 RVA: 0x0001CB59 File Offset: 0x0001AD59
		private void RequestProfileImages()
		{
		}

		// Token: 0x060057C4 RID: 22468 RVA: 0x0001CB5B File Offset: 0x0001AD5B
		public bool IsLobbyShown()
		{
			return false;
		}

		// Token: 0x060057C5 RID: 22469 RVA: 0x0001CB5E File Offset: 0x0001AD5E
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x060057C6 RID: 22470 RVA: 0x0001CB61 File Offset: 0x0001AD61
		public bool HasVisibleMultiplier()
		{
			return false;
		}

		// Token: 0x060057C7 RID: 22471 RVA: 0x0001CB64 File Offset: 0x0001AD64
		public int GetRemainingMultiplierSeconds()
		{
			return 0;
		}

		// Token: 0x060057C8 RID: 22472 RVA: 0x0001CB67 File Offset: 0x0001AD67
		public void CacheMultiplierValues()
		{
		}

		// Token: 0x060057C9 RID: 22473 RVA: 0x0001CB69 File Offset: 0x0001AD69
		public bool HasUncollectedDucks()
		{
			return false;
		}

		// Token: 0x060057CA RID: 22474 RVA: 0x0001CB6C File Offset: 0x0001AD6C
		public void OnDuckCollects()
		{
		}

		// Token: 0x060057CB RID: 22475 RVA: 0x0002A4D4 File Offset: 0x000286D4
		public DateTimeOffset GetEventEndDate()
		{
			return default(DateTimeOffset);
		}

		// Token: 0x0400321A RID: 12826
		private readonly DuckFestivalDataService _dataService;

		// Token: 0x0400321B RID: 12827
		private readonly DuckFestivalStateService _stateService;

		// Token: 0x0400321C RID: 12828
		private readonly DuckFestivalRemoteService _remoteService;

		// Token: 0x0400321D RID: 12829
		private readonly CustomUpdater _customUpdater;

		// Token: 0x0400321E RID: 12830
		private readonly IPlayerService _playerService;

		// Token: 0x0400321F RID: 12831
		private readonly ProfileSpriteCacheService _cacheService;

		// Token: 0x04003220 RID: 12832
		private readonly InventoryService _inventoryService;

		// Token: 0x04003221 RID: 12833
		private readonly LobbyEventsService _lobbyEventsService;

		// Token: 0x04003222 RID: 12834
		private readonly MagicLabService _magicLabService;

		// Token: 0x04003223 RID: 12835
		private const int NotActiveStatusCode = 425;

		// Token: 0x04003224 RID: 12836
		private const int MinimumClaimCountForForcePopUp = 4;

		// Token: 0x04003225 RID: 12837
		private Dictionary<LevelDifficultyType, int> _scoreByLevelDifficultyMap;

		// Token: 0x04003226 RID: 12838
		private SecondTimer _secondTimer;

		// Token: 0x04003227 RID: 12839
		private bool _hasMultiplier;

		// Token: 0x04003228 RID: 12840
		private bool _hasUncollectedDucks;
	}
}
