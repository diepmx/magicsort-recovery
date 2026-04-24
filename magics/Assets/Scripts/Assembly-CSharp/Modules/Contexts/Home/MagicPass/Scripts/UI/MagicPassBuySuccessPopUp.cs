using System;
using System.Threading.Tasks;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x020008F6 RID: 2294
	public class MagicPassBuySuccessPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06004C23 RID: 19491 RVA: 0x00018E22 File Offset: 0x00017022
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06004C24 RID: 19492 RVA: 0x00018E24 File Offset: 0x00017024
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06004C25 RID: 19493 RVA: 0x00018E27 File Offset: 0x00017027
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06004C26 RID: 19494 RVA: 0x00018E2A File Offset: 0x0001702A
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002BAB RID: 11179
		[SerializeField]
		private ProfileImageView _profileImageView;

		// Token: 0x04002BAC RID: 11180
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
