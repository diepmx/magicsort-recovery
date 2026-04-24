using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.TeamQuest.Scripts.UI
{
	// Token: 0x020005C3 RID: 1475
	public class TeamQuestViewModel
	{
		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06002C84 RID: 11396 RVA: 0x0000EBBF File Offset: 0x0000CDBF
		// (set) Token: 0x06002C85 RID: 11397 RVA: 0x0000EBC7 File Offset: 0x0000CDC7
		public DateTime EndDate { get; set; }

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06002C86 RID: 11398 RVA: 0x0000EBD0 File Offset: 0x0000CDD0
		// (set) Token: 0x06002C87 RID: 11399 RVA: 0x0000EBD8 File Offset: 0x0000CDD8
		public List<TeamQuestStepViewModel> StepViewModels { get; set; }

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06002C88 RID: 11400 RVA: 0x0000EBE1 File Offset: 0x0000CDE1
		// (set) Token: 0x06002C89 RID: 11401 RVA: 0x0000EBE9 File Offset: 0x0000CDE9
		public int CurrentStep { get; set; }

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06002C8A RID: 11402 RVA: 0x0000EBF2 File Offset: 0x0000CDF2
		// (set) Token: 0x06002C8B RID: 11403 RVA: 0x0000EBFA File Offset: 0x0000CDFA
		public int TargetStep { get; set; }

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06002C8C RID: 11404 RVA: 0x0000EC03 File Offset: 0x0000CE03
		// (set) Token: 0x06002C8D RID: 11405 RVA: 0x0000EC0B File Offset: 0x0000CE0B
		public int Progress { get; set; }

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06002C8E RID: 11406 RVA: 0x0000EC14 File Offset: 0x0000CE14
		// (set) Token: 0x06002C8F RID: 11407 RVA: 0x0000EC1C File Offset: 0x0000CE1C
		public int LastSeenProgress { get; set; }

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06002C90 RID: 11408 RVA: 0x0000EC25 File Offset: 0x0000CE25
		// (set) Token: 0x06002C91 RID: 11409 RVA: 0x0000EC2D File Offset: 0x0000CE2D
		public bool HasUnseenProgress { get; set; }

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06002C92 RID: 11410 RVA: 0x0000EC36 File Offset: 0x0000CE36
		// (set) Token: 0x06002C93 RID: 11411 RVA: 0x0000EC3E File Offset: 0x0000CE3E
		public bool HasUnseenCompletedStep { get; set; }

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06002C94 RID: 11412 RVA: 0x0000EC47 File Offset: 0x0000CE47
		// (set) Token: 0x06002C95 RID: 11413 RVA: 0x0000EC4F File Offset: 0x0000CE4F
		public bool ShouldShowClaim { get; set; }

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06002C96 RID: 11414 RVA: 0x0000EC58 File Offset: 0x0000CE58
		// (set) Token: 0x06002C97 RID: 11415 RVA: 0x0000EC60 File Offset: 0x0000CE60
		public bool ShouldShowAlert { get; set; }

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06002C98 RID: 11416 RVA: 0x0000EC69 File Offset: 0x0000CE69
		// (set) Token: 0x06002C99 RID: 11417 RVA: 0x0000EC71 File Offset: 0x0000CE71
		public TeamQuestAlertMessageType AlertMessageType { get; set; }

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06002C9A RID: 11418 RVA: 0x0000EC7A File Offset: 0x0000CE7A
		// (set) Token: 0x06002C9B RID: 11419 RVA: 0x0000EC82 File Offset: 0x0000CE82
		public int ClaimableStepCount { get; set; }
	}
}
