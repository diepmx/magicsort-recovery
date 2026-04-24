using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.MagicBottle.Scripts
{
	// Token: 0x0200034E RID: 846
	[Serializable]
	public struct PillowPositionValues
	{
		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060011E1 RID: 4577 RVA: 0x000068AD File Offset: 0x00004AAD
		// (set) Token: 0x060011E2 RID: 4578 RVA: 0x000068B5 File Offset: 0x00004AB5
		public int HighestBottleCountInRow { readonly get; private set; }

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060011E3 RID: 4579 RVA: 0x000068BE File Offset: 0x00004ABE
		// (set) Token: 0x060011E4 RID: 4580 RVA: 0x000068C6 File Offset: 0x00004AC6
		public Vector3 PillowCenterPosition { readonly get; private set; }

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060011E5 RID: 4581 RVA: 0x000068CF File Offset: 0x00004ACF
		// (set) Token: 0x060011E6 RID: 4582 RVA: 0x000068D7 File Offset: 0x00004AD7
		public Vector3 PillowOffset { readonly get; private set; }
	}
}
