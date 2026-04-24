using System;
using Modules.Contexts.Home.Store.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts.UI
{
	// Token: 0x02000831 RID: 2097
	public class ChooseOneSpecialOfferPopupArguments : PopUpArguments
	{
		// Token: 0x17000C80 RID: 3200
		// (get) Token: 0x06004366 RID: 17254 RVA: 0x00016398 File Offset: 0x00014598
		// (set) Token: 0x06004367 RID: 17255 RVA: 0x000163A0 File Offset: 0x000145A0
		public ChooseOneSpecialOfferPopupImpressionSource ImpressionSource { get; private set; }

		// Token: 0x06004368 RID: 17256 RVA: 0x000163A9 File Offset: 0x000145A9
		public ChooseOneSpecialOfferPopupArguments(ChooseOneSpecialOfferPopupImpressionSource impressionSource)
		{
		}

		// Token: 0x06004369 RID: 17257 RVA: 0x000163B1 File Offset: 0x000145B1
		public ChooseOneSpecialOfferPopupArguments(StorePopUpSource storePopUpSource)
		{
		}
	}
}
