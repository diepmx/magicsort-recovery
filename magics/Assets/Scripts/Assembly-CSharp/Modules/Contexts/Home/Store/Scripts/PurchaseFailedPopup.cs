using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x02000620 RID: 1568
	public class PurchaseFailedPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06002F26 RID: 12070 RVA: 0x0000F8E3 File Offset: 0x0000DAE3
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06002F27 RID: 12071 RVA: 0x0000F8E6 File Offset: 0x0000DAE6
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06002F28 RID: 12072 RVA: 0x0000F8E9 File Offset: 0x0000DAE9
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002F29 RID: 12073 RVA: 0x0000F8EB File Offset: 0x0000DAEB
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002F2A RID: 12074 RVA: 0x0000F8EE File Offset: 0x0000DAEE
		private void Awake()
		{
		}

		// Token: 0x06002F2B RID: 12075 RVA: 0x0000F8F0 File Offset: 0x0000DAF0
		private void OnDestroy()
		{
		}

		// Token: 0x06002F2C RID: 12076 RVA: 0x0000F8F2 File Offset: 0x0000DAF2
		private void ClosePopup()
		{
		}

		// Token: 0x04001AAC RID: 6828
		[SerializeField]
		private Button closeButton;

		// Token: 0x04001AAD RID: 6829
		private TaskCompletionSource<bool> popupDisplayFlow;
	}
}
