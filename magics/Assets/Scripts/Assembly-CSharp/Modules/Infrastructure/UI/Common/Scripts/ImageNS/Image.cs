using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.ImageNS
{
	// Token: 0x02000198 RID: 408
	[RequireComponent(typeof(SpriteRenderer))]
	public class Image : UIElement
	{
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000A26 RID: 2598 RVA: 0x0000436D File Offset: 0x0000256D
		public SpriteRenderer SpriteRenderer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000A27 RID: 2599 RVA: 0x0002803C File Offset: 0x0002623C
		public override Vector2 Size
		{
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x00004370 File Offset: 0x00002570
		public void Awake()
		{
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x00004372 File Offset: 0x00002572
		public void Scale(Vector3 scaleRatio)
		{
		}

		// Token: 0x04000550 RID: 1360
		[SerializeField]
		private SpriteRenderer _spriteRenderer;
	}
}
