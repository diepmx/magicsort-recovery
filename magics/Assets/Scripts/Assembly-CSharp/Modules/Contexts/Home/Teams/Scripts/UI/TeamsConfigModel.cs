using System;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200051A RID: 1306
	[Serializable]
	public class TeamsConfigModel
	{
		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06002728 RID: 10024 RVA: 0x0000D341 File Offset: 0x0000B541
		// (set) Token: 0x06002729 RID: 10025 RVA: 0x0000D349 File Offset: 0x0000B549
		public bool IsEnable { get; set; }

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x0600272A RID: 10026 RVA: 0x0000D352 File Offset: 0x0000B552
		// (set) Token: 0x0600272B RID: 10027 RVA: 0x0000D35A File Offset: 0x0000B55A
		public int UnlockLevel { get; set; }

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x0600272C RID: 10028 RVA: 0x0000D363 File Offset: 0x0000B563
		// (set) Token: 0x0600272D RID: 10029 RVA: 0x0000D36B File Offset: 0x0000B56B
		public int TeamCapacity { get; set; }

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x0600272E RID: 10030 RVA: 0x0000D374 File Offset: 0x0000B574
		// (set) Token: 0x0600272F RID: 10031 RVA: 0x0000D37C File Offset: 0x0000B57C
		public int CreateCost { get; set; }

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06002730 RID: 10032 RVA: 0x0000D385 File Offset: 0x0000B585
		// (set) Token: 0x06002731 RID: 10033 RVA: 0x0000D38D File Offset: 0x0000B58D
		public int MaxHelpCount { get; set; }

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06002732 RID: 10034 RVA: 0x0000D396 File Offset: 0x0000B596
		// (set) Token: 0x06002733 RID: 10035 RVA: 0x0000D39E File Offset: 0x0000B59E
		public int DefaultHelpCooldown { get; set; }

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06002734 RID: 10036 RVA: 0x0000D3A7 File Offset: 0x0000B5A7
		// (set) Token: 0x06002735 RID: 10037 RVA: 0x0000D3AF File Offset: 0x0000B5AF
		public int HelpSupportReward { get; set; }

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06002736 RID: 10038 RVA: 0x0000D3B8 File Offset: 0x0000B5B8
		// (set) Token: 0x06002737 RID: 10039 RVA: 0x0000D3C0 File Offset: 0x0000B5C0
		public int MaxColeaderCount { get; set; }
	}
}
