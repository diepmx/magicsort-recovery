using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x020008F9 RID: 2297
	public class MagicPassFinishedPopUpArguments : PopUpArguments
	{
		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x06004C2E RID: 19502 RVA: 0x00018E4E File Offset: 0x0001704E
		// (set) Token: 0x06004C2F RID: 19503 RVA: 0x00018E56 File Offset: 0x00017056
		public MagicPassViewModel ViewModel { get; set; }

		// Token: 0x06004C30 RID: 19504 RVA: 0x00018E5F File Offset: 0x0001705F
		public MagicPassFinishedPopUpArguments(MagicPassViewModel viewModel)
		{
		}
	}
}
