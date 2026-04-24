using System;
using DG.Tweening;
using EasyButtons;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008D8 RID: 2264
	public class MagicStreakGaeRewardsSwipeController : MonoBehaviour
	{
		// Token: 0x06004A68 RID: 19048 RVA: 0x00018653 File Offset: 0x00016853
		public void Initialize()
		{
		}

		// Token: 0x06004A69 RID: 19049 RVA: 0x00018655 File Offset: 0x00016855
		[Button]
		public void MoveTo(int index)
		{
		}

		// Token: 0x06004A6A RID: 19050 RVA: 0x00018657 File Offset: 0x00016857
		[Button]
		public Tween MoveToTween(int index, float duration, AnimationCurve animationCurve = null)
		{
			return null;
		}

		// Token: 0x06004A6B RID: 19051 RVA: 0x0001865A File Offset: 0x0001685A
		public void Dispose()
		{
		}

		// Token: 0x04002ADD RID: 10973
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x04002ADE RID: 10974
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x04002ADF RID: 10975
		[SerializeField]
		private MagicStreakGaeRewardsViewAdapter _viewAdapter;

		// Token: 0x04002AE0 RID: 10976
		private Vector3 _userViewWorldPosition;
	}
}
