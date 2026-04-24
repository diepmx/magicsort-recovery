using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Woodbox
{
	// Token: 0x0200042D RID: 1069
	[Serializable]
	public class WoodBoxRevealAnimationForBlocker
	{
		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06001A86 RID: 6790 RVA: 0x0000923A File Offset: 0x0000743A
		// (set) Token: 0x06001A87 RID: 6791 RVA: 0x00009242 File Offset: 0x00007442
		public float ItemScaleDuration { get; private set; }

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06001A88 RID: 6792 RVA: 0x0000924B File Offset: 0x0000744B
		// (set) Token: 0x06001A89 RID: 6793 RVA: 0x00009253 File Offset: 0x00007453
		public AnimationCurve ItemScaleCurve { get; set; }

		// Token: 0x04000E58 RID: 3672
		[SerializeField]
		public ItemType ItemType;
	}
}
