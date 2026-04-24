using System;
using System.Collections.Generic;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.Collection.Scripts.UI
{
	// Token: 0x02000A8B RID: 2699
	public class CollectionCardReceivedPopUpArguments : PopUpArguments
	{
		// Token: 0x1700113F RID: 4415
		// (get) Token: 0x06005BA8 RID: 23464 RVA: 0x0001DF17 File Offset: 0x0001C117
		// (set) Token: 0x06005BA9 RID: 23465 RVA: 0x0001DF1F File Offset: 0x0001C11F
		public List<CardHelpDataModel> ReceivedCards { get; set; }

		// Token: 0x06005BAA RID: 23466 RVA: 0x0001DF28 File Offset: 0x0001C128
		public CollectionCardReceivedPopUpArguments(List<CardHelpDataModel> receivedCards)
		{
		}
	}
}
