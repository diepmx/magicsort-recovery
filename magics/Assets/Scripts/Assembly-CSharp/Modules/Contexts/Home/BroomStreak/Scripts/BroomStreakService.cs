using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.BroomStreak.Scripts.UI;
using Modules.Contexts.Home.MagicLab.Scripts;
using Modules.Contexts.Home.UI.Common.Scripts.LobbyEventController;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.BroomStreak.Scripts
{
	// Token: 0x02000AFD RID: 2813
	public class BroomStreakService : IRestartableService, IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable, ILobbyShownService
	{
		// Token: 0x17001233 RID: 4659
		// (get) Token: 0x06006056 RID: 24662 RVA: 0x0001F752 File Offset: 0x0001D952
		public BroomStreakStateService BroomStreakStateService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06006057 RID: 24663 RVA: 0x0001F755 File Offset: 0x0001D955
		public BroomStreakService(BroomStreakDataService broomStreakDataService, BroomStreakRemoteService broomStreakRemoteService, BroomStreakStateService broomStreakStateService, CustomUpdater customUpdater, RemoteConfigs remoteConfigs, RewardService rewardService, MagicLabService magicLabService, LobbyEventsService lobbyEventsService)
		{
		}

		// Token: 0x06006058 RID: 24664 RVA: 0x0001F75D File Offset: 0x0001D95D
		public void Initialize()
		{
		}

		// Token: 0x06006059 RID: 24665 RVA: 0x0001F75F File Offset: 0x0001D95F
		public void InitializeData()
		{
		}

		// Token: 0x0600605A RID: 24666 RVA: 0x0001F761 File Offset: 0x0001D961
		public void Dispose()
		{
		}

		// Token: 0x0600605B RID: 24667 RVA: 0x0001F763 File Offset: 0x0001D963
		public void IntervalUpdate()
		{
		}

		// Token: 0x0600605C RID: 24668 RVA: 0x0001F765 File Offset: 0x0001D965
		public void TryFetchCurrentEvent()
		{
		}

		// Token: 0x0600605D RID: 24669 RVA: 0x0001F767 File Offset: 0x0001D967
		private void FetchCurrentEvent()
		{
		}

		// Token: 0x0600605E RID: 24670 RVA: 0x0001F769 File Offset: 0x0001D969
		private void TryStartNewEvent(BroomStreakEventInfoResponse BroomStreakEventInfoResponse)
		{
		}

		// Token: 0x0600605F RID: 24671 RVA: 0x0001F76B File Offset: 0x0001D96B
		public int GetRemainingSeconds()
		{
			return 0;
		}

		// Token: 0x06006060 RID: 24672 RVA: 0x0002A7BC File Offset: 0x000289BC
		private DateTime ConvertToUtc(long time)
		{
			return default(DateTime);
		}

		// Token: 0x06006061 RID: 24673 RVA: 0x0002A7D4 File Offset: 0x000289D4
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x06006062 RID: 24674 RVA: 0x0001F76E File Offset: 0x0001D96E
		public bool IsWinStreakIncreasedSinceLastSeen()
		{
			return false;
		}

		// Token: 0x06006063 RID: 24675 RVA: 0x0001F771 File Offset: 0x0001D971
		public bool IsMainStepIncreasedSinceLastSeen()
		{
			return false;
		}

		// Token: 0x06006064 RID: 24676 RVA: 0x0001F774 File Offset: 0x0001D974
		public void TryIncreaseWinStreak()
		{
		}

		// Token: 0x06006065 RID: 24677 RVA: 0x0001F776 File Offset: 0x0001D976
		public bool TryResetWinStreak()
		{
			return false;
		}

		// Token: 0x06006066 RID: 24678 RVA: 0x0001F779 File Offset: 0x0001D979
		private int GetCheckPointWinCount()
		{
			return 0;
		}

		// Token: 0x06006067 RID: 24679 RVA: 0x0001F77C File Offset: 0x0001D97C
		public int GetCurrentWinCount()
		{
			return 0;
		}

		// Token: 0x06006068 RID: 24680 RVA: 0x0001F77F File Offset: 0x0001D97F
		public int GetMaxWinCount()
		{
			return 0;
		}

		// Token: 0x06006069 RID: 24681 RVA: 0x0001F782 File Offset: 0x0001D982
		public int GetMaxWinCountRecord()
		{
			return 0;
		}

		// Token: 0x0600606A RID: 24682 RVA: 0x0001F785 File Offset: 0x0001D985
		public int GetLastSeenWinCount()
		{
			return 0;
		}

		// Token: 0x0600606B RID: 24683 RVA: 0x0001F788 File Offset: 0x0001D988
		public List<BroomStreakStepViewModel> GetLastSeenViewModels()
		{
			return null;
		}

		// Token: 0x0600606C RID: 24684 RVA: 0x0001F78B File Offset: 0x0001D98B
		public void GiveRewardsAndCacheLastSeenWinCount()
		{
		}

		// Token: 0x0600606D RID: 24685 RVA: 0x0001F78D File Offset: 0x0001D98D
		private void GiveRewardsBetweenLastSeenAndCurrentWinCount()
		{
		}

		// Token: 0x0600606E RID: 24686 RVA: 0x0001F78F File Offset: 0x0001D98F
		public bool HasBulkRewardInQueue()
		{
			return false;
		}

		// Token: 0x0600606F RID: 24687 RVA: 0x0001F792 File Offset: 0x0001D992
		public Task GiveBulkRewardInQueue()
		{
			return null;
		}

		// Token: 0x06006070 RID: 24688 RVA: 0x0001F795 File Offset: 0x0001D995
		private RewardModel GetUpToDateStepRewardModel(BroomStreakStepConfigModel upToDateStepConfigModel)
		{
			return null;
		}

		// Token: 0x06006071 RID: 24689 RVA: 0x0001F798 File Offset: 0x0001D998
		private void OnStepReached(BroomStreakStepConfigModel upToDateStepConfigModel, int winCount)
		{
		}

		// Token: 0x06006072 RID: 24690 RVA: 0x0001F79A File Offset: 0x0001D99A
		public bool IsCurrentWinCountHasChest()
		{
			return false;
		}

		// Token: 0x06006073 RID: 24691 RVA: 0x0001F79D File Offset: 0x0001D99D
		public int GetWinCount()
		{
			return 0;
		}

		// Token: 0x06006074 RID: 24692 RVA: 0x0001F7A0 File Offset: 0x0001D9A0
		public int GetNextMainStep()
		{
			return 0;
		}

		// Token: 0x06006075 RID: 24693 RVA: 0x0001F7A3 File Offset: 0x0001D9A3
		public int GetNextMainStepButReturnMaxIfPlayerReached()
		{
			return 0;
		}

		// Token: 0x06006076 RID: 24694 RVA: 0x0001F7A6 File Offset: 0x0001D9A6
		public float GetCachedLastSeenCircleProgressBarFillRatio()
		{
			return 0f;
		}

		// Token: 0x06006077 RID: 24695 RVA: 0x0001F7AD File Offset: 0x0001D9AD
		public void MarkShowedCurrentCircleProgressBarFillRatio()
		{
		}

		// Token: 0x06006078 RID: 24696 RVA: 0x0001F7AF File Offset: 0x0001D9AF
		public void MarkShowedCurrentCircleProgressBarFillRatioAndOpenedPopUp()
		{
		}

		// Token: 0x06006079 RID: 24697 RVA: 0x0001F7B1 File Offset: 0x0001D9B1
		private void SetLastSeenCircleProgressBarFillRatioToPrevious()
		{
		}

		// Token: 0x0600607A RID: 24698 RVA: 0x0001F7B3 File Offset: 0x0001D9B3
		private float GetPreviousMainStepFillRatioToCache()
		{
			return 0f;
		}

		// Token: 0x0600607B RID: 24699 RVA: 0x0001F7BA File Offset: 0x0001D9BA
		public float GetCurrentMainStepFillRatio()
		{
			return 0f;
		}

		// Token: 0x0600607C RID: 24700 RVA: 0x0001F7C1 File Offset: 0x0001D9C1
		private float GetMainStepFillRatio(int winCount)
		{
			return 0f;
		}

		// Token: 0x0600607D RID: 24701 RVA: 0x0001F7C8 File Offset: 0x0001D9C8
		public void MarkEventIntroduced()
		{
		}

		// Token: 0x0600607E RID: 24702 RVA: 0x0001F7CA File Offset: 0x0001D9CA
		public bool IsReachedMaxWinCount()
		{
			return false;
		}

		// Token: 0x0600607F RID: 24703 RVA: 0x0001F7CD File Offset: 0x0001D9CD
		public void ClaimEvent()
		{
		}

		// Token: 0x06006080 RID: 24704 RVA: 0x0001F7CF File Offset: 0x0001D9CF
		public string GetTournamentId()
		{
			return null;
		}

		// Token: 0x06006081 RID: 24705 RVA: 0x0001F7D2 File Offset: 0x0001D9D2
		public int GetMaxStepStreak()
		{
			return 0;
		}

		// Token: 0x06006082 RID: 24706 RVA: 0x0001F7D5 File Offset: 0x0001D9D5
		public long GetStartTimeAsUnix()
		{
			return 0L;
		}

		// Token: 0x06006083 RID: 24707 RVA: 0x0001F7D9 File Offset: 0x0001D9D9
		public bool IsPlayerFallDown()
		{
			return false;
		}

		// Token: 0x06006084 RID: 24708 RVA: 0x0001F7DC File Offset: 0x0001D9DC
		public int GetMaxClaimedCheckPointWinCount()
		{
			return 0;
		}

		// Token: 0x06006085 RID: 24709 RVA: 0x0001F7DF File Offset: 0x0001D9DF
		public int GetLastSeenWinCountBeforeFallDown()
		{
			return 0;
		}

		// Token: 0x06006086 RID: 24710 RVA: 0x0001F7E2 File Offset: 0x0001D9E2
		public int GetLiveOpsStateForLevelEvent()
		{
			return 0;
		}

		// Token: 0x06006087 RID: 24711 RVA: 0x0001F7E5 File Offset: 0x0001D9E5
		public bool IsLobbyShown()
		{
			return false;
		}

		// Token: 0x06006088 RID: 24712 RVA: 0x0001F7E8 File Offset: 0x0001D9E8
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x06006089 RID: 24713 RVA: 0x0001F7EB File Offset: 0x0001D9EB
		public string GetReadableEventId()
		{
			return null;
		}

		// Token: 0x040037B6 RID: 14262
		private BroomStreakDataService _broomStreakDataService;

		// Token: 0x040037B7 RID: 14263
		private BroomStreakRemoteService _broomStreakRemoteService;

		// Token: 0x040037B8 RID: 14264
		private BroomStreakStateService _broomStreakStateService;

		// Token: 0x040037B9 RID: 14265
		private CustomUpdater _customUpdater;

		// Token: 0x040037BA RID: 14266
		private RemoteConfigs _remoteConfigs;

		// Token: 0x040037BB RID: 14267
		private RewardService _rewardService;

		// Token: 0x040037BC RID: 14268
		private MagicLabService _magicLabService;

		// Token: 0x040037BD RID: 14269
		private LobbyEventsService _lobbyEventsService;
	}
}
