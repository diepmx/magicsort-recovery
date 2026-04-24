using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x02000624 RID: 1572
	public class PurchaseSuccessfulPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06002F3F RID: 12095 RVA: 0x0000F93D File Offset: 0x0000DB3D
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06002F40 RID: 12096 RVA: 0x0000F940 File Offset: 0x0000DB40
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06002F41 RID: 12097 RVA: 0x0000F943 File Offset: 0x0000DB43
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002F42 RID: 12098 RVA: 0x0000F945 File Offset: 0x0000DB45
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002F43 RID: 12099 RVA: 0x0000F948 File Offset: 0x0000DB48
		private void Awake()
		{
		}

		// Token: 0x06002F44 RID: 12100 RVA: 0x0000F94A File Offset: 0x0000DB4A
		private void OnDestroy()
		{
		}

		// Token: 0x06002F45 RID: 12101 RVA: 0x0000F94C File Offset: 0x0000DB4C
		private void ClosePopup()
		{
		}

		// Token: 0x04001AB9 RID: 6841
		[SerializeField]
		private Button closeButton;

		// Token: 0x04001ABA RID: 6842
		private TaskCompletionSource<bool> popupDisplayFlow;
	}
}
