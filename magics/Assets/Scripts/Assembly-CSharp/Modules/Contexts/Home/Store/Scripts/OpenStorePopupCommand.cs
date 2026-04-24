using System;
using System.Threading.Tasks;
using Modules.Contexts.Home.Monetization.SpecialOffer.Scripts;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x0200061F RID: 1567
	public class OpenStorePopupCommand : ICommand
	{
		// Token: 0x06002F22 RID: 12066 RVA: 0x0000F8D3 File Offset: 0x0000DAD3
		public OpenStorePopupCommand(StorePopUpArguments storePopUpArguments)
		{
		}

		// Token: 0x06002F23 RID: 12067 RVA: 0x0000F8DB File Offset: 0x0000DADB
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06002F24 RID: 12068 RVA: 0x0000F8DE File Offset: 0x0000DADE
		private Task OpenStorePopUpAsync()
		{
			return null;
		}

		// Token: 0x06002F25 RID: 12069 RVA: 0x0000F8E1 File Offset: 0x0000DAE1
		public void Dispose()
		{
		}

		// Token: 0x04001AA8 RID: 6824
		private StorePopUpArguments _storePopUpArguments;

		// Token: 0x04001AA9 RID: 6825
		private IPopUpService _popUpService;

		// Token: 0x04001AAA RID: 6826
		private SpecialOfferService _specialOfferService;

		// Token: 0x04001AAB RID: 6827
		private InAppPurchaseHistoryService _inAppPurchaseHistoryService;
	}
}
