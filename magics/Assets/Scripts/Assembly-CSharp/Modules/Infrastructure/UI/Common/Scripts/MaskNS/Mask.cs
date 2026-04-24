using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.MaskNS
{
	// Token: 0x02000197 RID: 407
	public class Mask : UIElement
	{
		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000A20 RID: 2592 RVA: 0x00004350 File Offset: 0x00002550
		// (set) Token: 0x06000A21 RID: 2593 RVA: 0x00004358 File Offset: 0x00002558
		public SpriteMask SpriteMask { get; private set; }

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000A22 RID: 2594 RVA: 0x00028024 File Offset: 0x00026224
		public override Vector2 Size
		{
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x00004361 File Offset: 0x00002561
		private void Awake()
		{
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x00004363 File Offset: 0x00002563
		public void Scale(Vector3 scaleRatio)
		{
		}
	}
}
