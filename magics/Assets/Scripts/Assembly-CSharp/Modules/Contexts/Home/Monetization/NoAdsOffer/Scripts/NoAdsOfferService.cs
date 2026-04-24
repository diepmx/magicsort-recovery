using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.Home.Monetization.NoAdsOffer.Scripts.UI;
using Modules.Contexts.Home.UI.Common.Scripts.LobbyEventController;
using Modules.Infrastructure.Common.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Monetization.NoAdsOffer.Scripts
{
	// Token: 0x020007E9 RID: 2025
	public class NoAdsOfferService : IService, IInitializable, IDisposable, IIntervalUpdate, IDataInitializable, ILobbyShownService
	{
		// Token: 0x0600408C RID: 16524 RVA: 0x00015366 File Offset: 0x00013566
		public NoAdsOfferService(NoAdsOfferStateService stateService, NoAdsOfferDataService dataService, NoAdsOfferRemoteService remoteService, CustomUpdater customUpdater, RemoteConfigs remoteConfigs, IPlayerService playerService, LobbyEventsService lobbyEventsService)
		{
		}

		// Token: 0x0600408D RID: 16525 RVA: 0x0001536E File Offset: 0x0001356E
		public void Initialize()
		{
		}

		// Token: 0x0600408E RID: 16526 RVA: 0x00015370 File Offset: 0x00013570
		public void Dispose()
		{
		}

		// Token: 0x0600408F RID: 16527 RVA: 0x00015372 File Offset: 0x00013572
		public void IntervalUpdate()
		{
		}

		// Token: 0x06004090 RID: 16528 RVA: 0x00015374 File Offset: 0x00013574
		public void InitializeData()
		{
		}

		// Token: 0x06004091 RID: 16529 RVA: 0x00015376 File Offset: 0x00013576
		public bool CanShowLobbyButton()
		{
			return false;
		}

		// Token: 0x06004092 RID: 16530 RVA: 0x00029D0C File Offset: 0x00027F0C
		public DateTime GetEndDate()
		{
			return default(DateTime);
		}

		// Token: 0x06004093 RID: 16531 RVA: 0x00015379 File Offset: 0x00013579
		public NoAdsOfferViewModel GetViewModel()
		{
			return null;
		}

		// Token: 0x06004094 RID: 16532 RVA: 0x0001537C File Offset: 0x0001357C
		public List<RewardModel> GetRewards()
		{
			return null;
		}

		// Token: 0x06004095 RID: 16533 RVA: 0x0001537F File Offset: 0x0001357F
		private void TryFetchCurrentEvent()
		{
		}

		// Token: 0x06004096 RID: 16534 RVA: 0x00015381 File Offset: 0x00013581
		private void HandleResponse(ApiResponse<NoAdsOfferResponse> apiResponse)
		{
		}

		// Token: 0x06004097 RID: 16535 RVA: 0x00015383 File Offset: 0x00013583
		public bool ShouldForceShowPopup()
		{
			return false;
		}

		// Token: 0x06004098 RID: 16536 RVA: 0x00015386 File Offset: 0x00013586
		public void MarkPopupShown()
		{
		}

		// Token: 0x06004099 RID: 16537 RVA: 0x00015388 File Offset: 0x00013588
		public Dictionary<string, IAPConfigModel> GetUniqueIAPConfigModels()
		{
			return null;
		}

		// Token: 0x0600409A RID: 16538 RVA: 0x0001538B File Offset: 0x0001358B
		public bool TryGetIAPModel(string productId, out IAPConfigModel o)
		{
			o = null;
			return false;
		}

		// Token: 0x0600409B RID: 16539 RVA: 0x00015391 File Offset: 0x00013591
		public bool IsLobbyShown()
		{
			return false;
		}

		// Token: 0x0600409C RID: 16540 RVA: 0x00015394 File Offset: 0x00013594
		public bool IsLobbyGoingToBeShown()
		{
			return false;
		}

		// Token: 0x040024C1 RID: 9409
		private readonly NoAdsOfferStateService _stateService;

		// Token: 0x040024C2 RID: 9410
		private readonly NoAdsOfferDataService _dataService;

		// Token: 0x040024C3 RID: 9411
		private readonly NoAdsOfferRemoteService _remoteService;

		// Token: 0x040024C4 RID: 9412
		private readonly CustomUpdater _customUpdater;

		// Token: 0x040024C5 RID: 9413
		private readonly RemoteConfigs _remoteConfigs;

		// Token: 0x040024C6 RID: 9414
		private readonly IPlayerService _playerService;

		// Token: 0x040024C7 RID: 9415
		private SecondTimer _secondTimer;

		// Token: 0x040024C8 RID: 9416
		private bool _isPopupShownOnce;

		// Token: 0x040024C9 RID: 9417
		private readonly LobbyEventsService _lobbyEventsService;
	}
}
