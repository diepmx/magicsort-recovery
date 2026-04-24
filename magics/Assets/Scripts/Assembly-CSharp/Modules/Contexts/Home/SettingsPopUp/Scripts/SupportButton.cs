using System;
using Modules.Contexts.Home.Store.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.SettingsPopUp.Scripts
{
	// Token: 0x020006DD RID: 1757
	public class SupportButton : MonoBehaviour
	{
		// Token: 0x06003719 RID: 14105 RVA: 0x00012489 File Offset: 0x00010689
		public void Awake()
		{
		}

		// Token: 0x0600371A RID: 14106 RVA: 0x0001248B File Offset: 0x0001068B
		private void OnSupportButtonClicked()
		{
		}

		// Token: 0x0600371B RID: 14107 RVA: 0x0001248D File Offset: 0x0001068D
		public void OnDestroy()
		{
		}

		// Token: 0x0600371C RID: 14108 RVA: 0x0001248F File Offset: 0x0001068F
		private void SendEmail()
		{
		}

		// Token: 0x04001EFE RID: 7934
		[SerializeField]
		private Button _supportButton;

		// Token: 0x04001EFF RID: 7935
		[SerializeField]
		private Transform _icon;

		// Token: 0x04001F00 RID: 7936
		private InAppPurchaseHistoryService _inAppPurchaseHistoryService;
	}
}
