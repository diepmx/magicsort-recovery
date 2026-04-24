using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.UI
{
	// Token: 0x020007A4 RID: 1956
	public class TreasureDrillPopupArguments : PopUpArguments
	{
		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x06003E39 RID: 15929 RVA: 0x000147AE File Offset: 0x000129AE
		// (set) Token: 0x06003E3A RID: 15930 RVA: 0x000147B6 File Offset: 0x000129B6
		public TreasureDrillPopupImpressionSource ImpressionSource { get; private set; }

		// Token: 0x06003E3B RID: 15931 RVA: 0x000147BF File Offset: 0x000129BF
		public TreasureDrillPopupArguments(TreasureDrillPopupImpressionSource impressionSource)
		{
		}
	}
}
