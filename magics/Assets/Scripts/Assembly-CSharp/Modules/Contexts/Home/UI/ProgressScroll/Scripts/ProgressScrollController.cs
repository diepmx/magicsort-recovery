using System;
using EasyButtons;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.UI.ProgressScroll.Scripts
{
	// Token: 0x020006F1 RID: 1777
	public class ProgressScrollController : MonoBehaviour
	{
		// Token: 0x060037F7 RID: 14327 RVA: 0x0001290C File Offset: 0x00010B0C
		public void Start()
		{
		}

		// Token: 0x060037F8 RID: 14328 RVA: 0x0001290E File Offset: 0x00010B0E
		[Button]
		public void MoveTo(int index)
		{
		}

		// Token: 0x060037F9 RID: 14329 RVA: 0x00012910 File Offset: 0x00010B10
		[Button]
		public void MoveTo(int index, float duration)
		{
		}

		// Token: 0x04001F8B RID: 8075
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x04001F8C RID: 8076
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x04001F8D RID: 8077
		[SerializeField]
		private ProgressScrollViewAdapter _viewAdapter;
	}
}
