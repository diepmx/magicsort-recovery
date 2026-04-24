using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004AE RID: 1198
	public class WheelOfFortuneInfoPopUpArguments : PopUpArguments
	{
		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x0600222E RID: 8750 RVA: 0x0000B9EF File Offset: 0x00009BEF
		// (set) Token: 0x0600222F RID: 8751 RVA: 0x0000B9F7 File Offset: 0x00009BF7
		public WheelOfFortuneInfoPopUpImpressionSource ImpressionSource { get; set; }

		// Token: 0x06002230 RID: 8752 RVA: 0x0000BA00 File Offset: 0x00009C00
		public WheelOfFortuneInfoPopUpArguments(WheelOfFortuneInfoPopUpImpressionSource impressionSource, string name)
		{
		}
	}
}
