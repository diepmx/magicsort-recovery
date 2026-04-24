using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.TeamQuest.Scripts.UI
{
	// Token: 0x020005B8 RID: 1464
	public class TeamQuestInfoPopupArguments : PopUpArguments
	{
		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06002C41 RID: 11329 RVA: 0x0000EADB File Offset: 0x0000CCDB
		// (set) Token: 0x06002C42 RID: 11330 RVA: 0x0000EAE3 File Offset: 0x0000CCE3
		public TeamQuestInfoPopupImpressionSource Source { get; set; }

		// Token: 0x06002C43 RID: 11331 RVA: 0x0000EAEC File Offset: 0x0000CCEC
		public TeamQuestInfoPopupArguments(TeamQuestInfoPopupImpressionSource source)
		{
		}
	}
}
