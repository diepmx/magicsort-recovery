using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Home.Store.Scripts;

namespace Modules.Contexts.Home.Monetization.NoAdsOffer.Scripts
{
	// Token: 0x020007EC RID: 2028
	public class NoAdsOfferStateService
	{
		// Token: 0x0600409E RID: 16542 RVA: 0x0001539F File Offset: 0x0001359F
		public NoAdsOfferStateService(RemoteConfigs remoteConfigs, IPlayerService playerService, NoAdsOfferDataService noAdsOfferDataService, InAppPurchaseHistoryService inAppPurchaseHistoryService)
		{
		}

		// Token: 0x0600409F RID: 16543 RVA: 0x00029D24 File Offset: 0x00027F24
		private NoAdsOfferState GetState()
		{
			return NoAdsOfferState.Disabled;
		}

		// Token: 0x060040A0 RID: 16544 RVA: 0x000153A7 File Offset: 0x000135A7
		public bool CanShowLobbyButton()
		{
			return false;
		}

		// Token: 0x060040A1 RID: 16545 RVA: 0x000153AA File Offset: 0x000135AA
		public bool CanShowPopup()
		{
			return false;
		}

		// Token: 0x060040A2 RID: 16546 RVA: 0x000153AD File Offset: 0x000135AD
		public bool ShouldSendGetRequest()
		{
			return false;
		}

		// Token: 0x040024D2 RID: 9426
		private readonly IPlayerService _playerService;

		// Token: 0x040024D3 RID: 9427
		private readonly NoAdsOfferDataService _noAdsOfferDataService;

		// Token: 0x040024D4 RID: 9428
		private readonly InAppPurchaseHistoryService _inAppPurchaseHistoryService;

		// Token: 0x040024D5 RID: 9429
		private readonly RemoteConfigs _remoteConfigs;
	}
}
