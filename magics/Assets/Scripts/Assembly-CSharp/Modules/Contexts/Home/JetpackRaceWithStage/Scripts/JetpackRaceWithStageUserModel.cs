using System;

namespace Modules.Contexts.Home.JetpackRaceWithStage.Scripts
{
	// Token: 0x02000979 RID: 2425
	[Serializable]
	public class JetpackRaceWithStageUserModel
	{
		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x060050D6 RID: 20694 RVA: 0x0001A594 File Offset: 0x00018794
		// (set) Token: 0x060050D7 RID: 20695 RVA: 0x0001A59C File Offset: 0x0001879C
		public string PublicID { get; set; }

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x060050D8 RID: 20696 RVA: 0x0001A5A5 File Offset: 0x000187A5
		// (set) Token: 0x060050D9 RID: 20697 RVA: 0x0001A5AD File Offset: 0x000187AD
		public string Nickname { get; set; }

		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x060050DA RID: 20698 RVA: 0x0001A5B6 File Offset: 0x000187B6
		// (set) Token: 0x060050DB RID: 20699 RVA: 0x0001A5BE File Offset: 0x000187BE
		public int Score { get; set; }

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x060050DC RID: 20700 RVA: 0x0001A5C7 File Offset: 0x000187C7
		// (set) Token: 0x060050DD RID: 20701 RVA: 0x0001A5CF File Offset: 0x000187CF
		public int Rank { get; set; }

		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x060050DE RID: 20702 RVA: 0x0001A5D8 File Offset: 0x000187D8
		// (set) Token: 0x060050DF RID: 20703 RVA: 0x0001A5E0 File Offset: 0x000187E0
		public bool IsMe { get; set; }

		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x060050E0 RID: 20704 RVA: 0x0001A5E9 File Offset: 0x000187E9
		// (set) Token: 0x060050E1 RID: 20705 RVA: 0x0001A5F1 File Offset: 0x000187F1
		public bool IsBot { get; set; }

		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x060050E2 RID: 20706 RVA: 0x0001A5FA File Offset: 0x000187FA
		// (set) Token: 0x060050E3 RID: 20707 RVA: 0x0001A602 File Offset: 0x00018802
		public string ImageUrl { get; set; }

		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x060050E4 RID: 20708 RVA: 0x0001A60B File Offset: 0x0001880B
		// (set) Token: 0x060050E5 RID: 20709 RVA: 0x0001A613 File Offset: 0x00018813
		public string ImageID { get; set; }
	}
}
