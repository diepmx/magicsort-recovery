using System;
using Modules.Contexts.Application.Inventory.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.GamePlay.Boosters.Scripts
{
	// Token: 0x020003C1 RID: 961
	public class NewBoosterIntroPopUpArguments : PopUpArguments
	{
		// Token: 0x0600157A RID: 5498 RVA: 0x00007825 File Offset: 0x00005A25
		public NewBoosterIntroPopUpArguments(CurrencyType currencyType, bool is3Row)
		{
		}

		// Token: 0x04000B8E RID: 2958
		public readonly CurrencyType boosterCurrencyType;

		// Token: 0x04000B8F RID: 2959
		public readonly bool Is3Row;
	}
}
