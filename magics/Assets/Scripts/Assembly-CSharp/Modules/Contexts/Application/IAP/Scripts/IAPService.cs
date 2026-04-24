using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Contexts.Home.Common.Scripts;
using Modules.Contexts.Home.MagicPass.Scripts;
using Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts;
using Modules.Contexts.Home.Monetization.EndlessPortal.Scripts;
using Modules.Contexts.Home.Monetization.NoAdsOffer.Scripts;
using Modules.Contexts.Home.Monetization.PawTouchOffer.Scripts;
using Modules.Contexts.Home.Monetization.SpecialOffer.Scripts;
using Modules.Contexts.Home.Monetization.TreasureDrill.Scripts;
using Modules.Contexts.Home.Store.Scripts;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Application.IAP.Scripts
{
	// Token: 0x02000BCC RID: 3020
	public class IAPService : IService, IInitializable, IDisposable, IHomeIdleInterrupter
	{
		// Token: 0x06006865 RID: 26725 RVA: 0x00021CAA File Offset: 0x0001FEAA
		public IAPService(IAPManager iapManager, StoreModelService storeModelService, EndlessPortalService endlessPortalService, SpecialOfferService specialOfferService, PawTouchOfferService pawTouchOfferService, NoAdsOfferService noAdsOfferService, ChooseOneSpecialOfferService chooseOneSpecialOfferService, TreasureDrillService treasureDrillService, MagicPassService magicPassService)
		{
		}

		// Token: 0x06006866 RID: 26726 RVA: 0x00021CB2 File Offset: 0x0001FEB2
		public void Initialize()
		{
		}

		// Token: 0x06006867 RID: 26727 RVA: 0x00021CB4 File Offset: 0x0001FEB4
		public void Dispose()
		{
		}

		// Token: 0x06006868 RID: 26728 RVA: 0x00021CB6 File Offset: 0x0001FEB6
		private void CollectIAPConfigModels()
		{
		}

		// Token: 0x06006869 RID: 26729 RVA: 0x00021CB8 File Offset: 0x0001FEB8
		public bool TryGetIAPModel(string productId, out IAPModel iapModel)
		{
			iapModel = null;
			return false;
		}

		// Token: 0x0600686A RID: 26730 RVA: 0x00021CBE File Offset: 0x0001FEBE
		public bool TryGetDollarEquivalentByProductId(string productId, out float dollarEquivalent)
		{
			dollarEquivalent = 0f;
			return false;
		}

		// Token: 0x0600686B RID: 26731 RVA: 0x00021CC8 File Offset: 0x0001FEC8
		public Task<bool> ProcessPurchase(string productId, IAPOrigin iapOrigin, IAPReason iapReason, IAPContext context, bool giveRewardsWithoutAnimation)
		{
			return null;
		}

		// Token: 0x0600686C RID: 26732 RVA: 0x00021CCB File Offset: 0x0001FECB
		public bool IsInterrupting()
		{
			return false;
		}

		// Token: 0x04003CCC RID: 15564
		private IAPHandler _iAPHandler;

		// Token: 0x04003CCD RID: 15565
		private readonly IAPManager _iapManager;

		// Token: 0x04003CCE RID: 15566
		private readonly StoreModelService _storeModelService;

		// Token: 0x04003CCF RID: 15567
		private readonly EndlessPortalService _endlessPortalService;

		// Token: 0x04003CD0 RID: 15568
		private readonly SpecialOfferService _specialOfferService;

		// Token: 0x04003CD1 RID: 15569
		private readonly PawTouchOfferService _pawTouchOfferService;

		// Token: 0x04003CD2 RID: 15570
		private readonly NoAdsOfferService _noAdsOfferService;

		// Token: 0x04003CD3 RID: 15571
		private readonly ChooseOneSpecialOfferService _chooseOneSpecialOfferService;

		// Token: 0x04003CD4 RID: 15572
		private readonly TreasureDrillService _treasureDrillService;

		// Token: 0x04003CD5 RID: 15573
		private readonly MagicPassService _magicPassService;

		// Token: 0x04003CD6 RID: 15574
		private Dictionary<string, IAPConfigModel> _iapConfigModels;

		// Token: 0x04003CD7 RID: 15575
		private bool _isPurchaseInProgress;
	}
}
