using System;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

namespace Modules.Contexts.Application.Common.Scripts
{
	// Token: 0x02000C03 RID: 3075
	public class SplashSupportButton : MonoBehaviour
	{
		// Token: 0x06006C6B RID: 27755 RVA: 0x00022CAE File Offset: 0x00020EAE
		public void Show()
		{
		}

		// Token: 0x06006C6C RID: 27756 RVA: 0x00022CB0 File Offset: 0x00020EB0
		public void Hide()
		{
		}

		// Token: 0x06006C6D RID: 27757 RVA: 0x00022CB2 File Offset: 0x00020EB2
		private void OnSupportButtonClicked()
		{
		}

		// Token: 0x06006C6E RID: 27758 RVA: 0x00022CB4 File Offset: 0x00020EB4
		private void WaitForActivation()
		{
		}

		// Token: 0x06006C6F RID: 27759 RVA: 0x00022CB6 File Offset: 0x00020EB6
		private void SendEmail()
		{
		}

		// Token: 0x04003DFC RID: 15868
		[SerializeField]
		private Button _supportButton;

		// Token: 0x04003DFD RID: 15869
		[SerializeField]
		private GameObject _root;

		// Token: 0x04003DFE RID: 15870
		private const float ActivationDelay = 10f;

		// Token: 0x04003DFF RID: 15871
		private CancellationTokenSource _cts;
	}
}
