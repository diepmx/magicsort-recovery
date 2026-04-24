using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.DailyReward.Scripts
{
	// Token: 0x02000A56 RID: 2646
	public class DailyRewardService : IRestartableService, IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable
	{
		// Token: 0x060059D2 RID: 22994 RVA: 0x0001D710 File Offset: 0x0001B910
		public DailyRewardService(DailyRewardDataService dataService, DailyRewardRemoteService remoteService, DailyRewardStateService stateService, RemoteConfigs remoteConfigs, CustomUpdater customUpdater)
		{
		}

		// Token: 0x060059D3 RID: 22995 RVA: 0x0001D718 File Offset: 0x0001B918
		public void Initialize()
		{
		}

		// Token: 0x060059D4 RID: 22996 RVA: 0x0001D71A File Offset: 0x0001B91A
		public void InitializeData()
		{
		}

		// Token: 0x060059D5 RID: 22997 RVA: 0x0001D71C File Offset: 0x0001B91C
		public void IntervalUpdate()
		{
		}

		// Token: 0x060059D6 RID: 22998 RVA: 0x0001D71E File Offset: 0x0001B91E
		public void Dispose()
		{
		}

		// Token: 0x060059D7 RID: 22999 RVA: 0x0001D720 File Offset: 0x0001B920
		public bool IsLobbyIconVisible()
		{
			return false;
		}

		// Token: 0x060059D8 RID: 23000 RVA: 0x0001D723 File Offset: 0x0001B923
		public bool ShouldShowAlertView()
		{
			return false;
		}

		// Token: 0x060059D9 RID: 23001 RVA: 0x0001D726 File Offset: 0x0001B926
		public void TryFetchCurrentEvent()
		{
		}

		// Token: 0x060059DA RID: 23002 RVA: 0x0001D728 File Offset: 0x0001B928
		private Task FetchCurrentEvent()
		{
			return null;
		}

		// Token: 0x060059DB RID: 23003 RVA: 0x0001D72B File Offset: 0x0001B92B
		private void TryStartNewEvent(DailyRewardEventInfoResponse response)
		{
		}

		// Token: 0x060059DC RID: 23004 RVA: 0x0001D72D File Offset: 0x0001B92D
		public bool IsRewardPoolInitialized()
		{
			return false;
		}

		// Token: 0x060059DD RID: 23005 RVA: 0x0001D730 File Offset: 0x0001B930
		public void InitializeRewardPool()
		{
		}

		// Token: 0x060059DE RID: 23006 RVA: 0x0001D732 File Offset: 0x0001B932
		public RewardModel SelectRandomRewardV2(int selectedRewardIndex)
		{
			return null;
		}

		// Token: 0x060059DF RID: 23007 RVA: 0x0001D735 File Offset: 0x0001B935
		public List<DailyRewardProbabilityRewardModelV2> GetTargetProbabilitiesForV2()
		{
			return null;
		}

		// Token: 0x060059E0 RID: 23008 RVA: 0x0001D738 File Offset: 0x0001B938
		public RewardModel SelectRandomRewardFromPool(int selectedRewardIndex)
		{
			return null;
		}

		// Token: 0x060059E1 RID: 23009 RVA: 0x0001D73B File Offset: 0x0001B93B
		private DailyRewardConfigModelV2 GetConfig()
		{
			return null;
		}

		// Token: 0x060059E2 RID: 23010 RVA: 0x0001D73E File Offset: 0x0001B93E
		public long GetRemainingSeconds()
		{
			return 0L;
		}

		// Token: 0x060059E3 RID: 23011 RVA: 0x0002A57C File Offset: 0x0002877C
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x060059E4 RID: 23012 RVA: 0x0001D742 File Offset: 0x0001B942
		public long GetStartTimeAsUnix()
		{
			return 0L;
		}

		// Token: 0x060059E5 RID: 23013 RVA: 0x0002A594 File Offset: 0x00028794
		private DateTime ConvertToUtc(long time)
		{
			return default(DateTime);
		}

		// Token: 0x060059E6 RID: 23014 RVA: 0x0001D746 File Offset: 0x0001B946
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x060059E7 RID: 23015 RVA: 0x0001D749 File Offset: 0x0001B949
		public string GetEventId()
		{
			return null;
		}

		// Token: 0x060059E8 RID: 23016 RVA: 0x0001D74C File Offset: 0x0001B94C
		public bool IsNotIntroduced()
		{
			return false;
		}

		// Token: 0x060059E9 RID: 23017 RVA: 0x0001D74F File Offset: 0x0001B94F
		public void MarkEventIntroducedEverInLifeTime()
		{
		}

		// Token: 0x060059EA RID: 23018 RVA: 0x0001D751 File Offset: 0x0001B951
		public void ClaimEvent()
		{
		}

		// Token: 0x060059EB RID: 23019 RVA: 0x0001D753 File Offset: 0x0001B953
		public bool ShouldForceOpen()
		{
			return false;
		}

		// Token: 0x060059EC RID: 23020 RVA: 0x0001D756 File Offset: 0x0001B956
		public bool ShouldForceOpenOnStart()
		{
			return false;
		}

		// Token: 0x060059ED RID: 23021 RVA: 0x0001D759 File Offset: 0x0001B959
		public bool ShouldForceOpenOnReturnHome()
		{
			return false;
		}

		// Token: 0x060059EE RID: 23022 RVA: 0x0001D75C File Offset: 0x0001B95C
		public bool IsSelectionCompleted()
		{
			return false;
		}

		// Token: 0x060059EF RID: 23023 RVA: 0x0001D75F File Offset: 0x0001B95F
		public List<DailyRewardSelectedRewardModel> GetSelectedRewards()
		{
			return null;
		}

		// Token: 0x060059F0 RID: 23024 RVA: 0x0001D762 File Offset: 0x0001B962
		public DailyRewardCacheModel GetCacheEventInfo()
		{
			return null;
		}

		// Token: 0x060059F1 RID: 23025 RVA: 0x0001D765 File Offset: 0x0001B965
		public void QueueSelectedReward(RewardModel selectedReward)
		{
		}

		// Token: 0x060059F2 RID: 23026 RVA: 0x0001D767 File Offset: 0x0001B967
		public Task GiveBulkRewards()
		{
			return null;
		}

		// Token: 0x060059F3 RID: 23027 RVA: 0x0001D76A File Offset: 0x0001B96A
		public bool HasRewardInQueue()
		{
			return false;
		}

		// Token: 0x060059F4 RID: 23028 RVA: 0x0001D76D File Offset: 0x0001B96D
		public bool IsEventEnded()
		{
			return false;
		}

		// Token: 0x060059F5 RID: 23029 RVA: 0x0001D770 File Offset: 0x0001B970
		public bool IsEventClaimed()
		{
			return false;
		}

		// Token: 0x04003381 RID: 13185
		private DailyRewardDataService _dataService;

		// Token: 0x04003382 RID: 13186
		private DailyRewardRemoteService _remoteService;

		// Token: 0x04003383 RID: 13187
		private DailyRewardStateService _stateService;

		// Token: 0x04003384 RID: 13188
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04003385 RID: 13189
		private CustomUpdater _customUpdater;
	}
}
