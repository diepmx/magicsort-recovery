using System;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000539 RID: 1337
	public class TeamViewModel
	{
		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06002823 RID: 10275 RVA: 0x0000DA46 File Offset: 0x0000BC46
		// (set) Token: 0x06002824 RID: 10276 RVA: 0x0000DA4E File Offset: 0x0000BC4E
		public string Name { get; set; }

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06002825 RID: 10277 RVA: 0x0000DA57 File Offset: 0x0000BC57
		// (set) Token: 0x06002826 RID: 10278 RVA: 0x0000DA5F File Offset: 0x0000BC5F
		public int Badge { get; set; }

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06002827 RID: 10279 RVA: 0x0000DA68 File Offset: 0x0000BC68
		// (set) Token: 0x06002828 RID: 10280 RVA: 0x0000DA70 File Offset: 0x0000BC70
		public string Description { get; set; }

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06002829 RID: 10281 RVA: 0x0000DA79 File Offset: 0x0000BC79
		// (set) Token: 0x0600282A RID: 10282 RVA: 0x0000DA81 File Offset: 0x0000BC81
		public string CountryCode { get; set; }

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x0600282B RID: 10283 RVA: 0x0000DA8A File Offset: 0x0000BC8A
		// (set) Token: 0x0600282C RID: 10284 RVA: 0x0000DA92 File Offset: 0x0000BC92
		public string Id { get; set; }

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x0600282D RID: 10285 RVA: 0x0000DA9B File Offset: 0x0000BC9B
		// (set) Token: 0x0600282E RID: 10286 RVA: 0x0000DAA3 File Offset: 0x0000BCA3
		public int MemberCount { get; set; }

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x0600282F RID: 10287 RVA: 0x0000DAAC File Offset: 0x0000BCAC
		// (set) Token: 0x06002830 RID: 10288 RVA: 0x0000DAB4 File Offset: 0x0000BCB4
		public long Activity { get; set; }

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06002831 RID: 10289 RVA: 0x0000DABD File Offset: 0x0000BCBD
		// (set) Token: 0x06002832 RID: 10290 RVA: 0x0000DAC5 File Offset: 0x0000BCC5
		public bool IsOpen { get; set; }

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06002833 RID: 10291 RVA: 0x0000DACE File Offset: 0x0000BCCE
		// (set) Token: 0x06002834 RID: 10292 RVA: 0x0000DAD6 File Offset: 0x0000BCD6
		public bool HasPendingRequest { get; set; }

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06002835 RID: 10293 RVA: 0x0000DADF File Offset: 0x0000BCDF
		// (set) Token: 0x06002836 RID: 10294 RVA: 0x0000DAE7 File Offset: 0x0000BCE7
		public long TeamScore { get; set; }

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06002837 RID: 10295 RVA: 0x0000DAF0 File Offset: 0x0000BCF0
		// (set) Token: 0x06002838 RID: 10296 RVA: 0x0000DAF8 File Offset: 0x0000BCF8
		public int RequiredLevel { get; set; }
	}
}
