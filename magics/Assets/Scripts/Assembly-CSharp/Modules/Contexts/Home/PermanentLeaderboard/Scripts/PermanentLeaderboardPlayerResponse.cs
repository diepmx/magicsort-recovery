using System;
using Newtonsoft.Json;

namespace Modules.Contexts.Home.PermanentLeaderboard.Scripts
{
	// Token: 0x02000755 RID: 1877
	public class PermanentLeaderboardPlayerResponse
	{
		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x06003B04 RID: 15108 RVA: 0x0001377B File Offset: 0x0001197B
		// (set) Token: 0x06003B05 RID: 15109 RVA: 0x00013783 File Offset: 0x00011983
		[JsonProperty("pI")]
		public string PublicID { get; set; }

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x06003B06 RID: 15110 RVA: 0x0001378C File Offset: 0x0001198C
		// (set) Token: 0x06003B07 RID: 15111 RVA: 0x00013794 File Offset: 0x00011994
		[JsonProperty("n")]
		public string Nickname { get; set; }

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x06003B08 RID: 15112 RVA: 0x0001379D File Offset: 0x0001199D
		// (set) Token: 0x06003B09 RID: 15113 RVA: 0x000137A5 File Offset: 0x000119A5
		[JsonProperty("s")]
		public int Score { get; set; }

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x06003B0A RID: 15114 RVA: 0x000137AE File Offset: 0x000119AE
		// (set) Token: 0x06003B0B RID: 15115 RVA: 0x000137B6 File Offset: 0x000119B6
		[JsonProperty("r")]
		public int Rank { get; set; }

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x06003B0C RID: 15116 RVA: 0x000137BF File Offset: 0x000119BF
		// (set) Token: 0x06003B0D RID: 15117 RVA: 0x000137C7 File Offset: 0x000119C7
		[JsonProperty("iM")]
		public bool IsMe { get; set; }

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x06003B0E RID: 15118 RVA: 0x000137D0 File Offset: 0x000119D0
		// (set) Token: 0x06003B0F RID: 15119 RVA: 0x000137D8 File Offset: 0x000119D8
		[JsonProperty("iU")]
		public string ImageUrl { get; set; }

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x06003B10 RID: 15120 RVA: 0x000137E1 File Offset: 0x000119E1
		// (set) Token: 0x06003B11 RID: 15121 RVA: 0x000137E9 File Offset: 0x000119E9
		[JsonProperty("iI")]
		public string ImageID { get; set; }

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x06003B12 RID: 15122 RVA: 0x000137F2 File Offset: 0x000119F2
		// (set) Token: 0x06003B13 RID: 15123 RVA: 0x000137FA File Offset: 0x000119FA
		[JsonProperty("Ti")]
		public string TokenID { get; set; }

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x06003B14 RID: 15124 RVA: 0x00013803 File Offset: 0x00011A03
		// (set) Token: 0x06003B15 RID: 15125 RVA: 0x0001380B File Offset: 0x00011A0B
		[JsonProperty("FI")]
		public string FrameID { get; set; }

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x06003B16 RID: 15126 RVA: 0x00013814 File Offset: 0x00011A14
		// (set) Token: 0x06003B17 RID: 15127 RVA: 0x0001381C File Offset: 0x00011A1C
		[JsonProperty("NS")]
		public string NameStyle { get; set; }

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x06003B18 RID: 15128 RVA: 0x00013825 File Offset: 0x00011A25
		// (set) Token: 0x06003B19 RID: 15129 RVA: 0x0001382D File Offset: 0x00011A2D
		[JsonProperty("TN")]
		public string TeamName { get; set; }
	}
}
