using System;
using System.Collections.Generic;
using Modules.Contexts.Application.Reward.Scripts;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts
{
	// Token: 0x02000977 RID: 2423
	[Serializable]
	public class JetpackRaceWithStageConfigModel
	{
		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x06005092 RID: 20626 RVA: 0x0001A353 File Offset: 0x00018553
		// (set) Token: 0x06005093 RID: 20627 RVA: 0x0001A35B File Offset: 0x0001855B
		public bool IsEnabled { get; set; }

		// Token: 0x17000EDB RID: 3803
		// (get) Token: 0x06005094 RID: 20628 RVA: 0x0001A364 File Offset: 0x00018564
		// (set) Token: 0x06005095 RID: 20629 RVA: 0x0001A36C File Offset: 0x0001856C
		public int EventType { get; set; }

		// Token: 0x17000EDC RID: 3804
		// (get) Token: 0x06005096 RID: 20630 RVA: 0x0001A375 File Offset: 0x00018575
		// (set) Token: 0x06005097 RID: 20631 RVA: 0x0001A37D File Offset: 0x0001857D
		public int MagicLabEventType { get; set; }

		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x06005098 RID: 20632 RVA: 0x0001A386 File Offset: 0x00018586
		// (set) Token: 0x06005099 RID: 20633 RVA: 0x0001A38E File Offset: 0x0001858E
		public int FirstLevelToShow { get; set; }

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x0600509A RID: 20634 RVA: 0x0001A397 File Offset: 0x00018597
		// (set) Token: 0x0600509B RID: 20635 RVA: 0x0001A39F File Offset: 0x0001859F
		public bool StreakDisabled { get; set; }

		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x0600509C RID: 20636 RVA: 0x0001A3A8 File Offset: 0x000185A8
		// (set) Token: 0x0600509D RID: 20637 RVA: 0x0001A3B0 File Offset: 0x000185B0
		public int LastStageWinLimit { get; set; }

		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x0600509E RID: 20638 RVA: 0x0001A3B9 File Offset: 0x000185B9
		// (set) Token: 0x0600509F RID: 20639 RVA: 0x0001A3C1 File Offset: 0x000185C1
		public bool CloseDisabledInJoinPopup { get; set; }

		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x060050A0 RID: 20640 RVA: 0x0001A3CA File Offset: 0x000185CA
		// (set) Token: 0x060050A1 RID: 20641 RVA: 0x0001A3D2 File Offset: 0x000185D2
		public List<RewardModel> Stage1RewardModels { get; set; }

		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x060050A2 RID: 20642 RVA: 0x0001A3DB File Offset: 0x000185DB
		// (set) Token: 0x060050A3 RID: 20643 RVA: 0x0001A3E3 File Offset: 0x000185E3
		public List<RewardModel> Stage2RewardModels { get; set; }

		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x060050A4 RID: 20644 RVA: 0x0001A3EC File Offset: 0x000185EC
		// (set) Token: 0x060050A5 RID: 20645 RVA: 0x0001A3F4 File Offset: 0x000185F4
		public List<RewardModel> Stage3RewardModels { get; set; }

		// Token: 0x17000EE4 RID: 3812
		// (get) Token: 0x060050A6 RID: 20646 RVA: 0x0001A3FD File Offset: 0x000185FD
		// (set) Token: 0x060050A7 RID: 20647 RVA: 0x0001A405 File Offset: 0x00018605
		public List<RewardModel> Stage1RewardModelsWithCollection { get; set; }

		// Token: 0x17000EE5 RID: 3813
		// (get) Token: 0x060050A8 RID: 20648 RVA: 0x0001A40E File Offset: 0x0001860E
		// (set) Token: 0x060050A9 RID: 20649 RVA: 0x0001A416 File Offset: 0x00018616
		public List<RewardModel> Stage2RewardModelsWithCollection { get; set; }

		// Token: 0x17000EE6 RID: 3814
		// (get) Token: 0x060050AA RID: 20650 RVA: 0x0001A41F File Offset: 0x0001861F
		// (set) Token: 0x060050AB RID: 20651 RVA: 0x0001A427 File Offset: 0x00018627
		public List<RewardModel> Stage3RewardModelsWithCollection { get; set; }
	}
}
