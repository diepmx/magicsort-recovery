using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.Board
{
	// Token: 0x0200085E RID: 2142
	public class MiniGameBoardItemHider : MonoBehaviour
	{
		// Token: 0x0600454B RID: 17739 RVA: 0x00016BED File Offset: 0x00014DED
		public void Initialize(List<MiniGameBoardCell> cells)
		{
		}

		// Token: 0x0600454C RID: 17740 RVA: 0x00016BEF File Offset: 0x00014DEF
		public void UpdateVisibility()
		{
		}

		// Token: 0x0600454D RID: 17741 RVA: 0x00016BF1 File Offset: 0x00014DF1
		private void Show()
		{
		}

		// Token: 0x0600454E RID: 17742 RVA: 0x00016BF3 File Offset: 0x00014DF3
		private void Hide()
		{
		}

		// Token: 0x04002790 RID: 10128
		[SerializeField]
		private SpriteRenderer _view;

		// Token: 0x04002791 RID: 10129
		private List<MiniGameBoardCell> _cells;

		// Token: 0x04002792 RID: 10130
		private bool _isDisabled;
	}
}
