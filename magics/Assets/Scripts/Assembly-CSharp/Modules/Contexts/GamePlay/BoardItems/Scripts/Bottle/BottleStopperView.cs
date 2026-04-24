using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle
{
	// Token: 0x020003FC RID: 1020
	public class BottleStopperView : MonoBehaviour
	{
		// Token: 0x060018CB RID: 6347 RVA: 0x00008836 File Offset: 0x00006A36
		public void PlayStopperAnimation(bool isNewAnimation)
		{
		}

		// Token: 0x060018CC RID: 6348 RVA: 0x00008838 File Offset: 0x00006A38
		public void SetVariant(int variantId)
		{
		}

		// Token: 0x060018CD RID: 6349 RVA: 0x0000883A File Offset: 0x00006A3A
		public void Hide()
		{
		}

		// Token: 0x04000D36 RID: 3382
		[SerializeField]
		private List<BottleStopperVariant> _variants;

		// Token: 0x04000D37 RID: 3383
		[SerializeField]
		private BottleCompleteAnimationController _bottleCompleteAnimationController;

		// Token: 0x04000D38 RID: 3384
		private BottleStopperVariant _currentVariant;
	}
}
