using System;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI
{
	// Token: 0x02000897 RID: 2199
	public class MagicStreakTournamentPopupArguments : PopUpArguments
	{
		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x06004728 RID: 18216 RVA: 0x00017378 File Offset: 0x00015578
		// (set) Token: 0x06004729 RID: 18217 RVA: 0x00017380 File Offset: 0x00015580
		public MagicStreakTournamentPopupStateType MagicStreakTournamentPopupStateType { get; private set; }

		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x0600472A RID: 18218 RVA: 0x00017389 File Offset: 0x00015589
		// (set) Token: 0x0600472B RID: 18219 RVA: 0x00017391 File Offset: 0x00015591
		public MagicStreakTournamentPopupImpressionSource MagicStreakTournamentPopupImpressionSource { get; private set; }

		// Token: 0x0600472C RID: 18220 RVA: 0x0001739A File Offset: 0x0001559A
		public MagicStreakTournamentPopupArguments(MagicStreakTournamentPopupStateType magicStreakTournamentPopupStateType, MagicStreakTournamentPopupImpressionSource magicStreakTournamentPopupImpressionSource)
		{
		}
	}
}
