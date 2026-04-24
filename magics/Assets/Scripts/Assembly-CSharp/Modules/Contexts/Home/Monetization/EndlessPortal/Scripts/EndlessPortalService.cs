using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.UI.Common.Scripts.LobbyEventController;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts
{
	// Token: 0x020007FC RID: 2044
	public class EndlessPortalService : IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable, ILobbyShownService
	{
		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x060040FA RID: 16634 RVA: 0x00015564 File Offset: 0x00013764
		public EndlessPortalDataService DataService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x060040FB RID: 16635 RVA: 0x00015567 File Offset: 0x00013767
		public EndlessPortalStateService StateService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060040FC RID: 16636 RVA: 0x0001556A File Offset: 0x0001376A
		public EndlessPortalService(RemoteConfigs remoteConfigs, EndlessPortalDataService dataService, RewardService rewardService, EndlessPortalRemoteService remoteService, EndlessPortalStateService stateService, CustomUpdater customUpdater, IPopUpService popUpService, LobbyEventsService lobbyEventsService)
		{
		}

		// Token: 0x060040FD RID: 16637 RVA: 0x00015572 File Offset: 0x00013772
		public void Initialize()
		{
		}

		// Token: 0x060040FE RID: 16638 RVA: 0x00015574 File Offset: 0x00013774
		public void InitializeData()
		{
		}

		// Token: 0x060040FF RID: 16639 RVA: 0x00015576 File Offset: 0x00013776
		public void Dispose()
		{
		}

		// Token: 0x06004100 RID: 16640 RVA: 0x00015578 File Offset: 0x00013778
		public Dictionary<string, IAPConfigModel> GetUniqueIAPs()
		{
			return null;
		}

		// Token: 0x06004101 RID: 16641 RVA: 0x0001557B File Offset: 0x0001377B
		public List<EndlessPortalRewardStepModel> GetSixSteps()
		{
			return null;
		}

		// Token: 0x06004102 RID: 16642 RVA: 0x0001557E File Offset: 0x0001377E
		public bool HasStepRewardInEventCache()
		{
			return false;
		}

		// Token: 0x06004103 RID: 16643 RVA: 0x00015581 File Offset: 0x00013781
		public void ClaimStepRewards()
		{
		}

		// Token: 0x06004104 RID: 16644 RVA: 0x00015583 File Offset: 0x00013783
		public EndlessPortalRewardStepModel GetSixthStep()
		{
			return null;
		}

		// Token: 0x06004105 RID: 16645 RVA: 0x00015586 File Offset: 0x00013786
		public EndlessPortalRewardStepModel GetPreviousStep()
		{
			return null;
		}

		// Token: 0x06004106 RID: 16646 RVA: 0x00015589 File Offset: 0x00013789
		public EndlessPortalRewardStepModel GetCurrentStep()
		{
			return null;
		}

		// Token: 0x06004107 RID: 16647 RVA: 0x0001558C File Offset: 0x0001378C
		private int GetCurrentLoopedIndex()
		{
			return 0;
		}

		// Token: 0x06004108 RID: 16648 RVA: 0x0001558F File Offset: 0x0001378F
		private int GetLoopedIndex(int index)
		{
			return 0;
		}

		// Token: 0x06004109 RID: 16649 RVA: 0x00015592 File Offset: 0x00013792
		public string GetEventID()
		{
			return null;
		}

		// Token: 0x0600410A RID: 16650 RVA: 0x00015595 File Offset: 0x00013795
		public long GetStartTimeAsUnix()
		{
			return 0L;
		}

		// Token: 0x0600410B RID: 16651 RVA: 0x00015599 File Offset: 0x00013799
		public int GetRemainingSeconds()
		{
			return 0;
		}

		// Token: 0x0600410C RID: 16652 RVA: 0x0001559C File Offset: 0x0001379C
		public void OnPopupOpened()
		{
		}

		// Token: 0x0600410D RID: 16653 RVA: 0x0001559E File Offset: 0x0001379E
		public void TryFetchCurrentEvent()
		{
		}

		// Token: 0x0600410E RID: 16654 RVA: 0x000155A0 File Offset: 0x000137A0
		public void OnForceShownAtEventStart()
		{
		}

		// Token: 0x0600410F RID: 16655 RVA: 0x000155A2 File Offset: 0x000137A2
		public void IntervalUpdate()
		{
		}

		// Token: 0x06004110 RID: 16656 RVA: 0x000155A4 File Offset: 0x000137A4
		private void ScheduleLeaderboardFetchOnTimerEnd()
		{
		}

		// Token: 0x06004111 RID: 16657 RVA: 0x000155A6 File Offset: 0x000137A6
		private List<EndlessPortalRewardStepModel> GetSteps()
		{
			return null;
		}

		// Token: 0x06004112 RID: 16658 RVA: 0x000155A9 File Offset: 0x000137A9
		private List<EndlessPortalRewardStepModel> GetFallbackSteps()
		{
			return null;
		}

		// Token: 0x06004113 RID: 16659 RVA: 0x00029D3C File Offset: 0x00027F3C
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x06004114 RID: 16660 RVA: 0x000155AC File Offset: 0x000137AC
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x06004115 RID: 16661 RVA: 0x000155AF File Offset: 0x000137AF
		public void ClaimWithFallbackStepsForUniqueInApps(string productId)
		{
		}

		// Token: 0x06004116 RID: 16662 RVA: 0x000155B1 File Offset: 0x000137B1
		private List<EndlessPortalRewardStepModel> GetFallbackStepsForUniqueInApps()
		{
			return null;
		}

		// Token: 0x06004117 RID: 16663 RVA: 0x000155B4 File Offset: 0x000137B4
		public bool IsLobbyShown()
		{
			return false;
		}

		// Token: 0x06004118 RID: 16664 RVA: 0x000155B7 File Offset: 0x000137B7
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x04002505 RID: 9477
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04002506 RID: 9478
		private EndlessPortalDataService _dataService;

		// Token: 0x04002507 RID: 9479
		private EndlessPortalRemoteService _remoteService;

		// Token: 0x04002508 RID: 9480
		private EndlessPortalStateService _stateService;

		// Token: 0x04002509 RID: 9481
		private RewardService _rewardService;

		// Token: 0x0400250A RID: 9482
		private IPopUpService _popUpService;

		// Token: 0x0400250B RID: 9483
		private List<EndlessPortalRewardStepModel> _sixSteps;

		// Token: 0x0400250C RID: 9484
		private Dictionary<string, IAPConfigModel> _uniqueIAPs;

		// Token: 0x0400250D RID: 9485
		private const int StepCountInUI = 6;

		// Token: 0x0400250E RID: 9486
		private CustomUpdater _customUpdater;

		// Token: 0x0400250F RID: 9487
		private SecondTimer _secondTimer;

		// Token: 0x04002510 RID: 9488
		private readonly LobbyEventsService _lobbyEventsService;
	}
}
