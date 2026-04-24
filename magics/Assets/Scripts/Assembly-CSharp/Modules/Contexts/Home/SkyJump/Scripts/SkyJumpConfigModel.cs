using System;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006A3 RID: 1699
	[Serializable]
	public class SkyJumpConfigModel
	{
		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x06003425 RID: 13349 RVA: 0x000113DC File Offset: 0x0000F5DC
		// (set) Token: 0x06003426 RID: 13350 RVA: 0x000113E4 File Offset: 0x0000F5E4
		public bool IsEnabled { get; set; }

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06003427 RID: 13351 RVA: 0x000113ED File Offset: 0x0000F5ED
		// (set) Token: 0x06003428 RID: 13352 RVA: 0x000113F5 File Offset: 0x0000F5F5
		public int EventType { get; set; }

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06003429 RID: 13353 RVA: 0x000113FE File Offset: 0x0000F5FE
		// (set) Token: 0x0600342A RID: 13354 RVA: 0x00011406 File Offset: 0x0000F606
		public int FirstLevelToShow { get; set; }

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x0600342B RID: 13355 RVA: 0x0001140F File Offset: 0x0000F60F
		// (set) Token: 0x0600342C RID: 13356 RVA: 0x00011417 File Offset: 0x0000F617
		public int RewardsAsCoin { get; set; }
	}
}
