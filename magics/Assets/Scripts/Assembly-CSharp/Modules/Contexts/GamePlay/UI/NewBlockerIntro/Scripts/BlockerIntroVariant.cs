using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.NewBlockerIntro.Scripts
{
	// Token: 0x020002E6 RID: 742
	public class BlockerIntroVariant : MonoBehaviour
	{
		// Token: 0x06000D92 RID: 3474 RVA: 0x00005346 File Offset: 0x00003546
		public void ShowVariant()
		{
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x00005348 File Offset: 0x00003548
		private int GetBlockerVariant()
		{
			return 0;
		}

		// Token: 0x0400068B RID: 1675
		[SerializeField]
		private Transform Variant0;

		// Token: 0x0400068C RID: 1676
		[SerializeField]
		private Transform Variant1;
	}
}
