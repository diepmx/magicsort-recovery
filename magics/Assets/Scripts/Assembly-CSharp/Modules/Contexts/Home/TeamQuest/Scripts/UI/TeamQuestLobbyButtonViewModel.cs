using System;

namespace Modules.Contexts.Home.TeamQuest.Scripts.UI
{
	// Token: 0x020005C5 RID: 1477
	public class TeamQuestLobbyButtonViewModel
	{
		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06002CB8 RID: 11448 RVA: 0x0000ED78 File Offset: 0x0000CF78
		// (set) Token: 0x06002CB9 RID: 11449 RVA: 0x0000ED80 File Offset: 0x0000CF80
		public bool ShouldShow { get; set; }

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06002CBA RID: 11450 RVA: 0x0000ED89 File Offset: 0x0000CF89
		// (set) Token: 0x06002CBB RID: 11451 RVA: 0x0000ED91 File Offset: 0x0000CF91
		public bool ShowAlert { get; set; }

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06002CBC RID: 11452 RVA: 0x0000ED9A File Offset: 0x0000CF9A
		// (set) Token: 0x06002CBD RID: 11453 RVA: 0x0000EDA2 File Offset: 0x0000CFA2
		public int FulfilledStepCount { get; set; }

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06002CBE RID: 11454 RVA: 0x0000EDAB File Offset: 0x0000CFAB
		// (set) Token: 0x06002CBF RID: 11455 RVA: 0x0000EDB3 File Offset: 0x0000CFB3
		public bool ShouldUpdateTimer { get; set; }
	}
}
