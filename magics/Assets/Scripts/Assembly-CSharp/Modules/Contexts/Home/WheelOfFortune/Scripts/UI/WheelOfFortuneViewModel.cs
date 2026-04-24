using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004C1 RID: 1217
	public class WheelOfFortuneViewModel
	{
		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x060022D5 RID: 8917 RVA: 0x0000BC53 File Offset: 0x00009E53
		// (set) Token: 0x060022D6 RID: 8918 RVA: 0x0000BC5B File Offset: 0x00009E5B
		public string TournamentId { get; set; }

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x060022D7 RID: 8919 RVA: 0x0000BC64 File Offset: 0x00009E64
		// (set) Token: 0x060022D8 RID: 8920 RVA: 0x0000BC6C File Offset: 0x00009E6C
		public List<WheelOfFortuneStageModel> Stages { get; set; }

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x060022D9 RID: 8921 RVA: 0x0000BC75 File Offset: 0x00009E75
		// (set) Token: 0x060022DA RID: 8922 RVA: 0x0000BC7D File Offset: 0x00009E7D
		public WheelOfFortuneUserType UserType { get; set; }

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x060022DB RID: 8923 RVA: 0x0000BC86 File Offset: 0x00009E86
		// (set) Token: 0x060022DC RID: 8924 RVA: 0x0000BC8E File Offset: 0x00009E8E
		public int CurrentStageIndex { get; set; }

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x060022DD RID: 8925 RVA: 0x0000BC97 File Offset: 0x00009E97
		// (set) Token: 0x060022DE RID: 8926 RVA: 0x0000BC9F File Offset: 0x00009E9F
		public int CurrentStageProgress { get; set; }

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x060022DF RID: 8927 RVA: 0x0000BCA8 File Offset: 0x00009EA8
		// (set) Token: 0x060022E0 RID: 8928 RVA: 0x0000BCB0 File Offset: 0x00009EB0
		public int CurrentStageMaxProgress { get; set; }

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x060022E1 RID: 8929 RVA: 0x0000BCB9 File Offset: 0x00009EB9
		// (set) Token: 0x060022E2 RID: 8930 RVA: 0x0000BCC1 File Offset: 0x00009EC1
		public int LastSeenStageIndex { get; set; }

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x060022E3 RID: 8931 RVA: 0x0000BCCA File Offset: 0x00009ECA
		// (set) Token: 0x060022E4 RID: 8932 RVA: 0x0000BCD2 File Offset: 0x00009ED2
		public int LastSeenStageProgress { get; set; }

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x060022E5 RID: 8933 RVA: 0x0000BCDB File Offset: 0x00009EDB
		// (set) Token: 0x060022E6 RID: 8934 RVA: 0x0000BCE3 File Offset: 0x00009EE3
		public int LastSeenStageMaxProgress { get; set; }

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x060022E7 RID: 8935 RVA: 0x0000BCEC File Offset: 0x00009EEC
		// (set) Token: 0x060022E8 RID: 8936 RVA: 0x0000BCF4 File Offset: 0x00009EF4
		public List<int> ClaimableStageIndexes { get; set; }

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x060022E9 RID: 8937 RVA: 0x0000BCFD File Offset: 0x00009EFD
		// (set) Token: 0x060022EA RID: 8938 RVA: 0x0000BD05 File Offset: 0x00009F05
		public DateTime EndDate { get; set; }

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x060022EB RID: 8939 RVA: 0x0000BD0E File Offset: 0x00009F0E
		// (set) Token: 0x060022EC RID: 8940 RVA: 0x0000BD16 File Offset: 0x00009F16
		public bool IsProgressed { get; set; }

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x060022ED RID: 8941 RVA: 0x0000BD1F File Offset: 0x00009F1F
		// (set) Token: 0x060022EE RID: 8942 RVA: 0x0000BD27 File Offset: 0x00009F27
		public bool IsStageChanged { get; set; }

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x060022EF RID: 8943 RVA: 0x0000BD30 File Offset: 0x00009F30
		// (set) Token: 0x060022F0 RID: 8944 RVA: 0x0000BD38 File Offset: 0x00009F38
		public int MaxProgress { get; set; }

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x060022F1 RID: 8945 RVA: 0x0000BD41 File Offset: 0x00009F41
		// (set) Token: 0x060022F2 RID: 8946 RVA: 0x0000BD49 File Offset: 0x00009F49
		public int FirstShownStageIndex { get; set; }

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x060022F3 RID: 8947 RVA: 0x0000BD52 File Offset: 0x00009F52
		// (set) Token: 0x060022F4 RID: 8948 RVA: 0x0000BD5A File Offset: 0x00009F5A
		public bool ShouldPlayNextStageAnimationByCollectionReward { get; set; }

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x060022F5 RID: 8949 RVA: 0x0000BD63 File Offset: 0x00009F63
		// (set) Token: 0x060022F6 RID: 8950 RVA: 0x0000BD6B File Offset: 0x00009F6B
		public bool IsClaimed { get; set; }

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x060022F7 RID: 8951 RVA: 0x0000BD74 File Offset: 0x00009F74
		// (set) Token: 0x060022F8 RID: 8952 RVA: 0x0000BD7C File Offset: 0x00009F7C
		public List<WheelOfFortuneStageViewModel> StageViewModels { get; set; }
	}
}
