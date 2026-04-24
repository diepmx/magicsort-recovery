using System;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.Scroll
{
	// Token: 0x0200017F RID: 383
	public class StickyScrollElementsController : MonoBehaviour
	{
		// Token: 0x06000979 RID: 2425 RVA: 0x00004198 File Offset: 0x00002398
		public void Initialize(int stickyElementIndex, object stickyViewModel)
		{
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x0000419A File Offset: 0x0000239A
		private void Hide()
		{
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x0000419C File Offset: 0x0000239C
		public void LateUpdate()
		{
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x0000419E File Offset: 0x0000239E
		private void SetElementVisibilityAtTop(bool shouldShow)
		{
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x000041A0 File Offset: 0x000023A0
		private void SetElementVisibilityAtBottom(bool shouldShow)
		{
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x000041A2 File Offset: 0x000023A2
		public void Dispose()
		{
		}

		// Token: 0x040004FC RID: 1276
		[SerializeField]
		private BasicScrollAdapter _basicScrollAdapter;

		// Token: 0x040004FD RID: 1277
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x040004FE RID: 1278
		[SerializeField]
		private ScrollViewAdapter _scrollViewAdapter;

		// Token: 0x040004FF RID: 1279
		[SerializeField]
		private BasicView _viewOnTheTop;

		// Token: 0x04000500 RID: 1280
		[SerializeField]
		private BasicView _viewOnTheBottom;

		// Token: 0x04000501 RID: 1281
		private int _stickyElementIndex;

		// Token: 0x04000502 RID: 1282
		private object _stickyViewModel;

		// Token: 0x04000503 RID: 1283
		private bool _initialized;
	}
}
