using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x0200090E RID: 2318
	public class MagicPassViewModel
	{
		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x06004CF0 RID: 19696 RVA: 0x000190F8 File Offset: 0x000172F8
		// (set) Token: 0x06004CF1 RID: 19697 RVA: 0x00019100 File Offset: 0x00017300
		public List<MagicPassStepModel> Steps { get; set; }

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x06004CF2 RID: 19698 RVA: 0x00019109 File Offset: 0x00017309
		// (set) Token: 0x06004CF3 RID: 19699 RVA: 0x00019111 File Offset: 0x00017311
		public int CurrentStep { get; set; }

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x06004CF4 RID: 19700 RVA: 0x0001911A File Offset: 0x0001731A
		// (set) Token: 0x06004CF5 RID: 19701 RVA: 0x00019122 File Offset: 0x00017322
		public int CurrentStepProgress { get; set; }

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x06004CF6 RID: 19702 RVA: 0x0001912B File Offset: 0x0001732B
		// (set) Token: 0x06004CF7 RID: 19703 RVA: 0x00019133 File Offset: 0x00017333
		public int CurrentStepMaxProgress { get; set; }

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x06004CF8 RID: 19704 RVA: 0x0001913C File Offset: 0x0001733C
		// (set) Token: 0x06004CF9 RID: 19705 RVA: 0x00019144 File Offset: 0x00017344
		public MagicPassStepModel CurrentStepModel { get; set; }

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x06004CFA RID: 19706 RVA: 0x0001914D File Offset: 0x0001734D
		// (set) Token: 0x06004CFB RID: 19707 RVA: 0x00019155 File Offset: 0x00017355
		public bool AllDefaultStepsCompleted { get; set; }

		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x06004CFC RID: 19708 RVA: 0x0001915E File Offset: 0x0001735E
		// (set) Token: 0x06004CFD RID: 19709 RVA: 0x00019166 File Offset: 0x00017366
		public int LastSeenStep { get; set; }

		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x06004CFE RID: 19710 RVA: 0x0001916F File Offset: 0x0001736F
		// (set) Token: 0x06004CFF RID: 19711 RVA: 0x00019177 File Offset: 0x00017377
		public int LastSeenStepProgress { get; set; }

		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x06004D00 RID: 19712 RVA: 0x00019180 File Offset: 0x00017380
		// (set) Token: 0x06004D01 RID: 19713 RVA: 0x00019188 File Offset: 0x00017388
		public int LastSeenStepMaxProgress { get; set; }

		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x06004D02 RID: 19714 RVA: 0x00019191 File Offset: 0x00017391
		// (set) Token: 0x06004D03 RID: 19715 RVA: 0x00019199 File Offset: 0x00017399
		public MagicPassStepModel LastSeenStepModel { get; set; }

		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x06004D04 RID: 19716 RVA: 0x000191A2 File Offset: 0x000173A2
		// (set) Token: 0x06004D05 RID: 19717 RVA: 0x000191AA File Offset: 0x000173AA
		public bool AllLastSeenDefaultStepsCompleted { get; set; }

		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x06004D06 RID: 19718 RVA: 0x000191B3 File Offset: 0x000173B3
		// (set) Token: 0x06004D07 RID: 19719 RVA: 0x000191BB File Offset: 0x000173BB
		public int VaultStepsCount { get; set; }

		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x06004D08 RID: 19720 RVA: 0x000191C4 File Offset: 0x000173C4
		// (set) Token: 0x06004D09 RID: 19721 RVA: 0x000191CC File Offset: 0x000173CC
		public int VaultStepKeyCount { get; set; }

		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x06004D0A RID: 19722 RVA: 0x000191D5 File Offset: 0x000173D5
		// (set) Token: 0x06004D0B RID: 19723 RVA: 0x000191DD File Offset: 0x000173DD
		public int VaultStepCoinAmount { get; set; }

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x06004D0C RID: 19724 RVA: 0x000191E6 File Offset: 0x000173E6
		// (set) Token: 0x06004D0D RID: 19725 RVA: 0x000191EE File Offset: 0x000173EE
		public int MaxVaultCoinAmount { get; set; }

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x06004D0E RID: 19726 RVA: 0x000191F7 File Offset: 0x000173F7
		// (set) Token: 0x06004D0F RID: 19727 RVA: 0x000191FF File Offset: 0x000173FF
		public int CurrentVaultCoinAmount { get; set; }

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x06004D10 RID: 19728 RVA: 0x00019208 File Offset: 0x00017408
		// (set) Token: 0x06004D11 RID: 19729 RVA: 0x00019210 File Offset: 0x00017410
		public bool AllVaultStepsCompleted { get; set; }

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x06004D12 RID: 19730 RVA: 0x00019219 File Offset: 0x00017419
		// (set) Token: 0x06004D13 RID: 19731 RVA: 0x00019221 File Offset: 0x00017421
		public int LastSeenVaultCoinAmount { get; set; }

		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x06004D14 RID: 19732 RVA: 0x0001922A File Offset: 0x0001742A
		// (set) Token: 0x06004D15 RID: 19733 RVA: 0x00019232 File Offset: 0x00017432
		public bool AllLastSeenVaultStepsCompleted { get; set; }

		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x06004D16 RID: 19734 RVA: 0x0001923B File Offset: 0x0001743B
		// (set) Token: 0x06004D17 RID: 19735 RVA: 0x00019243 File Offset: 0x00017443
		public List<MagicPassRewardElementViewModel> RewardElementViews { get; set; }

		// Token: 0x17000E2E RID: 3630
		// (get) Token: 0x06004D18 RID: 19736 RVA: 0x0001924C File Offset: 0x0001744C
		// (set) Token: 0x06004D19 RID: 19737 RVA: 0x00019254 File Offset: 0x00017454
		public IAPConfigModel IAPConfigModel { get; set; }

		// Token: 0x17000E2F RID: 3631
		// (get) Token: 0x06004D1A RID: 19738 RVA: 0x0001925D File Offset: 0x0001745D
		// (set) Token: 0x06004D1B RID: 19739 RVA: 0x00019265 File Offset: 0x00017465
		public DateTime EndDate { get; set; }

		// Token: 0x17000E30 RID: 3632
		// (get) Token: 0x06004D1C RID: 19740 RVA: 0x0001926E File Offset: 0x0001746E
		// (set) Token: 0x06004D1D RID: 19741 RVA: 0x00019276 File Offset: 0x00017476
		public bool IsPassActivated { get; set; }

		// Token: 0x17000E31 RID: 3633
		// (get) Token: 0x06004D1E RID: 19742 RVA: 0x0001927F File Offset: 0x0001747F
		// (set) Token: 0x06004D1F RID: 19743 RVA: 0x00019287 File Offset: 0x00017487
		public bool IsKeyCountIncreased { get; set; }

		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x06004D20 RID: 19744 RVA: 0x00019290 File Offset: 0x00017490
		// (set) Token: 0x06004D21 RID: 19745 RVA: 0x00019298 File Offset: 0x00017498
		public bool IsStepIncreased { get; set; }

		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x06004D22 RID: 19746 RVA: 0x000192A1 File Offset: 0x000174A1
		// (set) Token: 0x06004D23 RID: 19747 RVA: 0x000192A9 File Offset: 0x000174A9
		public int NormalLevelKeyCount { get; set; }

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x06004D24 RID: 19748 RVA: 0x000192B2 File Offset: 0x000174B2
		// (set) Token: 0x06004D25 RID: 19749 RVA: 0x000192BA File Offset: 0x000174BA
		public int HardLevelKeyCount { get; set; }

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x06004D26 RID: 19750 RVA: 0x000192C3 File Offset: 0x000174C3
		// (set) Token: 0x06004D27 RID: 19751 RVA: 0x000192CB File Offset: 0x000174CB
		public int SuperHardLevelKeyCount { get; set; }

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x06004D28 RID: 19752 RVA: 0x000192D4 File Offset: 0x000174D4
		public int ClampedCurrentStep
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x06004D29 RID: 19753 RVA: 0x000192D7 File Offset: 0x000174D7
		public int ClampedLastSeenStep
		{
			get
			{
				return 0;
			}
		}
	}
}
