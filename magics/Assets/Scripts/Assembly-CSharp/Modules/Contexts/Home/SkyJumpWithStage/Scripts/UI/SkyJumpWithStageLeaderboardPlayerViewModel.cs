using System;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x0200068F RID: 1679
	public class SkyJumpWithStageLeaderboardPlayerViewModel
	{
		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x06003373 RID: 13171 RVA: 0x0001117D File Offset: 0x0000F37D
		// (set) Token: 0x06003374 RID: 13172 RVA: 0x00011185 File Offset: 0x0000F385
		public string UserId { get; set; }

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x06003375 RID: 13173 RVA: 0x0001118E File Offset: 0x0000F38E
		// (set) Token: 0x06003376 RID: 13174 RVA: 0x00011196 File Offset: 0x0000F396
		public string ImageID { get; set; }

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x06003377 RID: 13175 RVA: 0x0001119F File Offset: 0x0000F39F
		// (set) Token: 0x06003378 RID: 13176 RVA: 0x000111A7 File Offset: 0x0000F3A7
		public string ImageUrl { get; set; }

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x06003379 RID: 13177 RVA: 0x000111B0 File Offset: 0x0000F3B0
		// (set) Token: 0x0600337A RID: 13178 RVA: 0x000111B8 File Offset: 0x0000F3B8
		public bool IsMe { get; set; }

		// Token: 0x0600337B RID: 13179 RVA: 0x000111C1 File Offset: 0x0000F3C1
		public SkyJumpWithStageLeaderboardPlayerViewModel(string userId, string imageId, string imageUrl, bool isMe)
		{
		}
	}
}
