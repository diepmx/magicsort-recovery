using System;
using Modules.Contexts.Home.Store.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Monetization.WatchAndWin.Scripts.UI
{
	// Token: 0x02000784 RID: 1924
	public class WatchAndWinPopupArguments : PopUpArguments
	{
		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x06003CC8 RID: 15560 RVA: 0x0001401D File Offset: 0x0001221D
		// (set) Token: 0x06003CC9 RID: 15561 RVA: 0x00014025 File Offset: 0x00012225
		public WatchAndWinPopupImpressionSource ImpressionSource { get; private set; }

		// Token: 0x06003CCA RID: 15562 RVA: 0x0001402E File Offset: 0x0001222E
		public WatchAndWinPopupArguments(WatchAndWinPopupImpressionSource impressionSource)
		{
		}

		// Token: 0x06003CCB RID: 15563 RVA: 0x00014036 File Offset: 0x00012236
		public WatchAndWinPopupArguments(StorePopUpSource storePopUpSource)
		{
		}
	}
}
