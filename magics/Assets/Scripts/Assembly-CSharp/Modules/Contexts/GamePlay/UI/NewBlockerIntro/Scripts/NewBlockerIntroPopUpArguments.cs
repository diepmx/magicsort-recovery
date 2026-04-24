using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.GamePlay.UI.NewBlockerIntro.Scripts
{
	// Token: 0x020002E7 RID: 743
	public class NewBlockerIntroPopUpArguments : PopUpArguments
	{
		// Token: 0x06000D95 RID: 3477 RVA: 0x00005353 File Offset: 0x00003553
		public NewBlockerIntroPopUpArguments(ItemType itemType)
		{
		}

		// Token: 0x0400068D RID: 1677
		public readonly ItemType ItemType;
	}
}
