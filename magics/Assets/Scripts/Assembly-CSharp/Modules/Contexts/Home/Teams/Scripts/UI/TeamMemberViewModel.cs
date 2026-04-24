using System;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200053A RID: 1338
	[Serializable]
	public class TeamMemberViewModel
	{
		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x0600283A RID: 10298 RVA: 0x0000DB09 File Offset: 0x0000BD09
		// (set) Token: 0x0600283B RID: 10299 RVA: 0x0000DB11 File Offset: 0x0000BD11
		public string Id { get; set; }

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x0600283C RID: 10300 RVA: 0x0000DB1A File Offset: 0x0000BD1A
		// (set) Token: 0x0600283D RID: 10301 RVA: 0x0000DB22 File Offset: 0x0000BD22
		public string Name { get; set; }

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x0600283E RID: 10302 RVA: 0x0000DB2B File Offset: 0x0000BD2B
		// (set) Token: 0x0600283F RID: 10303 RVA: 0x0000DB33 File Offset: 0x0000BD33
		public int Level { get; set; }

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06002840 RID: 10304 RVA: 0x0000DB3C File Offset: 0x0000BD3C
		// (set) Token: 0x06002841 RID: 10305 RVA: 0x0000DB44 File Offset: 0x0000BD44
		public string AvatarUrl { get; set; }

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06002842 RID: 10306 RVA: 0x0000DB4D File Offset: 0x0000BD4D
		// (set) Token: 0x06002843 RID: 10307 RVA: 0x0000DB55 File Offset: 0x0000BD55
		public string AvatarId { get; set; }

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06002844 RID: 10308 RVA: 0x0000DB5E File Offset: 0x0000BD5E
		// (set) Token: 0x06002845 RID: 10309 RVA: 0x0000DB66 File Offset: 0x0000BD66
		public MemberRole MemberRole { get; set; }

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06002846 RID: 10310 RVA: 0x0000DB6F File Offset: 0x0000BD6F
		// (set) Token: 0x06002847 RID: 10311 RVA: 0x0000DB77 File Offset: 0x0000BD77
		public int WeeklyHelp { get; set; }

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06002848 RID: 10312 RVA: 0x0000DB80 File Offset: 0x0000BD80
		// (set) Token: 0x06002849 RID: 10313 RVA: 0x0000DB88 File Offset: 0x0000BD88
		public bool IsMe { get; set; }

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x0600284A RID: 10314 RVA: 0x0000DB91 File Offset: 0x0000BD91
		// (set) Token: 0x0600284B RID: 10315 RVA: 0x0000DB99 File Offset: 0x0000BD99
		public string TokenId { get; set; }

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x0600284C RID: 10316 RVA: 0x0000DBA2 File Offset: 0x0000BDA2
		// (set) Token: 0x0600284D RID: 10317 RVA: 0x0000DBAA File Offset: 0x0000BDAA
		public string FrameId { get; set; }

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x0600284E RID: 10318 RVA: 0x0000DBB3 File Offset: 0x0000BDB3
		// (set) Token: 0x0600284F RID: 10319 RVA: 0x0000DBBB File Offset: 0x0000BDBB
		public string NameStyleId { get; set; }
	}
}
