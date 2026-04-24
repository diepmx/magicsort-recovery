using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts
{
	// Token: 0x02000154 RID: 340
	public class BasicUIElement : UIElement
	{
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000817 RID: 2071 RVA: 0x00027B5C File Offset: 0x00025D5C
		public override Vector2 Size
		{
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x00003DF7 File Offset: 0x00001FF7
		public void OnDrawGizmosSelected()
		{
		}

		// Token: 0x0400045E RID: 1118
		[SerializeField]
		private Bounds _localBounds;
	}
}
