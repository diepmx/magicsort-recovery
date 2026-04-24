using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Application.Events.Scripts.Sessions
{
	// Token: 0x02000BF7 RID: 3063
	public class NoInternetConnectionPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06006B4C RID: 27468 RVA: 0x00022A08 File Offset: 0x00020C08
		private void RetryAndClosePopup()
		{
		}

		// Token: 0x06006B4D RID: 27469 RVA: 0x00022A0A File Offset: 0x00020C0A
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06006B4E RID: 27470 RVA: 0x00022A0C File Offset: 0x00020C0C
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06006B4F RID: 27471 RVA: 0x00022A0F File Offset: 0x00020C0F
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06006B50 RID: 27472 RVA: 0x00022A12 File Offset: 0x00020C12
		private void SubscribeButton()
		{
		}

		// Token: 0x06006B51 RID: 27473 RVA: 0x00022A14 File Offset: 0x00020C14
		private void UnsubscribeButton()
		{
		}

		// Token: 0x06006B52 RID: 27474 RVA: 0x00022A16 File Offset: 0x00020C16
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06006B53 RID: 27475 RVA: 0x00022A19 File Offset: 0x00020C19
		private bool HasInternetConnection()
		{
			return false;
		}

		// Token: 0x04003DB9 RID: 15801
		[SerializeField]
		private Button _retryButton;

		// Token: 0x04003DBA RID: 15802
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
