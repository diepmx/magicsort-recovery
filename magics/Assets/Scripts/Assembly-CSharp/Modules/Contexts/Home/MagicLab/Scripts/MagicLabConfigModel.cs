using System;

namespace Modules.Contexts.Home.MagicLab.Scripts
{
	// Token: 0x02000918 RID: 2328
	[Serializable]
	public class MagicLabConfigModel
	{
		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x06004D73 RID: 19827 RVA: 0x0001948F File Offset: 0x0001768F
		// (set) Token: 0x06004D74 RID: 19828 RVA: 0x00019497 File Offset: 0x00017697
		public bool IsEnabled { get; set; }

		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x06004D75 RID: 19829 RVA: 0x000194A0 File Offset: 0x000176A0
		// (set) Token: 0x06004D76 RID: 19830 RVA: 0x000194A8 File Offset: 0x000176A8
		public int EventType { get; set; }

		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x06004D77 RID: 19831 RVA: 0x000194B1 File Offset: 0x000176B1
		// (set) Token: 0x06004D78 RID: 19832 RVA: 0x000194B9 File Offset: 0x000176B9
		public int FirstLevelToShow { get; set; }

		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x06004D79 RID: 19833 RVA: 0x000194C2 File Offset: 0x000176C2
		// (set) Token: 0x06004D7A RID: 19834 RVA: 0x000194CA File Offset: 0x000176CA
		public bool AutoClaimEnabled { get; set; }
	}
}
