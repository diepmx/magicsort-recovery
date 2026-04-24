using System;

namespace Modules.Infrastructure.UI.Common.Scripts
{
	// Token: 0x0200015A RID: 346
	public struct Sorting
	{
		// Token: 0x0600084D RID: 2125 RVA: 0x00003E39 File Offset: 0x00002039
		public Sorting(string layer, int order)
		{
			this.Layer = null;
			this.Order = 0;
		}

		// Token: 0x0400046E RID: 1134
		public readonly string Layer;

		// Token: 0x0400046F RID: 1135
		public readonly int Order;
	}
}
