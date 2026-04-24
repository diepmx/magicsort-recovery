using System;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006C6 RID: 1734
	public class SkyJumpLeaderboardPlayerViewModel
	{
		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x0600364D RID: 13901 RVA: 0x000121E2 File Offset: 0x000103E2
		// (set) Token: 0x0600364E RID: 13902 RVA: 0x000121EA File Offset: 0x000103EA
		public string UserId { get; set; }

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x0600364F RID: 13903 RVA: 0x000121F3 File Offset: 0x000103F3
		// (set) Token: 0x06003650 RID: 13904 RVA: 0x000121FB File Offset: 0x000103FB
		public string ImageID { get; set; }

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x06003651 RID: 13905 RVA: 0x00012204 File Offset: 0x00010404
		// (set) Token: 0x06003652 RID: 13906 RVA: 0x0001220C File Offset: 0x0001040C
		public string ImageUrl { get; set; }

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x06003653 RID: 13907 RVA: 0x00012215 File Offset: 0x00010415
		// (set) Token: 0x06003654 RID: 13908 RVA: 0x0001221D File Offset: 0x0001041D
		public bool IsMe { get; set; }

		// Token: 0x06003655 RID: 13909 RVA: 0x00012226 File Offset: 0x00010426
		public SkyJumpLeaderboardPlayerViewModel(string userId, string imageId, string imageUrl, bool isMe)
		{
		}
	}
}
