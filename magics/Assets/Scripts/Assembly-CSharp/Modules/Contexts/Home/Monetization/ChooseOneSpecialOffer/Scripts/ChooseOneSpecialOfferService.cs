using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.Home.UI.Common.Scripts.LobbyEventController;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts
{
	// Token: 0x02000825 RID: 2085
	public class ChooseOneSpecialOfferService : IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable, ILobbyShownService
	{
		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x060042FA RID: 17146 RVA: 0x000161BB File Offset: 0x000143BB
		public ChooseOneSpecialOfferDataService DataService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x060042FB RID: 17147 RVA: 0x000161BE File Offset: 0x000143BE
		public ChooseOneSpecialOfferStateService StateService
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060042FC RID: 17148 RVA: 0x000161C1 File Offset: 0x000143C1
		public ChooseOneSpecialOfferService(CustomUpdater customUpdater, ChooseOneSpecialOfferDataService dataService, ChooseOneSpecialOfferStateService stateService, ChooseOneSpecialOfferRemoteService remoteService, RemoteConfigs remoteConfigs, RewardService rewardService, LobbyEventsService lobbyEventsService)
		{
		}

		// Token: 0x060042FD RID: 17149 RVA: 0x000161C9 File Offset: 0x000143C9
		public void Initialize()
		{
		}

		// Token: 0x060042FE RID: 17150 RVA: 0x000161CB File Offset: 0x000143CB
		public void Dispose()
		{
		}

		// Token: 0x060042FF RID: 17151 RVA: 0x000161CD File Offset: 0x000143CD
		public void IntervalUpdate()
		{
		}

		// Token: 0x06004300 RID: 17152 RVA: 0x000161CF File Offset: 0x000143CF
		public void InitializeData()
		{
		}

		// Token: 0x06004301 RID: 17153 RVA: 0x000161D1 File Offset: 0x000143D1
		public void OnPopupOpened()
		{
		}

		// Token: 0x06004302 RID: 17154 RVA: 0x000161D3 File Offset: 0x000143D3
		public void TryFetchCurrentEvent()
		{
		}

		// Token: 0x06004303 RID: 17155 RVA: 0x000161D5 File Offset: 0x000143D5
		private ChooseOneSpecialOfferRequestModel GetRequestModel()
		{
			return null;
		}

		// Token: 0x06004304 RID: 17156 RVA: 0x000161D8 File Offset: 0x000143D8
		private void HandleChooseOneSpecialOfferResponse(ApiResponse<ChooseOneSpecialOfferResponse> response)
		{
		}

		// Token: 0x06004305 RID: 17157 RVA: 0x000161DA File Offset: 0x000143DA
		private void UpdateAndCacheBackendOfferResponse(ApiResponse<ChooseOneSpecialOfferResponse> response)
		{
		}

		// Token: 0x06004306 RID: 17158 RVA: 0x000161DC File Offset: 0x000143DC
		private void ClearChooseOneSpecialOfferData()
		{
		}

		// Token: 0x06004307 RID: 17159 RVA: 0x000161DE File Offset: 0x000143DE
		private void ScheduleChooseOneSpecialOfferFetch()
		{
		}

		// Token: 0x06004308 RID: 17160 RVA: 0x00029D9C File Offset: 0x00027F9C
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x06004309 RID: 17161 RVA: 0x000161E0 File Offset: 0x000143E0
		public int GetRemainingSeconds()
		{
			return 0;
		}

		// Token: 0x0600430A RID: 17162 RVA: 0x000161E3 File Offset: 0x000143E3
		public Dictionary<string, IAPConfigModel> GetChooseOneSpecialOfferUniqueIAPs()
		{
			return null;
		}

		// Token: 0x0600430B RID: 17163 RVA: 0x000161E6 File Offset: 0x000143E6
		public void ClaimPurchasedChooseOneSpecialOfferRewards(string productId, bool giveRewardsWithoutAnimation)
		{
		}

		// Token: 0x0600430C RID: 17164 RVA: 0x000161E8 File Offset: 0x000143E8
		private List<RewardModel> GetRewardsForProductId(string productId)
		{
			return null;
		}

		// Token: 0x0600430D RID: 17165 RVA: 0x000161EB File Offset: 0x000143EB
		private List<RewardModel> TryGetFallbackRewards(string productId)
		{
			return null;
		}

		// Token: 0x0600430E RID: 17166 RVA: 0x000161EE File Offset: 0x000143EE
		[CanBeNull]
		public IAPConfigModel GetIAPConfigModel(string iapProductId)
		{
			return null;
		}

		// Token: 0x0600430F RID: 17167 RVA: 0x000161F1 File Offset: 0x000143F1
		public bool ShouldForceShowPopup()
		{
			return false;
		}

		// Token: 0x06004310 RID: 17168 RVA: 0x000161F4 File Offset: 0x000143F4
		public string GetEventId()
		{
			return null;
		}

		// Token: 0x06004311 RID: 17169 RVA: 0x000161F7 File Offset: 0x000143F7
		public bool CheckWrongData()
		{
			return false;
		}

		// Token: 0x06004312 RID: 17170 RVA: 0x000161FA File Offset: 0x000143FA
		public int GetDiscountAmount()
		{
			return 0;
		}

		// Token: 0x06004313 RID: 17171 RVA: 0x000161FD File Offset: 0x000143FD
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x06004314 RID: 17172 RVA: 0x00016200 File Offset: 0x00014400
		public int GetPackageIdByProductId(string productId)
		{
			return 0;
		}

		// Token: 0x06004315 RID: 17173 RVA: 0x00016203 File Offset: 0x00014403
		public bool IsLobbyShown()
		{
			return false;
		}

		// Token: 0x06004316 RID: 17174 RVA: 0x00016206 File Offset: 0x00014406
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x0400260E RID: 9742
		private ChooseOneSpecialOfferDataService _dataService;

		// Token: 0x0400260F RID: 9743
		private ChooseOneSpecialOfferStateService _stateService;

		// Token: 0x04002610 RID: 9744
		private ChooseOneSpecialOfferRemoteService _remoteService;

		// Token: 0x04002611 RID: 9745
		private RemoteConfigs _remoteConfigs;

		// Token: 0x04002612 RID: 9746
		private RewardService _rewardService;

		// Token: 0x04002613 RID: 9747
		private CustomUpdater _customUpdater;

		// Token: 0x04002614 RID: 9748
		private SecondTimer _secondTimer;

		// Token: 0x04002615 RID: 9749
		private readonly LobbyEventsService _lobbyEventsService;
	}
}
