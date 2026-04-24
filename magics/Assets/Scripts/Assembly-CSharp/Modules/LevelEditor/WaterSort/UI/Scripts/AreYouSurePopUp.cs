using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace Modules.LevelEditor.WaterSort.UI.Scripts
{
	// Token: 0x0200003D RID: 61
	public class AreYouSurePopUp : MonoBehaviour
	{
		// Token: 0x0600013F RID: 319 RVA: 0x000025E7 File Offset: 0x000007E7
		public Task<AreYouSurePopUpResult> Ask(string message, string yesText, string noText, string cancelText)
		{
			return null;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000025EA File Offset: 0x000007EA
		public void Yes()
		{
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000025EC File Offset: 0x000007EC
		public void No()
		{
		}

		// Token: 0x06000142 RID: 322 RVA: 0x000025EE File Offset: 0x000007EE
		public void Cancel()
		{
		}

		// Token: 0x04000164 RID: 356
		private TaskCompletionSource<AreYouSurePopUpResult> _taskCompletionSource;

		// Token: 0x04000165 RID: 357
		[SerializeField]
		private TextMeshProUGUI _textMeshProUGUI;

		// Token: 0x04000166 RID: 358
		[SerializeField]
		private TextMeshProUGUI _yesTextMeshProUGUI;

		// Token: 0x04000167 RID: 359
		[SerializeField]
		private TextMeshProUGUI _noTextMeshProUGUI;

		// Token: 0x04000168 RID: 360
		[SerializeField]
		private TextMeshProUGUI _cancelTextMeshProUGUI;
	}
}
