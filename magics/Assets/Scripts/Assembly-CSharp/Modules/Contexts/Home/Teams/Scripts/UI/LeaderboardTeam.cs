using System;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200051B RID: 1307
	[Serializable]
	public class LeaderboardTeam
	{
		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06002739 RID: 10041 RVA: 0x0000D3D1 File Offset: 0x0000B5D1
		// (set) Token: 0x0600273A RID: 10042 RVA: 0x0000D3D9 File Offset: 0x0000B5D9
		public string Id { get; set; }

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x0600273B RID: 10043 RVA: 0x0000D3E2 File Offset: 0x0000B5E2
		// (set) Token: 0x0600273C RID: 10044 RVA: 0x0000D3EA File Offset: 0x0000B5EA
		public string Name { get; set; }

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x0600273D RID: 10045 RVA: 0x0000D3F3 File Offset: 0x0000B5F3
		// (set) Token: 0x0600273E RID: 10046 RVA: 0x0000D3FB File Offset: 0x0000B5FB
		public int MemberCount { get; set; }

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x0600273F RID: 10047 RVA: 0x0000D404 File Offset: 0x0000B604
		// (set) Token: 0x06002740 RID: 10048 RVA: 0x0000D40C File Offset: 0x0000B60C
		public long TeamScore { get; set; }

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06002741 RID: 10049 RVA: 0x0000D415 File Offset: 0x0000B615
		// (set) Token: 0x06002742 RID: 10050 RVA: 0x0000D41D File Offset: 0x0000B61D
		public int BadgeId { get; set; }
	}
}
