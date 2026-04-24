using System;

namespace Modules.Contexts.Home.ChampionsLeague.Services
{
	// Token: 0x02000AE2 RID: 2786
	public class ChampionsLeagueLeaderboardPlayer
	{
		// Token: 0x17001197 RID: 4503
		// (get) Token: 0x06005E51 RID: 24145 RVA: 0x0001EA65 File Offset: 0x0001CC65
		// (set) Token: 0x06005E52 RID: 24146 RVA: 0x0001EA6D File Offset: 0x0001CC6D
		public string UserPublicID { get; set; }

		// Token: 0x17001198 RID: 4504
		// (get) Token: 0x06005E53 RID: 24147 RVA: 0x0001EA76 File Offset: 0x0001CC76
		// (set) Token: 0x06005E54 RID: 24148 RVA: 0x0001EA7E File Offset: 0x0001CC7E
		public string NickName { get; set; }

		// Token: 0x17001199 RID: 4505
		// (get) Token: 0x06005E55 RID: 24149 RVA: 0x0001EA87 File Offset: 0x0001CC87
		// (set) Token: 0x06005E56 RID: 24150 RVA: 0x0001EA8F File Offset: 0x0001CC8F
		public long Score { get; set; }

		// Token: 0x1700119A RID: 4506
		// (get) Token: 0x06005E57 RID: 24151 RVA: 0x0001EA98 File Offset: 0x0001CC98
		// (set) Token: 0x06005E58 RID: 24152 RVA: 0x0001EAA0 File Offset: 0x0001CCA0
		public long Rank { get; set; }

		// Token: 0x1700119B RID: 4507
		// (get) Token: 0x06005E59 RID: 24153 RVA: 0x0001EAA9 File Offset: 0x0001CCA9
		// (set) Token: 0x06005E5A RID: 24154 RVA: 0x0001EAB1 File Offset: 0x0001CCB1
		public bool IsBot { get; set; }

		// Token: 0x1700119C RID: 4508
		// (get) Token: 0x06005E5B RID: 24155 RVA: 0x0001EABA File Offset: 0x0001CCBA
		// (set) Token: 0x06005E5C RID: 24156 RVA: 0x0001EAC2 File Offset: 0x0001CCC2
		public bool IsMe { get; set; }

		// Token: 0x1700119D RID: 4509
		// (get) Token: 0x06005E5D RID: 24157 RVA: 0x0001EACB File Offset: 0x0001CCCB
		// (set) Token: 0x06005E5E RID: 24158 RVA: 0x0001EAD3 File Offset: 0x0001CCD3
		public string ImageUrl { get; set; }

		// Token: 0x1700119E RID: 4510
		// (get) Token: 0x06005E5F RID: 24159 RVA: 0x0001EADC File Offset: 0x0001CCDC
		// (set) Token: 0x06005E60 RID: 24160 RVA: 0x0001EAE4 File Offset: 0x0001CCE4
		public string ImageID { get; set; }

		// Token: 0x1700119F RID: 4511
		// (get) Token: 0x06005E61 RID: 24161 RVA: 0x0001EAED File Offset: 0x0001CCED
		// (set) Token: 0x06005E62 RID: 24162 RVA: 0x0001EAF5 File Offset: 0x0001CCF5
		public string TokenID { get; set; }

		// Token: 0x170011A0 RID: 4512
		// (get) Token: 0x06005E63 RID: 24163 RVA: 0x0001EAFE File Offset: 0x0001CCFE
		// (set) Token: 0x06005E64 RID: 24164 RVA: 0x0001EB06 File Offset: 0x0001CD06
		public string FrameID { get; set; }

		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x06005E65 RID: 24165 RVA: 0x0001EB0F File Offset: 0x0001CD0F
		// (set) Token: 0x06005E66 RID: 24166 RVA: 0x0001EB17 File Offset: 0x0001CD17
		public string NameStyle { get; set; }

		// Token: 0x170011A2 RID: 4514
		// (get) Token: 0x06005E67 RID: 24167 RVA: 0x0001EB20 File Offset: 0x0001CD20
		// (set) Token: 0x06005E68 RID: 24168 RVA: 0x0001EB28 File Offset: 0x0001CD28
		public bool IsInDemote { get; set; }

		// Token: 0x170011A3 RID: 4515
		// (get) Token: 0x06005E69 RID: 24169 RVA: 0x0001EB31 File Offset: 0x0001CD31
		// (set) Token: 0x06005E6A RID: 24170 RVA: 0x0001EB39 File Offset: 0x0001CD39
		public bool IsInPromote { get; set; }

		// Token: 0x170011A4 RID: 4516
		// (get) Token: 0x06005E6B RID: 24171 RVA: 0x0001EB42 File Offset: 0x0001CD42
		// (set) Token: 0x06005E6C RID: 24172 RVA: 0x0001EB4A File Offset: 0x0001CD4A
		public string TeamName { get; set; }
	}
}
