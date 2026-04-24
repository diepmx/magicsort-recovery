using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A9E RID: 2718
	public class CollectionThemesPopUpArguments : PopUpArguments
	{
		// Token: 0x17001148 RID: 4424
		// (get) Token: 0x06005C68 RID: 23656 RVA: 0x0001E195 File Offset: 0x0001C395
		// (set) Token: 0x06005C69 RID: 23657 RVA: 0x0001E19D File Offset: 0x0001C39D
		public CollectionThemeData SelectedTheme { get; set; }

		// Token: 0x17001149 RID: 4425
		// (get) Token: 0x06005C6A RID: 23658 RVA: 0x0001E1A6 File Offset: 0x0001C3A6
		// (set) Token: 0x06005C6B RID: 23659 RVA: 0x0001E1AE File Offset: 0x0001C3AE
		public CollectionViewModel ViewModel { get; set; }

		// Token: 0x06005C6C RID: 23660 RVA: 0x0001E1B7 File Offset: 0x0001C3B7
		public CollectionThemesPopUpArguments(CollectionThemeData selectedTheme, CollectionViewModel viewModel)
		{
		}
	}
}
