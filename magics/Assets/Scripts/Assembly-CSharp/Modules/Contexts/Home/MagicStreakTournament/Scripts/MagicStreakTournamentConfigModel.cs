using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts
{
	// Token: 0x0200087A RID: 2170
	[Serializable]
	public class MagicStreakTournamentConfigModel
	{
		// Token: 0x17000CDE RID: 3294
		// (get) Token: 0x060045FA RID: 17914 RVA: 0x00016F1E File Offset: 0x0001511E
		// (set) Token: 0x060045FB RID: 17915 RVA: 0x00016F26 File Offset: 0x00015126
		public bool IsTournamentEnable { get; set; }

		// Token: 0x17000CDF RID: 3295
		// (get) Token: 0x060045FC RID: 17916 RVA: 0x00016F2F File Offset: 0x0001512F
		// (set) Token: 0x060045FD RID: 17917 RVA: 0x00016F37 File Offset: 0x00015137
		public bool IsProgressBarEnable { get; set; }

		// Token: 0x17000CE0 RID: 3296
		// (get) Token: 0x060045FE RID: 17918 RVA: 0x00016F40 File Offset: 0x00015140
		// (set) Token: 0x060045FF RID: 17919 RVA: 0x00016F48 File Offset: 0x00015148
		public int FirstLevelToShow { get; set; }

		// Token: 0x17000CE1 RID: 3297
		// (get) Token: 0x06004600 RID: 17920 RVA: 0x00016F51 File Offset: 0x00015151
		// (set) Token: 0x06004601 RID: 17921 RVA: 0x00016F59 File Offset: 0x00015159
		public int EventType { get; set; }

		// Token: 0x17000CE2 RID: 3298
		// (get) Token: 0x06004602 RID: 17922 RVA: 0x00016F62 File Offset: 0x00015162
		// (set) Token: 0x06004603 RID: 17923 RVA: 0x00016F6A File Offset: 0x0001516A
		public bool IsBannerEnable { get; set; }

		// Token: 0x17000CE3 RID: 3299
		// (get) Token: 0x06004604 RID: 17924 RVA: 0x00016F73 File Offset: 0x00015173
		// (set) Token: 0x06004605 RID: 17925 RVA: 0x00016F7B File Offset: 0x0001517B
		public bool ShouldOpenPopUpAutomaticallyOnRankUp { get; set; }

		// Token: 0x17000CE4 RID: 3300
		// (get) Token: 0x06004606 RID: 17926 RVA: 0x00016F84 File Offset: 0x00015184
		// (set) Token: 0x06004607 RID: 17927 RVA: 0x00016F8C File Offset: 0x0001518C
		public int ShowPopUpIntervalOnRankUp { get; set; }

		// Token: 0x17000CE5 RID: 3301
		// (get) Token: 0x06004608 RID: 17928 RVA: 0x00016F95 File Offset: 0x00015195
		// (set) Token: 0x06004609 RID: 17929 RVA: 0x00016F9D File Offset: 0x0001519D
		public List<int> Multipliers { get; set; }

		// Token: 0x17000CE6 RID: 3302
		// (get) Token: 0x0600460A RID: 17930 RVA: 0x00016FA6 File Offset: 0x000151A6
		// (set) Token: 0x0600460B RID: 17931 RVA: 0x00016FAE File Offset: 0x000151AE
		public TournamentRewards TournamentRewards { get; set; }

		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x0600460C RID: 17932 RVA: 0x00016FB7 File Offset: 0x000151B7
		// (set) Token: 0x0600460D RID: 17933 RVA: 0x00016FBF File Offset: 0x000151BF
		public List<MagicStreakRewardStepModel> ProgressbarRewardSteps { get; set; }
	}
}
