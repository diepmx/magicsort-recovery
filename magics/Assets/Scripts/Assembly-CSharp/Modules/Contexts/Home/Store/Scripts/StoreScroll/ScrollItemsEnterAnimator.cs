using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts.StoreScroll
{
	// Token: 0x02000641 RID: 1601
	public class ScrollItemsEnterAnimator : MonoBehaviour
	{
		// Token: 0x06003022 RID: 12322 RVA: 0x0000FE66 File Offset: 0x0000E066
		public void AnimateItems(List<Transform> items, float animationDistance, Action onComplete = null)
		{
		}

		// Token: 0x04001B3F RID: 6975
		[SerializeField]
		private ScrollItemsEnterAnimationConfig _animationConfig;

		// Token: 0x04001B40 RID: 6976
		private Sequence _mainSequence;
	}
}
