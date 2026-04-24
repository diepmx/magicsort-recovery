using System;
using System.Collections.Generic;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.TowerWinStreak.Scripts.UI;
using Modules.Contexts.Home.UI.Common.Scripts.LobbyEventController;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.TowerWinStreak.Scripts
{
	// Token: 0x020004F9 RID: 1273
	public class TowerWinStreakService : IRestartableService, IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable, ILobbyShownService
	{
		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06002566 RID: 9574 RVA: 0x0000CB35 File Offset: 0x0000AD35
		public TowerWinStreakStateService TowerWinStreakStateService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06002567 RID: 9575 RVA: 0x0000CB38 File Offset: 0x0000AD38
		public TowerWinStreakService(TowerWinStreakDataService towerWinStreakDataService, TowerWinStreakRemoteService towerWinStreakRemoteService, TowerWinStreakStateService towerWinStreakStateService, CustomUpdater customUpdater, RemoteConfigs remoteConfigs, RewardService rewardService, LobbyEventsService lobbyEventsService)
		{
		}

		// Token: 0x06002568 RID: 9576 RVA: 0x0000CB40 File Offset: 0x0000AD40
		public void Initialize()
		{
		}

		// Token: 0x06002569 RID: 9577 RVA: 0x0000CB42 File Offset: 0x0000AD42
		public void InitializeData()
		{
		}

		// Token: 0x0600256A RID: 9578 RVA: 0x0000CB44 File Offset: 0x0000AD44
		public void Dispose()
		{
		}

		// Token: 0x0600256B RID: 9579 RVA: 0x0000CB46 File Offset: 0x0000AD46
		public void IntervalUpdate()
		{
		}

		// Token: 0x0600256C RID: 9580 RVA: 0x0000CB48 File Offset: 0x0000AD48
		public void TryFetchCurrentEvent()
		{
		}

		// Token: 0x0600256D RID: 9581 RVA: 0x0000CB4A File Offset: 0x0000AD4A
		private void FetchCurrentEvent()
		{
		}

		// Token: 0x0600256E RID: 9582 RVA: 0x0000CB4C File Offset: 0x0000AD4C
		private void TryStartNewEvent(TowerWinStreakEventInfoResponse towerWinStreakEventInfoResponse)
		{
		}

		// Token: 0x0600256F RID: 9583 RVA: 0x0000CB4E File Offset: 0x0000AD4E
		public int GetRemainingSeconds()
		{
			return 0;
		}

		// Token: 0x06002570 RID: 9584 RVA: 0x00029184 File Offset: 0x00027384
		private DateTime ConvertToUtc(long time)
		{
			return default(DateTime);
		}

		// Token: 0x06002571 RID: 9585 RVA: 0x0002919C File Offset: 0x0002739C
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x06002572 RID: 9586 RVA: 0x0000CB51 File Offset: 0x0000AD51
		public bool IsWinStreakIncreasedSinceLastSeen()
		{
			return false;
		}

		// Token: 0x06002573 RID: 9587 RVA: 0x0000CB54 File Offset: 0x0000AD54
		public bool IsMainStepIncreasedSinceLastSeen()
		{
			return false;
		}

		// Token: 0x06002574 RID: 9588 RVA: 0x0000CB57 File Offset: 0x0000AD57
		public void TryIncreaseWinStreak()
		{
		}

		// Token: 0x06002575 RID: 9589 RVA: 0x0000CB59 File Offset: 0x0000AD59
		public bool TryResetWinStreak()
		{
			return false;
		}

		// Token: 0x06002576 RID: 9590 RVA: 0x0000CB5C File Offset: 0x0000AD5C
		public int GetCurrentWinCount()
		{
			return 0;
		}

		// Token: 0x06002577 RID: 9591 RVA: 0x0000CB5F File Offset: 0x0000AD5F
		public int GetMaxWinCount()
		{
			return 0;
		}

		// Token: 0x06002578 RID: 9592 RVA: 0x0000CB62 File Offset: 0x0000AD62
		public int GetMaxWinCountRecord()
		{
			return 0;
		}

		// Token: 0x06002579 RID: 9593 RVA: 0x0000CB65 File Offset: 0x0000AD65
		public int GetLastSeenWinCount()
		{
			return 0;
		}

		// Token: 0x0600257A RID: 9594 RVA: 0x0000CB68 File Offset: 0x0000AD68
		public List<TowerWinStreakStepViewModel> GetLastSeenViewModels()
		{
			return null;
		}

		// Token: 0x0600257B RID: 9595 RVA: 0x0000CB6B File Offset: 0x0000AD6B
		public void GiveRewardsAndCacheLastSeenWinCount()
		{
		}

		// Token: 0x0600257C RID: 9596 RVA: 0x0000CB6D File Offset: 0x0000AD6D
		private void GiveRewardsBetweenLastSeenAndCurrentWinCount()
		{
		}

		// Token: 0x0600257D RID: 9597 RVA: 0x0000CB6F File Offset: 0x0000AD6F
		public bool IsCurrentWinCountHasChest()
		{
			return false;
		}

		// Token: 0x0600257E RID: 9598 RVA: 0x0000CB72 File Offset: 0x0000AD72
		public int GetNextMainStep()
		{
			return 0;
		}

		// Token: 0x0600257F RID: 9599 RVA: 0x0000CB75 File Offset: 0x0000AD75
		public int GetNextMainStepButReturnMaxIfPlayerReached()
		{
			return 0;
		}

		// Token: 0x06002580 RID: 9600 RVA: 0x0000CB78 File Offset: 0x0000AD78
		public float GetCachedLastSeenCircleProgressBarFillRatio()
		{
			return 0f;
		}

		// Token: 0x06002581 RID: 9601 RVA: 0x0000CB7F File Offset: 0x0000AD7F
		public void MarkShowedCurrentCircleProgressBarFillRatio()
		{
		}

		// Token: 0x06002582 RID: 9602 RVA: 0x0000CB81 File Offset: 0x0000AD81
		public void MarkShowedCurrentCircleProgressBarFillRatioAndOpenedPopUp()
		{
		}

		// Token: 0x06002583 RID: 9603 RVA: 0x0000CB83 File Offset: 0x0000AD83
		private void SetLastSeenCircleProgressBarFillRatioToPrevious()
		{
		}

		// Token: 0x06002584 RID: 9604 RVA: 0x0000CB85 File Offset: 0x0000AD85
		private float GetPreviousMainStepFillRatioToCache()
		{
			return 0f;
		}

		// Token: 0x06002585 RID: 9605 RVA: 0x0000CB8C File Offset: 0x0000AD8C
		public float GetCurrentMainStepFillRatio()
		{
			return 0f;
		}

		// Token: 0x06002586 RID: 9606 RVA: 0x0000CB93 File Offset: 0x0000AD93
		private float GetMainStepFillRatio(int winCount)
		{
			return 0f;
		}

		// Token: 0x06002587 RID: 9607 RVA: 0x0000CB9A File Offset: 0x0000AD9A
		public void MarkEventIntroduced()
		{
		}

		// Token: 0x06002588 RID: 9608 RVA: 0x0000CB9C File Offset: 0x0000AD9C
		public bool IsReachedMaxWinCount()
		{
			return false;
		}

		// Token: 0x06002589 RID: 9609 RVA: 0x0000CB9F File Offset: 0x0000AD9F
		public void ClaimEvent()
		{
		}

		// Token: 0x0600258A RID: 9610 RVA: 0x0000CBA1 File Offset: 0x0000ADA1
		public string GetTournamentId()
		{
			return null;
		}

		// Token: 0x0600258B RID: 9611 RVA: 0x0000CBA4 File Offset: 0x0000ADA4
		public int GetMaxStepStreak()
		{
			return 0;
		}

		// Token: 0x0600258C RID: 9612 RVA: 0x0000CBA7 File Offset: 0x0000ADA7
		public long GetStartTimeAsUnix()
		{
			return 0L;
		}

		// Token: 0x0600258D RID: 9613 RVA: 0x0000CBAB File Offset: 0x0000ADAB
		public bool IsPlayerFallDown()
		{
			return false;
		}

		// Token: 0x0600258E RID: 9614 RVA: 0x0000CBAE File Offset: 0x0000ADAE
		public int GetLastSeenWinCountBeforeReset()
		{
			return 0;
		}

		// Token: 0x0600258F RID: 9615 RVA: 0x0000CBB1 File Offset: 0x0000ADB1
		public bool IsLobbyShown()
		{
			return false;
		}

		// Token: 0x06002590 RID: 9616 RVA: 0x0000CBB4 File Offset: 0x0000ADB4
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x040013FD RID: 5117
		private TowerWinStreakDataService _towerWinStreakDataService;

		// Token: 0x040013FE RID: 5118
		private TowerWinStreakRemoteService _towerWinStreakRemoteService;

		// Token: 0x040013FF RID: 5119
		private TowerWinStreakStateService _towerWinStreakStateService;

		// Token: 0x04001400 RID: 5120
		private CustomUpdater _customUpdater;

		// Token: 0x04001401 RID: 5121
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04001402 RID: 5122
		private RewardService _rewardService;

		// Token: 0x04001403 RID: 5123
		private readonly LobbyEventsService _lobbyEventsService;
	}
}
