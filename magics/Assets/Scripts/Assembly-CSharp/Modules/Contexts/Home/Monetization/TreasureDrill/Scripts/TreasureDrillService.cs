using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.UI;
using Modules.Contexts.Home.UI.Common.Scripts.LobbyEventController;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts
{
	// Token: 0x02000797 RID: 1943
	public class TreasureDrillService : IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable, ILobbyShownService
	{
		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x06003D75 RID: 15733 RVA: 0x00014425 File Offset: 0x00012625
		public TreasureDrillDataService DataService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06003D76 RID: 15734 RVA: 0x00014428 File Offset: 0x00012628
		public TreasureDrillStateService StateService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06003D77 RID: 15735 RVA: 0x0001442B File Offset: 0x0001262B
		public TreasureDrillService(CustomUpdater customUpdater, TreasureDrillDataService dataService, TreasureDrillStateService stateService, TreasureDrillRemoteService remoteService, RewardService rewardService, IAPService iapService, RemoteConfigs remoteConfigs, LobbyEventsService lobbyEventsService)
		{
		}

		// Token: 0x06003D78 RID: 15736 RVA: 0x00014433 File Offset: 0x00012633
		private bool HasUnseenProgress()
		{
			return false;
		}

		// Token: 0x06003D79 RID: 15737 RVA: 0x00014436 File Offset: 0x00012636
		public TreasureDrillViewModel GetViewModel()
		{
			return null;
		}

		// Token: 0x06003D7A RID: 15738 RVA: 0x00014439 File Offset: 0x00012639
		private int GetLastSeenStep()
		{
			return 0;
		}

		// Token: 0x06003D7B RID: 15739 RVA: 0x0001443C File Offset: 0x0001263C
		private int GetCurrentStep()
		{
			return 0;
		}

		// Token: 0x06003D7C RID: 15740 RVA: 0x0001443F File Offset: 0x0001263F
		private int GetProgress()
		{
			return 0;
		}

		// Token: 0x06003D7D RID: 15741 RVA: 0x00014442 File Offset: 0x00012642
		private int GetLastSeenProgress()
		{
			return 0;
		}

		// Token: 0x06003D7E RID: 15742 RVA: 0x00014445 File Offset: 0x00012645
		private bool IsStepClaimable(int stepIndex)
		{
			return false;
		}

		// Token: 0x06003D7F RID: 15743 RVA: 0x00014448 File Offset: 0x00012648
		private bool IsStepClaimed(int stepIndex)
		{
			return false;
		}

		// Token: 0x06003D80 RID: 15744 RVA: 0x0001444B File Offset: 0x0001264B
		public bool TryClaimStep(int stepIndex)
		{
			return false;
		}

		// Token: 0x06003D81 RID: 15745 RVA: 0x0001444E File Offset: 0x0001264E
		private void ClaimStep(int step)
		{
		}

		// Token: 0x06003D82 RID: 15746 RVA: 0x00014450 File Offset: 0x00012650
		public void ClaimEligibleRewards()
		{
		}

		// Token: 0x06003D83 RID: 15747 RVA: 0x00014452 File Offset: 0x00012652
		public int GetTotalCompletedTaskCount()
		{
			return 0;
		}

		// Token: 0x06003D84 RID: 15748 RVA: 0x00014455 File Offset: 0x00012655
		public int GetClaimableTaskCount()
		{
			return 0;
		}

		// Token: 0x06003D85 RID: 15749 RVA: 0x00014458 File Offset: 0x00012658
		public int GetClaimedTaskCount()
		{
			return 0;
		}

		// Token: 0x06003D86 RID: 15750 RVA: 0x0001445B File Offset: 0x0001265B
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x06003D87 RID: 15751 RVA: 0x0001445E File Offset: 0x0001265E
		public string GetEventId()
		{
			return null;
		}

		// Token: 0x06003D88 RID: 15752 RVA: 0x00014461 File Offset: 0x00012661
		public void ClaimEligibleRewardsDirectly()
		{
		}

		// Token: 0x06003D89 RID: 15753 RVA: 0x00014463 File Offset: 0x00012663
		private TreasureDrillStepModel GetStepModel(int step)
		{
			return null;
		}

		// Token: 0x06003D8A RID: 15754 RVA: 0x00014466 File Offset: 0x00012666
		public void Initialize()
		{
		}

		// Token: 0x06003D8B RID: 15755 RVA: 0x00014468 File Offset: 0x00012668
		public void InitializeData()
		{
		}

		// Token: 0x06003D8C RID: 15756 RVA: 0x0001446A File Offset: 0x0001266A
		public void Dispose()
		{
		}

		// Token: 0x06003D8D RID: 15757 RVA: 0x0001446C File Offset: 0x0001266C
		private void OnStateChanged()
		{
		}

		// Token: 0x06003D8E RID: 15758 RVA: 0x0001446E File Offset: 0x0001266E
		public void IntervalUpdate()
		{
		}

		// Token: 0x06003D8F RID: 15759 RVA: 0x00014470 File Offset: 0x00012670
		private void TryFetchCurrentEvent()
		{
		}

		// Token: 0x06003D90 RID: 15760 RVA: 0x00014472 File Offset: 0x00012672
		public int GetRemainingSeconds()
		{
			return 0;
		}

		// Token: 0x06003D91 RID: 15761 RVA: 0x00014475 File Offset: 0x00012675
		public bool HasUnseenCompletedStep()
		{
			return false;
		}

		// Token: 0x06003D92 RID: 15762 RVA: 0x00014478 File Offset: 0x00012678
		public Task<bool> Purchase()
		{
			return null;
		}

		// Token: 0x06003D93 RID: 15763 RVA: 0x0001447B File Offset: 0x0001267B
		public void SyncLastSeen()
		{
		}

		// Token: 0x06003D94 RID: 15764 RVA: 0x0001447D File Offset: 0x0001267D
		public void SetPurchased()
		{
		}

		// Token: 0x06003D95 RID: 15765 RVA: 0x0001447F File Offset: 0x0001267F
		public bool IsPurchased()
		{
			return false;
		}

		// Token: 0x06003D96 RID: 15766 RVA: 0x00014482 File Offset: 0x00012682
		public IAPConfigModel GetSegmentedIAPConfigModel()
		{
			return null;
		}

		// Token: 0x06003D97 RID: 15767 RVA: 0x00014485 File Offset: 0x00012685
		public Dictionary<string, IAPConfigModel> GetUniqueIAPConfigModels()
		{
			return null;
		}

		// Token: 0x06003D98 RID: 15768 RVA: 0x00014488 File Offset: 0x00012688
		private Dictionary<string, IAPConfigModel> GetSegmentedIAPs()
		{
			return null;
		}

		// Token: 0x06003D99 RID: 15769 RVA: 0x0001448B File Offset: 0x0001268B
		private void FetchCurrentEvent()
		{
		}

		// Token: 0x06003D9A RID: 15770 RVA: 0x0001448D File Offset: 0x0001268D
		private void TryStartNewEvent(TreasureDrillInfoResponse treasureDrillInfoResponse)
		{
		}

		// Token: 0x06003D9B RID: 15771 RVA: 0x0001448F File Offset: 0x0001268F
		public int GetStep()
		{
			return 0;
		}

		// Token: 0x06003D9C RID: 15772 RVA: 0x00014492 File Offset: 0x00012692
		public void TryIncreaseTaskProgress()
		{
		}

		// Token: 0x06003D9D RID: 15773 RVA: 0x00014494 File Offset: 0x00012694
		public bool ShouldShowAlertView()
		{
			return false;
		}

		// Token: 0x06003D9E RID: 15774 RVA: 0x00029BD4 File Offset: 0x00027DD4
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x06003D9F RID: 15775 RVA: 0x00029BEC File Offset: 0x00027DEC
		private DateTime ConvertToUtc(long time)
		{
			return default(DateTime);
		}

		// Token: 0x06003DA0 RID: 15776 RVA: 0x00014497 File Offset: 0x00012697
		public int GetGrandPrize()
		{
			return 0;
		}

		// Token: 0x06003DA1 RID: 15777 RVA: 0x0001449A File Offset: 0x0001269A
		public bool ShouldForceShowPopup()
		{
			return false;
		}

		// Token: 0x06003DA2 RID: 15778 RVA: 0x0001449D File Offset: 0x0001269D
		public void MarkEventIntroducedEverInLifeTime()
		{
		}

		// Token: 0x06003DA3 RID: 15779 RVA: 0x0001449F File Offset: 0x0001269F
		public bool IsLobbyIconVisible()
		{
			return false;
		}

		// Token: 0x06003DA4 RID: 15780 RVA: 0x000144A2 File Offset: 0x000126A2
		public void ClaimEvent()
		{
		}

		// Token: 0x06003DA5 RID: 15781 RVA: 0x000144A4 File Offset: 0x000126A4
		private bool TryGetClaimableStepsIndexes(out List<int> claimableStepIndex)
		{
			claimableStepIndex = null;
			return false;
		}

		// Token: 0x06003DA6 RID: 15782 RVA: 0x000144AA File Offset: 0x000126AA
		private List<TreasureDrillStepModel> GetClaimableSteps()
		{
			return null;
		}

		// Token: 0x06003DA7 RID: 15783 RVA: 0x000144AD File Offset: 0x000126AD
		private List<TreasureDrillStepModel> GetClaimedSteps()
		{
			return null;
		}

		// Token: 0x06003DA8 RID: 15784 RVA: 0x000144B0 File Offset: 0x000126B0
		private List<TreasureDrillStepModel> GetStepsWithCompletedTask()
		{
			return null;
		}

		// Token: 0x06003DA9 RID: 15785 RVA: 0x000144B3 File Offset: 0x000126B3
		public bool IsLobbyShown()
		{
			return false;
		}

		// Token: 0x06003DAA RID: 15786 RVA: 0x000144B6 File Offset: 0x000126B6
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x0400231E RID: 8990
		private TreasureDrillDataService _dataService;

		// Token: 0x0400231F RID: 8991
		private TreasureDrillStateService _stateService;

		// Token: 0x04002320 RID: 8992
		private TreasureDrillRemoteService _remoteService;

		// Token: 0x04002321 RID: 8993
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04002322 RID: 8994
		private CustomUpdater _customUpdater;

		// Token: 0x04002323 RID: 8995
		private IIntervalUpdate _intervalUpdateImplementation;

		// Token: 0x04002324 RID: 8996
		private RewardService _rewardService;

		// Token: 0x04002325 RID: 8997
		private IAPService _iapService;

		// Token: 0x04002326 RID: 8998
		private readonly LobbyEventsService _lobbyEventsService;
	}
}
