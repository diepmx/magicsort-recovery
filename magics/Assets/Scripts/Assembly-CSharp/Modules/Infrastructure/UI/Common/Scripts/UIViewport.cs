using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts
{
	// Token: 0x0200015E RID: 350
	public class UIViewport : Viewport
	{
		// Token: 0x0600085F RID: 2143 RVA: 0x00003E71 File Offset: 0x00002071
		public UIViewport(Vector2 viewPortMin, Vector2 viewPortMax)
		{
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x00003E79 File Offset: 0x00002079
		public UIViewport(Vector2[] viewportPositions)
		{
		}

		// Token: 0x04000476 RID: 1142
		private Vector2 _topRight;

		// Token: 0x04000477 RID: 1143
		private Vector2 _topLeft;

		// Token: 0x04000478 RID: 1144
		private Vector2 _topCenter;

		// Token: 0x04000479 RID: 1145
		private Vector2 _bottomRight;

		// Token: 0x0400047A RID: 1146
		private Vector2 _bottomLeft;

		// Token: 0x0400047B RID: 1147
		private Vector2 _bottomCenter;
	}
}
