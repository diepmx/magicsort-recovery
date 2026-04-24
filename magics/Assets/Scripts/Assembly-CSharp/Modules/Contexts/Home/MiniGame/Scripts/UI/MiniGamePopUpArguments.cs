using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.MiniGame.Scripts.UI
{
	// Token: 0x02000844 RID: 2116
	public class MiniGamePopUpArguments : PopUpArguments
	{
		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x06004456 RID: 17494 RVA: 0x000167F2 File Offset: 0x000149F2
		// (set) Token: 0x06004457 RID: 17495 RVA: 0x000167FA File Offset: 0x000149FA
		public MiniGamePopUpImpressionSource Source { get; set; }

		// Token: 0x06004458 RID: 17496 RVA: 0x00016803 File Offset: 0x00014A03
		public MiniGamePopUpArguments(MiniGamePopUpImpressionSource source)
		{
		}
	}
}
