using System;

namespace Modules.Contexts.Application.RemoteConfig.Scripts
{
	// Token: 0x02000BE8 RID: 3048
	public class PlayOnConfigModel
	{
		// Token: 0x170013F7 RID: 5111
		// (get) Token: 0x0600695F RID: 26975 RVA: 0x00022307 File Offset: 0x00020507
		// (set) Token: 0x06006960 RID: 26976 RVA: 0x0002230F File Offset: 0x0002050F
		public PlayOnType PlayOnType { get; set; }

		// Token: 0x170013F8 RID: 5112
		// (get) Token: 0x06006961 RID: 26977 RVA: 0x00022318 File Offset: 0x00020518
		// (set) Token: 0x06006962 RID: 26978 RVA: 0x00022320 File Offset: 0x00020520
		public int Price { get; set; }
	}
}
