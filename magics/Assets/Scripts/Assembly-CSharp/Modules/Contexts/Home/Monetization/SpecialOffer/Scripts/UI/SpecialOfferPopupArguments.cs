using System;
using Modules.Contexts.Home.Store.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts.UI
{
	// Token: 0x020007D8 RID: 2008
	public class SpecialOfferPopupArguments : PopUpArguments
	{
		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x06004026 RID: 16422 RVA: 0x00015181 File Offset: 0x00013381
		// (set) Token: 0x06004027 RID: 16423 RVA: 0x00015189 File Offset: 0x00013389
		public SpecialOfferPopupImpressionSource ImpressionSource { get; private set; }

		// Token: 0x06004028 RID: 16424 RVA: 0x00015192 File Offset: 0x00013392
		public SpecialOfferPopupArguments(SpecialOfferPopupImpressionSource impressionSource, SpecialOfferThemeTpye themeType)
		{
		}

		// Token: 0x06004029 RID: 16425 RVA: 0x0001519A File Offset: 0x0001339A
		public SpecialOfferPopupArguments(StorePopUpSource storePopUpSource, SpecialOfferThemeTpye themeType)
		{
		}

		// Token: 0x0600402A RID: 16426 RVA: 0x000151A2 File Offset: 0x000133A2
		private static string GetPopupNameByThemeType(SpecialOfferThemeTpye themeType)
		{
			return null;
		}
	}
}
