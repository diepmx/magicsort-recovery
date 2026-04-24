using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts
{
	// Token: 0x0200015F RID: 351
	public class Viewport : IViewport
	{
		// Token: 0x06000861 RID: 2145 RVA: 0x00003E81 File Offset: 0x00002081
		public Viewport()
		{
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00003E89 File Offset: 0x00002089
		public Viewport(Vector2 viewPortMin, Vector2 viewPortMax)
		{
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x00003E91 File Offset: 0x00002091
		public Viewport(Vector2[] viewportPositions)
		{
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x00003E99 File Offset: 0x00002099
		public void AddPosition(Vector2 position)
		{
		}

		// Token: 0x06000865 RID: 2149 RVA: 0x00027E14 File Offset: 0x00026014
		public Vector2 GetMinPosition()
		{
			return default(Vector2);
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x00027E2C File Offset: 0x0002602C
		public Vector2 GetMiddlePoint()
		{
			return default(Vector2);
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x00027E44 File Offset: 0x00026044
		public Vector2 GetMaxPosition()
		{
			return default(Vector2);
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x00027E5C File Offset: 0x0002605C
		public Vector2 GetSize()
		{
			return default(Vector2);
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x00003E9B File Offset: 0x0000209B
		public bool IsInViewPort(Vector2 position)
		{
			return false;
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x00003E9E File Offset: 0x0000209E
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400047C RID: 1148
		private Vector2 _viewPortMin;

		// Token: 0x0400047D RID: 1149
		private Vector2 _viewPortMax;
	}
}
