using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000DF RID: 223
	public class FacebookSignOutPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x060005CB RID: 1483 RVA: 0x00003533 File Offset: 0x00001733
		private void Awake()
		{
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00003535 File Offset: 0x00001735
		private void OnDestroy()
		{
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00003537 File Offset: 0x00001737
		private void SignOut()
		{
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x00003539 File Offset: 0x00001739
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0000353B File Offset: 0x0000173B
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0000353E File Offset: 0x0000173E
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00003541 File Offset: 0x00001741
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04000326 RID: 806
		[SerializeField]
		private Button signOutButton;

		// Token: 0x04000327 RID: 807
		private TaskCompletionSource<bool> popupDisplayFlow;
	}
}
