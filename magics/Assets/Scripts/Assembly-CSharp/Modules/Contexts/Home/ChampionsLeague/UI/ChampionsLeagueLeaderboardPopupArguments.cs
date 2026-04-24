using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AC6 RID: 2758
	public class ChampionsLeagueLeaderboardPopupArguments : PopUpArguments
	{
		// Token: 0x17001175 RID: 4469
		// (get) Token: 0x06005D65 RID: 23909 RVA: 0x0001E67E File Offset: 0x0001C87E
		public bool ShouldForceShowIncreaseProgressAnimation { get; }

		// Token: 0x06005D66 RID: 23910 RVA: 0x0001E686 File Offset: 0x0001C886
		public ChampionsLeagueLeaderboardPopupArguments(bool shouldForceShowIncreaseProgressAnimation)
		{
		}
	}
}
