using System;

namespace Modules.Contexts.Home.PermanentLeaderboard.Scripts.UI
{
	// Token: 0x0200075F RID: 1887
	public class PermanentLeaderboardPlayerViewModel
	{
		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x06003B66 RID: 15206 RVA: 0x00013936 File Offset: 0x00011B36
		// (set) Token: 0x06003B67 RID: 15207 RVA: 0x0001393E File Offset: 0x00011B3E
		public string PublicID { get; set; }

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x06003B68 RID: 15208 RVA: 0x00013947 File Offset: 0x00011B47
		// (set) Token: 0x06003B69 RID: 15209 RVA: 0x0001394F File Offset: 0x00011B4F
		public string Nickname { get; set; }

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x06003B6A RID: 15210 RVA: 0x00013958 File Offset: 0x00011B58
		// (set) Token: 0x06003B6B RID: 15211 RVA: 0x00013960 File Offset: 0x00011B60
		public int Score { get; set; }

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06003B6C RID: 15212 RVA: 0x00013969 File Offset: 0x00011B69
		// (set) Token: 0x06003B6D RID: 15213 RVA: 0x00013971 File Offset: 0x00011B71
		public int Rank { get; set; }

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x06003B6E RID: 15214 RVA: 0x0001397A File Offset: 0x00011B7A
		// (set) Token: 0x06003B6F RID: 15215 RVA: 0x00013982 File Offset: 0x00011B82
		public bool IsMe { get; set; }

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x06003B70 RID: 15216 RVA: 0x0001398B File Offset: 0x00011B8B
		// (set) Token: 0x06003B71 RID: 15217 RVA: 0x00013993 File Offset: 0x00011B93
		public string ImageUrl { get; set; }

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x06003B72 RID: 15218 RVA: 0x0001399C File Offset: 0x00011B9C
		// (set) Token: 0x06003B73 RID: 15219 RVA: 0x000139A4 File Offset: 0x00011BA4
		public string ImageID { get; set; }

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x06003B74 RID: 15220 RVA: 0x000139AD File Offset: 0x00011BAD
		// (set) Token: 0x06003B75 RID: 15221 RVA: 0x000139B5 File Offset: 0x00011BB5
		public string TokenID { get; set; }

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x06003B76 RID: 15222 RVA: 0x000139BE File Offset: 0x00011BBE
		// (set) Token: 0x06003B77 RID: 15223 RVA: 0x000139C6 File Offset: 0x00011BC6
		public string FrameId { get; set; }

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x06003B78 RID: 15224 RVA: 0x000139CF File Offset: 0x00011BCF
		// (set) Token: 0x06003B79 RID: 15225 RVA: 0x000139D7 File Offset: 0x00011BD7
		public string NameStyleId { get; set; }

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x06003B7A RID: 15226 RVA: 0x000139E0 File Offset: 0x00011BE0
		// (set) Token: 0x06003B7B RID: 15227 RVA: 0x000139E8 File Offset: 0x00011BE8
		public string TeamName { get; set; }

		// Token: 0x06003B7C RID: 15228 RVA: 0x000139F1 File Offset: 0x00011BF1
		public void SetData(LeaderboardPlayer model)
		{
		}

		// Token: 0x06003B7D RID: 15229 RVA: 0x000139F3 File Offset: 0x00011BF3
		public void SetData(string publicId, string nickName, int score, int rank, bool isMe, string imageUrl, string imageId, string tokenId, string frameId, string nameStyleId)
		{
		}
	}
}
