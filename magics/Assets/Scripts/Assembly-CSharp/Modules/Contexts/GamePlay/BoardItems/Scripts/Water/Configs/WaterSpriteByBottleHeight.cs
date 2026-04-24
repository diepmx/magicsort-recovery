using System;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Water.Configs
{
	// Token: 0x020003D8 RID: 984
	[Serializable]
	public class WaterSpriteByBottleHeight
	{
		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06001675 RID: 5749 RVA: 0x00007D6C File Offset: 0x00005F6C
		// (set) Token: 0x06001676 RID: 5750 RVA: 0x00007D74 File Offset: 0x00005F74
		public int BottleHeight { get; private set; }

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06001677 RID: 5751 RVA: 0x00007D7D File Offset: 0x00005F7D
		// (set) Token: 0x06001678 RID: 5752 RVA: 0x00007D85 File Offset: 0x00005F85
		public WaterSpritePositionScale LeftSprite { get; private set; }

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06001679 RID: 5753 RVA: 0x00007D8E File Offset: 0x00005F8E
		// (set) Token: 0x0600167A RID: 5754 RVA: 0x00007D96 File Offset: 0x00005F96
		public WaterSpritePositionScale RightSprite { get; private set; }

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x0600167B RID: 5755 RVA: 0x00007D9F File Offset: 0x00005F9F
		// (set) Token: 0x0600167C RID: 5756 RVA: 0x00007DA7 File Offset: 0x00005FA7
		public WaterSpritePositionScale BelowSprite { get; private set; }

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x0600167D RID: 5757 RVA: 0x00007DB0 File Offset: 0x00005FB0
		// (set) Token: 0x0600167E RID: 5758 RVA: 0x00007DB8 File Offset: 0x00005FB8
		public WaterSpritePositionScale EllipseFrontSprite { get; private set; }

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x0600167F RID: 5759 RVA: 0x00007DC1 File Offset: 0x00005FC1
		// (set) Token: 0x06001680 RID: 5760 RVA: 0x00007DC9 File Offset: 0x00005FC9
		public WaterSpritePositionScale EllipseBackSprite { get; private set; }

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06001681 RID: 5761 RVA: 0x00007DD2 File Offset: 0x00005FD2
		// (set) Token: 0x06001682 RID: 5762 RVA: 0x00007DDA File Offset: 0x00005FDA
		public WaterSpritePositionScale BodySprite { get; private set; }
	}
}
