using System;
using Modules.Infrastructure.UI.Common.Scripts.Scroll;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.UI.Tooltip
{
	// Token: 0x02000856 RID: 2134
	public class MiniGameTooltipSwipeController : MonoBehaviour
	{
		// Token: 0x060044E3 RID: 17635 RVA: 0x00016A8D File Offset: 0x00014C8D
		public void Initialize(MiniGameViewModel viewModel)
		{
		}

		// Token: 0x060044E4 RID: 17636 RVA: 0x00016A8F File Offset: 0x00014C8F
		public void Dispose()
		{
		}

		// Token: 0x04002769 RID: 10089
		[SerializeField]
		private ScrollBar _scrollBar;

		// Token: 0x0400276A RID: 10090
		[SerializeField]
		private BasicScrollAdapter _scrollAdapter;

		// Token: 0x0400276B RID: 10091
		[SerializeField]
		private MiniGameTooltipViewAdapter _viewAdapter;
	}
}
