using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x020008FD RID: 2301
	public class MagicPassInfoPopUpArguments : PopUpArguments
	{
		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x06004C39 RID: 19513 RVA: 0x00018E86 File Offset: 0x00017086
		// (set) Token: 0x06004C3A RID: 19514 RVA: 0x00018E8E File Offset: 0x0001708E
		public MagicPassViewModel ViewModel { get; set; }

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x06004C3B RID: 19515 RVA: 0x00018E97 File Offset: 0x00017097
		// (set) Token: 0x06004C3C RID: 19516 RVA: 0x00018E9F File Offset: 0x0001709F
		public MagicPassInfoPopUpImpressionSource ImpressionSource { get; set; }

		// Token: 0x06004C3D RID: 19517 RVA: 0x00018EA8 File Offset: 0x000170A8
		public MagicPassInfoPopUpArguments(MagicPassViewModel viewModel, MagicPassInfoPopUpImpressionSource impressionSource)
		{
		}
	}
}
