using System;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.TeamQuest.Scripts.UI
{
	// Token: 0x020005C4 RID: 1476
	public class TeamQuestStepViewModel
	{
		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06002C9D RID: 11421 RVA: 0x0000EC93 File Offset: 0x0000CE93
		// (set) Token: 0x06002C9E RID: 11422 RVA: 0x0000EC9B File Offset: 0x0000CE9B
		public RewardModel RewardModel { get; set; }

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06002C9F RID: 11423 RVA: 0x0000ECA4 File Offset: 0x0000CEA4
		// (set) Token: 0x06002CA0 RID: 11424 RVA: 0x0000ECAC File Offset: 0x0000CEAC
		public int StepIndex { get; set; }

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06002CA1 RID: 11425 RVA: 0x0000ECB5 File Offset: 0x0000CEB5
		// (set) Token: 0x06002CA2 RID: 11426 RVA: 0x0000ECBD File Offset: 0x0000CEBD
		public bool IsLocked { get; set; }

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06002CA3 RID: 11427 RVA: 0x0000ECC6 File Offset: 0x0000CEC6
		// (set) Token: 0x06002CA4 RID: 11428 RVA: 0x0000ECCE File Offset: 0x0000CECE
		public bool IsClaimed { get; set; }

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06002CA5 RID: 11429 RVA: 0x0000ECD7 File Offset: 0x0000CED7
		// (set) Token: 0x06002CA6 RID: 11430 RVA: 0x0000ECDF File Offset: 0x0000CEDF
		public bool IsClaimable { get; set; }

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06002CA7 RID: 11431 RVA: 0x0000ECE8 File Offset: 0x0000CEE8
		// (set) Token: 0x06002CA8 RID: 11432 RVA: 0x0000ECF0 File Offset: 0x0000CEF0
		public int RequiredTeamScore { get; set; }

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06002CA9 RID: 11433 RVA: 0x0000ECF9 File Offset: 0x0000CEF9
		// (set) Token: 0x06002CAA RID: 11434 RVA: 0x0000ED01 File Offset: 0x0000CF01
		public int PreviousStepRequiredScore { get; set; }

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06002CAB RID: 11435 RVA: 0x0000ED0A File Offset: 0x0000CF0A
		// (set) Token: 0x06002CAC RID: 11436 RVA: 0x0000ED12 File Offset: 0x0000CF12
		public int PreviousAmount { get; set; }

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06002CAD RID: 11437 RVA: 0x0000ED1B File Offset: 0x0000CF1B
		// (set) Token: 0x06002CAE RID: 11438 RVA: 0x0000ED23 File Offset: 0x0000CF23
		public int CurrentAmount { get; set; }

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06002CAF RID: 11439 RVA: 0x0000ED2C File Offset: 0x0000CF2C
		// (set) Token: 0x06002CB0 RID: 11440 RVA: 0x0000ED34 File Offset: 0x0000CF34
		public bool IsClaimableSeen { get; set; }

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06002CB1 RID: 11441 RVA: 0x0000ED3D File Offset: 0x0000CF3D
		// (set) Token: 0x06002CB2 RID: 11442 RVA: 0x0000ED45 File Offset: 0x0000CF45
		public TeamQuestStepChestState ChestState { get; set; }

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06002CB3 RID: 11443 RVA: 0x0000ED4E File Offset: 0x0000CF4E
		// (set) Token: 0x06002CB4 RID: 11444 RVA: 0x0000ED56 File Offset: 0x0000CF56
		public TeamQuestAlertMessageType ToolbarMessageType { get; set; }

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06002CB5 RID: 11445 RVA: 0x0000ED5F File Offset: 0x0000CF5F
		// (set) Token: 0x06002CB6 RID: 11446 RVA: 0x0000ED67 File Offset: 0x0000CF67
		public bool IsCurrentStep { get; set; }
	}
}
