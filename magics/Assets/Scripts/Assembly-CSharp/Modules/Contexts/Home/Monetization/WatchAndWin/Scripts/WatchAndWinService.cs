using System;
using System.Collections.Generic;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.Home.UI.Common.Scripts.LobbyEventController;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.WatchAndWin.Scripts
{
	// Token: 0x0200077B RID: 1915
	public class WatchAndWinService : IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable, ILobbyShownService
	{
		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x06003C5D RID: 15453 RVA: 0x00013DE3 File Offset: 0x00011FE3
		public WatchAndWinDataService DataService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x06003C5E RID: 15454 RVA: 0x00013DE6 File Offset: 0x00011FE6
		public WatchAndWinStateService StateService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06003C5F RID: 15455 RVA: 0x00013DE9 File Offset: 0x00011FE9
		public WatchAndWinService(CustomUpdater customUpdater, WatchAndWinDataService dataService, WatchAndWinStateService stateService, WatchAndWinRemoteService remoteService, RemoteConfigs remoteConfigs, RewardService rewardService, LobbyEventsService lobbyEventsService)
		{
		}

		// Token: 0x06003C60 RID: 15456 RVA: 0x00013DF1 File Offset: 0x00011FF1
		public void Initialize()
		{
		}

		// Token: 0x06003C61 RID: 15457 RVA: 0x00013DF3 File Offset: 0x00011FF3
		public void Dispose()
		{
		}

		// Token: 0x06003C62 RID: 15458 RVA: 0x00013DF5 File Offset: 0x00011FF5
		public void IntervalUpdate()
		{
		}

		// Token: 0x06003C63 RID: 15459 RVA: 0x00013DF7 File Offset: 0x00011FF7
		public void InitializeData()
		{
		}

		// Token: 0x06003C64 RID: 15460 RVA: 0x00013DF9 File Offset: 0x00011FF9
		public void OnPopupOpened()
		{
		}

		// Token: 0x06003C65 RID: 15461 RVA: 0x00013DFB File Offset: 0x00011FFB
		public void TryFetchCurrentEvent()
		{
		}

		// Token: 0x06003C66 RID: 15462 RVA: 0x00013DFD File Offset: 0x00011FFD
		private WatchAndWinRequestModel GetRequestModel()
		{
			return null;
		}

		// Token: 0x06003C67 RID: 15463 RVA: 0x00013E00 File Offset: 0x00012000
		private void HandleWatchAndWinResponse(ApiResponse<WatchAndWinResponse> response)
		{
		}

		// Token: 0x06003C68 RID: 15464 RVA: 0x00013E02 File Offset: 0x00012002
		private void UpdateAndCacheBackendOfferResponse(ApiResponse<WatchAndWinResponse> response)
		{
		}

		// Token: 0x06003C69 RID: 15465 RVA: 0x00013E04 File Offset: 0x00012004
		private void ClearWatchAndWinData()
		{
		}

		// Token: 0x06003C6A RID: 15466 RVA: 0x00013E06 File Offset: 0x00012006
		private void ScheduleWatchAndWinFetch()
		{
		}

		// Token: 0x06003C6B RID: 15467 RVA: 0x00029BA4 File Offset: 0x00027DA4
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x06003C6C RID: 15468 RVA: 0x00013E08 File Offset: 0x00012008
		public int GetRemainingSeconds()
		{
			return 0;
		}

		// Token: 0x06003C6D RID: 15469 RVA: 0x00013E0B File Offset: 0x0001200B
		public bool ShouldForceShowPopup()
		{
			return false;
		}

		// Token: 0x06003C6E RID: 15470 RVA: 0x00013E0E File Offset: 0x0001200E
		public string GetEventId()
		{
			return null;
		}

		// Token: 0x06003C6F RID: 15471 RVA: 0x00013E11 File Offset: 0x00012011
		public List<RewardModel> GetRewards()
		{
			return null;
		}

		// Token: 0x06003C70 RID: 15472 RVA: 0x00013E14 File Offset: 0x00012014
		public RewardModel GetRewardByProgress(int stepProgress)
		{
			return null;
		}

		// Token: 0x06003C71 RID: 15473 RVA: 0x00013E17 File Offset: 0x00012017
		public int GetAdProgress()
		{
			return 0;
		}

		// Token: 0x06003C72 RID: 15474 RVA: 0x00013E1A File Offset: 0x0001201A
		public bool HasReachedTotalRequiredAdCount()
		{
			return false;
		}

		// Token: 0x06003C73 RID: 15475 RVA: 0x00013E1D File Offset: 0x0001201D
		public void TryIncreaseAdProgress()
		{
		}

		// Token: 0x06003C74 RID: 15476 RVA: 0x00013E1F File Offset: 0x0001201F
		public int GetTotalRequiredAdCount()
		{
			return 0;
		}

		// Token: 0x06003C75 RID: 15477 RVA: 0x00013E22 File Offset: 0x00012022
		public int GetStepProgressByWatchedAdCount()
		{
			return 0;
		}

		// Token: 0x06003C76 RID: 15478 RVA: 0x00013E25 File Offset: 0x00012025
		public List<int> GetRequiredAdCountsToWatch()
		{
			return null;
		}

		// Token: 0x06003C77 RID: 15479 RVA: 0x00013E28 File Offset: 0x00012028
		public bool IsOnRewardStep()
		{
			return false;
		}

		// Token: 0x06003C78 RID: 15480 RVA: 0x00013E2B File Offset: 0x0001202B
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x06003C79 RID: 15481 RVA: 0x00013E2E File Offset: 0x0001202E
		public bool CanOpenPopupAfterReward()
		{
			return false;
		}

		// Token: 0x06003C7A RID: 15482 RVA: 0x00013E31 File Offset: 0x00012031
		public bool IsLobbyShown()
		{
			return false;
		}

		// Token: 0x06003C7B RID: 15483 RVA: 0x00013E34 File Offset: 0x00012034
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x040022A1 RID: 8865
		private WatchAndWinDataService _dataService;

		// Token: 0x040022A2 RID: 8866
		private WatchAndWinStateService _stateService;

		// Token: 0x040022A3 RID: 8867
		private WatchAndWinRemoteService _remoteService;

		// Token: 0x040022A4 RID: 8868
		private RemoteConfigs _remoteConfigs;

		// Token: 0x040022A5 RID: 8869
		private RewardService _rewardService;

		// Token: 0x040022A6 RID: 8870
		private CustomUpdater _customUpdater;

		// Token: 0x040022A7 RID: 8871
		private SecondTimer _secondTimer;

		// Token: 0x040022A8 RID: 8872
		private readonly LobbyEventsService _lobbyEventsService;
	}
}
