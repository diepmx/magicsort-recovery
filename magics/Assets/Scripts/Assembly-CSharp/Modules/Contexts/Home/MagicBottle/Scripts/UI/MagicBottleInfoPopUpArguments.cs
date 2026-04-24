using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.MagicBottle.Scripts.UI
{
	// Token: 0x02000948 RID: 2376
	public class MagicBottleInfoPopUpArguments : PopUpArguments
	{
		// Token: 0x17000EBF RID: 3775
		// (get) Token: 0x06004F74 RID: 20340 RVA: 0x00019F01 File Offset: 0x00018101
		// (set) Token: 0x06004F75 RID: 20341 RVA: 0x00019F09 File Offset: 0x00018109
		public MagicBottleInfoPopUpImpressionSource ImpressionSource { get; set; }

		// Token: 0x06004F76 RID: 20342 RVA: 0x00019F12 File Offset: 0x00018112
		public MagicBottleInfoPopUpArguments(MagicBottleInfoPopUpImpressionSource impressionSource)
		{
		}
	}
}
