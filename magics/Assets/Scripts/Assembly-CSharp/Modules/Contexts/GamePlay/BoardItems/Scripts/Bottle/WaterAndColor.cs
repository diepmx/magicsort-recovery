using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Water;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle
{
	// Token: 0x020003F7 RID: 1015
	public class WaterAndColor
	{
		// Token: 0x0600189A RID: 6298 RVA: 0x00008733 File Offset: 0x00006933
		public WaterAndColor(WaterItem waterItem, ColorId colorId, int height, bool isVisible)
		{
		}

		// Token: 0x04000D16 RID: 3350
		public readonly WaterItem WaterItem;

		// Token: 0x04000D17 RID: 3351
		public readonly ColorId ColorId;

		// Token: 0x04000D18 RID: 3352
		public readonly int Height;

		// Token: 0x04000D19 RID: 3353
		public readonly bool IsVisible;
	}
}
