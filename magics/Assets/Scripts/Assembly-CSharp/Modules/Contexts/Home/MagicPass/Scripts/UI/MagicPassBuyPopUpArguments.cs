using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x020008F4 RID: 2292
	public class MagicPassBuyPopUpArguments : PopUpArguments
	{
		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x06004C18 RID: 19480 RVA: 0x00018DE3 File Offset: 0x00016FE3
		// (set) Token: 0x06004C19 RID: 19481 RVA: 0x00018DEB File Offset: 0x00016FEB
		public MagicPassViewModel ViewModel { get; set; }

		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x06004C1A RID: 19482 RVA: 0x00018DF4 File Offset: 0x00016FF4
		// (set) Token: 0x06004C1B RID: 19483 RVA: 0x00018DFC File Offset: 0x00016FFC
		public MagicPassActivationSource ImpressionSource { get; set; }

		// Token: 0x06004C1C RID: 19484 RVA: 0x00018E05 File Offset: 0x00017005
		public MagicPassBuyPopUpArguments(MagicPassViewModel viewModel, MagicPassActivationSource impressionSource)
		{
		}
	}
}
