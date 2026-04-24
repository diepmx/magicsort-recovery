using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts.StoreScroll
{
	// Token: 0x02000650 RID: 1616
	public class ScrollItemsEnterAnimatorV2 : MonoBehaviour
	{
		// Token: 0x0600305D RID: 12381 RVA: 0x0000FF53 File Offset: 0x0000E153
		public void AnimateItems(List<Transform> items, float animationDistance, Action onComplete = null)
		{
		}

		// Token: 0x04001B77 RID: 7031
		[SerializeField]
		private ScrollItemsEnterAnimationConfigV2 _animationConfig;

		// Token: 0x04001B78 RID: 7032
		private Sequence _mainSequence;
	}
}
