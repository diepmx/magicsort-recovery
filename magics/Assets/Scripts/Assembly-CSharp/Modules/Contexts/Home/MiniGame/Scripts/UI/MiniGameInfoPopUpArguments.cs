using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.MiniGame.Scripts.UI
{
	// Token: 0x0200084C RID: 2124
	public class MiniGameInfoPopUpArguments : PopUpArguments
	{
		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x06004483 RID: 17539 RVA: 0x0001689B File Offset: 0x00014A9B
		// (set) Token: 0x06004484 RID: 17540 RVA: 0x000168A3 File Offset: 0x00014AA3
		public MiniGameViewModel ViewModel { get; set; }

		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x06004485 RID: 17541 RVA: 0x000168AC File Offset: 0x00014AAC
		// (set) Token: 0x06004486 RID: 17542 RVA: 0x000168B4 File Offset: 0x00014AB4
		public MiniGameInfoPopUpImpressionSource ImpressionSource { get; set; }

		// Token: 0x06004487 RID: 17543 RVA: 0x000168BD File Offset: 0x00014ABD
		public MiniGameInfoPopUpArguments(MiniGameViewModel viewModel, MiniGameInfoPopUpImpressionSource impressionSource)
		{
		}
	}
}
