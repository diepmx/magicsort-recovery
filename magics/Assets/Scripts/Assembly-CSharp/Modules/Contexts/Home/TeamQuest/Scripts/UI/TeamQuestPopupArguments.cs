using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.TeamQuest.Scripts.UI
{
	// Token: 0x020005BE RID: 1470
	public class TeamQuestPopupArguments : PopUpArguments
	{
		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06002C67 RID: 11367 RVA: 0x0000EB60 File Offset: 0x0000CD60
		// (set) Token: 0x06002C68 RID: 11368 RVA: 0x0000EB68 File Offset: 0x0000CD68
		public TeamQuestPopUpImpressionSource Source { get; set; }

		// Token: 0x06002C69 RID: 11369 RVA: 0x0000EB71 File Offset: 0x0000CD71
		public TeamQuestPopupArguments(TeamQuestPopupStateType popupStateType, TeamQuestPopUpImpressionSource source)
		{
		}
	}
}
