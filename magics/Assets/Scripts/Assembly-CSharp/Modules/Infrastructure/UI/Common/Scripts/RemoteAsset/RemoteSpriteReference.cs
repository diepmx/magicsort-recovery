using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.RemoteAsset
{
	// Token: 0x020001A5 RID: 421
	[RequireComponent(typeof(SpriteRenderer))]
	public class RemoteSpriteReference : RemoteAssetReferenceBase
	{
		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000A52 RID: 2642 RVA: 0x0000440D File Offset: 0x0000260D
		public string SpriteGuid
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000A53 RID: 2643 RVA: 0x00004410 File Offset: 0x00002610
		public SpriteRenderer Renderer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x00004413 File Offset: 0x00002613
		public void Clear()
		{
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x00004415 File Offset: 0x00002615
		public void SetSprite(Sprite sprite)
		{
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x00004417 File Offset: 0x00002617
		private void OnValidate()
		{
		}

		// Token: 0x04000572 RID: 1394
		[SerializeField]
		private string _spriteGuid;

		// Token: 0x04000573 RID: 1395
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04000574 RID: 1396
		[SerializeField]
		private Vector2 _spriteSize;
	}
}
