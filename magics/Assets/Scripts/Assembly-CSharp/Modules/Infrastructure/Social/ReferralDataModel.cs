using System;
using System.Collections.Generic;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000E1 RID: 225
	public class ReferralDataModel
	{
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x000035CB File Offset: 0x000017CB
		// (set) Token: 0x060005E3 RID: 1507 RVA: 0x000035D3 File Offset: 0x000017D3
		public string ReferrerId { get; set; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x000035DC File Offset: 0x000017DC
		// (set) Token: 0x060005E5 RID: 1509 RVA: 0x000035E4 File Offset: 0x000017E4
		public bool ReachedMilestone { get; set; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x000035ED File Offset: 0x000017ED
		// (set) Token: 0x060005E7 RID: 1511 RVA: 0x000035F5 File Offset: 0x000017F5
		public List<string> ClaimedRefRewards { get; set; }
	}
}
