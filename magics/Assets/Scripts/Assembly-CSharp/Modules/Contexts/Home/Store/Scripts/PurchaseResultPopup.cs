using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Store.Scripts
{
	// Token: 0x02000621 RID: 1569
	public class PurchaseResultPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06002F2E RID: 12078 RVA: 0x0000F8FC File Offset: 0x0000DAFC
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06002F2F RID: 12079 RVA: 0x0000F8FF File Offset: 0x0000DAFF
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06002F30 RID: 12080 RVA: 0x0000F902 File Offset: 0x0000DB02
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06002F31 RID: 12081 RVA: 0x0000F904 File Offset: 0x0000DB04
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06002F32 RID: 12082 RVA: 0x0000F907 File Offset: 0x0000DB07
		private void ActivateSuccess()
		{
		}

		// Token: 0x06002F33 RID: 12083 RVA: 0x0000F909 File Offset: 0x0000DB09
		private void ActivateFail()
		{
		}

		// Token: 0x06002F34 RID: 12084 RVA: 0x0000F90B File Offset: 0x0000DB0B
		private void ActivateCancel()
		{
		}

		// Token: 0x06002F35 RID: 12085 RVA: 0x0000F90D File Offset: 0x0000DB0D
		private void Awake()
		{
		}

		// Token: 0x06002F36 RID: 12086 RVA: 0x0000F90F File Offset: 0x0000DB0F
		private void OnDestroy()
		{
		}

		// Token: 0x06002F37 RID: 12087 RVA: 0x0000F911 File Offset: 0x0000DB11
		private void ClosePopup()
		{
		}

		// Token: 0x04001AAE RID: 6830
		[SerializeField]
		private List<Button> closeButtons;

		// Token: 0x04001AAF RID: 6831
		[SerializeField]
		private GameObject successImage;

		// Token: 0x04001AB0 RID: 6832
		[SerializeField]
		private GameObject failImage;

		// Token: 0x04001AB1 RID: 6833
		[SerializeField]
		private TextMeshPro headerText;

		// Token: 0x04001AB2 RID: 6834
		[SerializeField]
		private TextMeshPro descriptionText;

		// Token: 0x04001AB3 RID: 6835
		private TaskCompletionSource<bool> popupDisplayFlow;
	}
}
