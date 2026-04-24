using System;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts
{
	// Token: 0x0200097A RID: 2426
	[Serializable]
	public class JetpackRaceWithStageModel
	{
		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x060050E7 RID: 20711 RVA: 0x0001A624 File Offset: 0x00018824
		// (set) Token: 0x060050E8 RID: 20712 RVA: 0x0001A62C File Offset: 0x0001882C
		public int WinRecord { get; set; }

		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x060050E9 RID: 20713 RVA: 0x0001A635 File Offset: 0x00018835
		// (set) Token: 0x060050EA RID: 20714 RVA: 0x0001A63D File Offset: 0x0001883D
		public JetpackRaceWithStageCacheModel JetpackRaceWithStageCache { get; set; }

		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x060050EB RID: 20715 RVA: 0x0001A646 File Offset: 0x00018846
		// (set) Token: 0x060050EC RID: 20716 RVA: 0x0001A64E File Offset: 0x0001884E
		public int LastStageClaimCount { get; set; }

		// Token: 0x17000F06 RID: 3846
		// (get) Token: 0x060050ED RID: 20717 RVA: 0x0001A657 File Offset: 0x00018857
		// (set) Token: 0x060050EE RID: 20718 RVA: 0x0001A65F File Offset: 0x0001885F
		public bool HasUsedLimitlessLife { get; set; }

		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x060050EF RID: 20719 RVA: 0x0001A668 File Offset: 0x00018868
		// (set) Token: 0x060050F0 RID: 20720 RVA: 0x0001A670 File Offset: 0x00018870
		public bool IsEventIntroducedEverInLifeTime { get; set; }

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x060050F1 RID: 20721 RVA: 0x0001A679 File Offset: 0x00018879
		// (set) Token: 0x060050F2 RID: 20722 RVA: 0x0001A681 File Offset: 0x00018881
		public bool IsStreakDisabledTutorialShowedEverInLifeTime { get; set; }

		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x060050F3 RID: 20723 RVA: 0x0001A68A File Offset: 0x0001888A
		// (set) Token: 0x060050F4 RID: 20724 RVA: 0x0001A692 File Offset: 0x00018892
		public bool IsJoinPopupIntroduced { get; set; }

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x060050F5 RID: 20725 RVA: 0x0001A69B File Offset: 0x0001889B
		// (set) Token: 0x060050F6 RID: 20726 RVA: 0x0001A6A3 File Offset: 0x000188A3
		public long NextRaceFinishTime { get; set; }
	}
}
