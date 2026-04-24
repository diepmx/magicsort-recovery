using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.MagicBottle.Scripts.UI
{
	// Token: 0x0200094C RID: 2380
	public class MagicBottlePopUpArguments : PopUpArguments
	{
		// Token: 0x17000EC0 RID: 3776
		// (get) Token: 0x06004F8B RID: 20363 RVA: 0x00019F53 File Offset: 0x00018153
		// (set) Token: 0x06004F8C RID: 20364 RVA: 0x00019F5B File Offset: 0x0001815B
		public MagicBottlePopUpImpressionSource ImpressionSource { get; set; }

		// Token: 0x06004F8D RID: 20365 RVA: 0x00019F64 File Offset: 0x00018164
		public MagicBottlePopUpArguments(MagicBottlePopUpImpressionSource impressionSource)
		{
		}
	}
}
