using System;

namespace Modules.Contexts.Home.PermanentLeaderboard.Scripts
{
	// Token: 0x02000752 RID: 1874
	[Serializable]
	public class LeaderboardPlayer
	{
		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06003AD9 RID: 15065 RVA: 0x0001365B File Offset: 0x0001185B
		// (set) Token: 0x06003ADA RID: 15066 RVA: 0x00013663 File Offset: 0x00011863
		public string PublicID { get; set; }

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x06003ADB RID: 15067 RVA: 0x0001366C File Offset: 0x0001186C
		// (set) Token: 0x06003ADC RID: 15068 RVA: 0x00013674 File Offset: 0x00011874
		public string Nickname { get; set; }

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06003ADD RID: 15069 RVA: 0x0001367D File Offset: 0x0001187D
		// (set) Token: 0x06003ADE RID: 15070 RVA: 0x00013685 File Offset: 0x00011885
		public int Score { get; set; }

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x06003ADF RID: 15071 RVA: 0x0001368E File Offset: 0x0001188E
		// (set) Token: 0x06003AE0 RID: 15072 RVA: 0x00013696 File Offset: 0x00011896
		public int Rank { get; set; }

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x06003AE1 RID: 15073 RVA: 0x0001369F File Offset: 0x0001189F
		// (set) Token: 0x06003AE2 RID: 15074 RVA: 0x000136A7 File Offset: 0x000118A7
		public bool IsMe { get; set; }

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x06003AE3 RID: 15075 RVA: 0x000136B0 File Offset: 0x000118B0
		// (set) Token: 0x06003AE4 RID: 15076 RVA: 0x000136B8 File Offset: 0x000118B8
		public string ImageUrl { get; set; }

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x06003AE5 RID: 15077 RVA: 0x000136C1 File Offset: 0x000118C1
		// (set) Token: 0x06003AE6 RID: 15078 RVA: 0x000136C9 File Offset: 0x000118C9
		public string ImageID { get; set; }

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x06003AE7 RID: 15079 RVA: 0x000136D2 File Offset: 0x000118D2
		// (set) Token: 0x06003AE8 RID: 15080 RVA: 0x000136DA File Offset: 0x000118DA
		public string TokenID { get; set; }

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x06003AE9 RID: 15081 RVA: 0x000136E3 File Offset: 0x000118E3
		// (set) Token: 0x06003AEA RID: 15082 RVA: 0x000136EB File Offset: 0x000118EB
		public string FrameId { get; set; }

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x06003AEB RID: 15083 RVA: 0x000136F4 File Offset: 0x000118F4
		// (set) Token: 0x06003AEC RID: 15084 RVA: 0x000136FC File Offset: 0x000118FC
		public string NameStyle { get; set; }

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x06003AED RID: 15085 RVA: 0x00013705 File Offset: 0x00011905
		// (set) Token: 0x06003AEE RID: 15086 RVA: 0x0001370D File Offset: 0x0001190D
		public string TeamName { get; set; }
	}
}
