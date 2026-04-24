using System;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts.Cauldron
{
	// Token: 0x0200070F RID: 1807
	public class BottleAnimationController : MonoBehaviour
	{
		// Token: 0x060038E5 RID: 14565 RVA: 0x00012D87 File Offset: 0x00010F87
		[Button]
		public void ResetAnimations()
		{
		}

		// Token: 0x060038E6 RID: 14566 RVA: 0x00012D89 File Offset: 0x00010F89
		[Button]
		public void StartWaterFallAnimation()
		{
		}

		// Token: 0x060038E7 RID: 14567 RVA: 0x00012D8B File Offset: 0x00010F8B
		private void OnDisable()
		{
		}

		// Token: 0x04002058 RID: 8280
		[SerializeField]
		private Animation _bottleWaterFallAnimation;

		// Token: 0x04002059 RID: 8281
		[SerializeField]
		private string _bottleWaterFallAnimationKey;

		// Token: 0x0400205A RID: 8282
		[SerializeField]
		private string _bottleWaterIdleAnimationKey;

		// Token: 0x0400205B RID: 8283
		private readonly Vector3 _startPosition;
	}
}
