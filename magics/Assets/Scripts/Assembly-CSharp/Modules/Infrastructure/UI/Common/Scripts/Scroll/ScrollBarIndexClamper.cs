using System;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.Scroll
{
	// Token: 0x0200017B RID: 379
	public class ScrollBarIndexClamper : MonoBehaviour
	{
		// Token: 0x06000947 RID: 2375 RVA: 0x00004105 File Offset: 0x00002305
		public void Initialize(IScrollAdapter scrollAdapter)
		{
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x00004107 File Offset: 0x00002307
		private void ScrollBarOnOnDragEnd(Direction direction, float distance)
		{
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x00004109 File Offset: 0x00002309
		public void ClampTo(int newIndex)
		{
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0000410B File Offset: 0x0000230B
		public void Recycle()
		{
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x0000410D File Offset: 0x0000230D
		public void SubscribeToIndexChange(Action<int> onIndexChange)
		{
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0000410F File Offset: 0x0000230F
		public void UnsubscribeToIndexChange(Action<int> onIndexChange)
		{
		}

		// Token: 0x040004E0 RID: 1248
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x040004E1 RID: 1249
		private IScrollAdapter _scrollAdapter;

		// Token: 0x040004E2 RID: 1250
		private const float JumpDuration = 0.3f;

		// Token: 0x040004E3 RID: 1251
		private const float ScrollCompleteThreshold = 0.75f;

		// Token: 0x040004E4 RID: 1252
		private int _activeScrollIndex;

		// Token: 0x040004E5 RID: 1253
		private Action<int> _onSelectedIndexChanged;

		// Token: 0x040004E6 RID: 1254
		private bool _isInitialized;
	}
}
