using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000D7 RID: 215
	public class AppleSignOutPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x0600057A RID: 1402 RVA: 0x00003408 File Offset: 0x00001608
		private void Awake()
		{
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x0000340A File Offset: 0x0000160A
		private void OnDestroy()
		{
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0000340C File Offset: 0x0000160C
		private void SignOut()
		{
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0000340E File Offset: 0x0000160E
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x00003410 File Offset: 0x00001610
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00003413 File Offset: 0x00001613
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00003416 File Offset: 0x00001616
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x040002F7 RID: 759
		[SerializeField]
		private Button signOutButton;

		// Token: 0x040002F8 RID: 760
		private TaskCompletionSource<bool> popupDisplayFlow;
	}
}
