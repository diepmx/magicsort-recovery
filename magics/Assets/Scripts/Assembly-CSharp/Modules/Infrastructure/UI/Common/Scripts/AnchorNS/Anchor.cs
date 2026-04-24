using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.AnchorNS
{
	// Token: 0x0200019C RID: 412
	[Serializable]
	public class Anchor
	{
		// Token: 0x06000A36 RID: 2614 RVA: 0x0002806C File Offset: 0x0002626C
		public static Vector2 GetAnchorVector(AnchorType anchorType)
		{
			return default(Vector2);
		}

		// Token: 0x0400055B RID: 1371
		public AnchorType AnchorType;

		// Token: 0x0400055C RID: 1372
		public Vector2 ReferenceOffset;
	}
}
