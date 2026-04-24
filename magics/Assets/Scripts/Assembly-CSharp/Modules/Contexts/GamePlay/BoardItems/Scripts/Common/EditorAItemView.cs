using System;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Common
{
	// Token: 0x0200041A RID: 1050
	public abstract class EditorAItemView : MonoBehaviour
	{
		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06001995 RID: 6549 RVA: 0x00008C15 File Offset: 0x00006E15
		// (set) Token: 0x06001996 RID: 6550 RVA: 0x00008C1D File Offset: 0x00006E1D
		public BasicTransform Root { get; private set; }

		// Token: 0x06001997 RID: 6551 RVA: 0x00008C26 File Offset: 0x00006E26
		private void Awake()
		{
		}

		// Token: 0x06001998 RID: 6552
		public abstract void Initialize();

		// Token: 0x06001999 RID: 6553
		public abstract void Spawn();

		// Token: 0x0600199A RID: 6554
		public abstract void Recycle();

		// Token: 0x0600199B RID: 6555
		public abstract void Show();

		// Token: 0x0600199C RID: 6556
		public abstract void Hide();
	}
}
