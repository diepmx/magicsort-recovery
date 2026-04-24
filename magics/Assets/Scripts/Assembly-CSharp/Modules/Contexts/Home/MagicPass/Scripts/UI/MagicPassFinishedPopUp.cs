using System;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x020008FA RID: 2298
	public class MagicPassFinishedPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06004C31 RID: 19505 RVA: 0x00018E67 File Offset: 0x00017067
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06004C32 RID: 19506 RVA: 0x00018E69 File Offset: 0x00017069
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06004C33 RID: 19507 RVA: 0x00018E6C File Offset: 0x0001706C
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06004C34 RID: 19508 RVA: 0x00018E6F File Offset: 0x0001706F
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002BAF RID: 11183
		[SerializeField]
		private Timer _timer;

		// Token: 0x04002BB0 RID: 11184
		[SerializeField]
		private TextMeshPro _descriptionText;

		// Token: 0x04002BB1 RID: 11185
		[SerializeField]
		private TextMeshPro _descriptionPassActiveText;

		// Token: 0x04002BB2 RID: 11186
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
