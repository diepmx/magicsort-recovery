using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts
{
	// Token: 0x02000978 RID: 2424
	[Serializable]
	public class JetpackRaceWithStageCacheModel
	{
		// Token: 0x17000EE7 RID: 3815
		// (get) Token: 0x060050AD RID: 20653 RVA: 0x0001A438 File Offset: 0x00018638
		// (set) Token: 0x060050AE RID: 20654 RVA: 0x0001A440 File Offset: 0x00018640
		public string TournamentId { get; set; }

		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x060050AF RID: 20655 RVA: 0x0001A449 File Offset: 0x00018649
		// (set) Token: 0x060050B0 RID: 20656 RVA: 0x0001A451 File Offset: 0x00018651
		public string LeaderboardId { get; set; }

		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x060050B1 RID: 20657 RVA: 0x0001A45A File Offset: 0x0001865A
		// (set) Token: 0x060050B2 RID: 20658 RVA: 0x0001A462 File Offset: 0x00018662
		public int TournamentType { get; set; }

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x060050B3 RID: 20659 RVA: 0x0001A46B File Offset: 0x0001866B
		// (set) Token: 0x060050B4 RID: 20660 RVA: 0x0001A473 File Offset: 0x00018673
		public long StartTime { get; set; }

		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x060050B5 RID: 20661 RVA: 0x0001A47C File Offset: 0x0001867C
		// (set) Token: 0x060050B6 RID: 20662 RVA: 0x0001A484 File Offset: 0x00018684
		public long FinishTime { get; set; }

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x060050B7 RID: 20663 RVA: 0x0001A48D File Offset: 0x0001868D
		// (set) Token: 0x060050B8 RID: 20664 RVA: 0x0001A495 File Offset: 0x00018695
		public bool IsFinished { get; set; }

		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x060050B9 RID: 20665 RVA: 0x0001A49E File Offset: 0x0001869E
		// (set) Token: 0x060050BA RID: 20666 RVA: 0x0001A4A6 File Offset: 0x000186A6
		public bool IsClaimed { get; set; }

		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x060050BB RID: 20667 RVA: 0x0001A4AF File Offset: 0x000186AF
		// (set) Token: 0x060050BC RID: 20668 RVA: 0x0001A4B7 File Offset: 0x000186B7
		public bool IsClaimedLocally { get; set; }

		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x060050BD RID: 20669 RVA: 0x0001A4C0 File Offset: 0x000186C0
		// (set) Token: 0x060050BE RID: 20670 RVA: 0x0001A4C8 File Offset: 0x000186C8
		public int Score { get; set; }

		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x060050BF RID: 20671 RVA: 0x0001A4D1 File Offset: 0x000186D1
		// (set) Token: 0x060050C0 RID: 20672 RVA: 0x0001A4D9 File Offset: 0x000186D9
		public int MaxScoreReached { get; set; }

		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x060050C1 RID: 20673 RVA: 0x0001A4E2 File Offset: 0x000186E2
		// (set) Token: 0x060050C2 RID: 20674 RVA: 0x0001A4EA File Offset: 0x000186EA
		public int LastSeenScore { get; set; }

		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x060050C3 RID: 20675 RVA: 0x0001A4F3 File Offset: 0x000186F3
		// (set) Token: 0x060050C4 RID: 20676 RVA: 0x0001A4FB File Offset: 0x000186FB
		public int LastSeenBannerScore { get; set; }

		// Token: 0x17000EF3 RID: 3827
		// (get) Token: 0x060050C5 RID: 20677 RVA: 0x0001A504 File Offset: 0x00018704
		// (set) Token: 0x060050C6 RID: 20678 RVA: 0x0001A50C File Offset: 0x0001870C
		public bool IsIntroduced { get; set; }

		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x060050C7 RID: 20679 RVA: 0x0001A515 File Offset: 0x00018715
		// (set) Token: 0x060050C8 RID: 20680 RVA: 0x0001A51D File Offset: 0x0001871D
		public int MaxReachableScore { get; set; }

		// Token: 0x17000EF5 RID: 3829
		// (get) Token: 0x060050C9 RID: 20681 RVA: 0x0001A526 File Offset: 0x00018726
		// (set) Token: 0x060050CA RID: 20682 RVA: 0x0001A52E File Offset: 0x0001872E
		public List<JetpackRaceWithStageUserModel> Players { get; set; }

		// Token: 0x17000EF6 RID: 3830
		// (get) Token: 0x060050CB RID: 20683 RVA: 0x0001A537 File Offset: 0x00018737
		// (set) Token: 0x060050CC RID: 20684 RVA: 0x0001A53F File Offset: 0x0001873F
		public List<JetpackRaceWithStageUserModel> LastSeenPlayers { get; set; }

		// Token: 0x17000EF7 RID: 3831
		// (get) Token: 0x060050CD RID: 20685 RVA: 0x0001A548 File Offset: 0x00018748
		// (set) Token: 0x060050CE RID: 20686 RVA: 0x0001A550 File Offset: 0x00018750
		public List<JetpackRaceWithStageUserModel> LastSeenBannerPlayers { get; set; }

		// Token: 0x17000EF8 RID: 3832
		// (get) Token: 0x060050CF RID: 20687 RVA: 0x0001A559 File Offset: 0x00018759
		// (set) Token: 0x060050D0 RID: 20688 RVA: 0x0001A561 File Offset: 0x00018761
		public int LastScoreBeforeReset { get; set; }

		// Token: 0x17000EF9 RID: 3833
		// (get) Token: 0x060050D1 RID: 20689 RVA: 0x0001A56A File Offset: 0x0001876A
		// (set) Token: 0x060050D2 RID: 20690 RVA: 0x0001A572 File Offset: 0x00018772
		public int CurrentStage { get; set; }

		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x060050D3 RID: 20691 RVA: 0x0001A57B File Offset: 0x0001877B
		// (set) Token: 0x060050D4 RID: 20692 RVA: 0x0001A583 File Offset: 0x00018783
		public int EventType { get; set; }
	}
}
