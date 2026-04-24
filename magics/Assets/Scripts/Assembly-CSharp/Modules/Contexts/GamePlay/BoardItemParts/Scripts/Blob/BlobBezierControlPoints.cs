using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItemParts.Scripts.Blob
{
	// Token: 0x02000427 RID: 1063
	[Serializable]
	public struct BlobBezierControlPoints
	{
		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x060019F8 RID: 6648 RVA: 0x00008E9F File Offset: 0x0000709F
		// (set) Token: 0x060019F9 RID: 6649 RVA: 0x00008EA7 File Offset: 0x000070A7
		public Vector3 StartControlPoint { readonly get; set; }

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x060019FA RID: 6650 RVA: 0x00008EB0 File Offset: 0x000070B0
		// (set) Token: 0x060019FB RID: 6651 RVA: 0x00008EB8 File Offset: 0x000070B8
		public Vector3 EndControlPoint { readonly get; set; }
	}
}
