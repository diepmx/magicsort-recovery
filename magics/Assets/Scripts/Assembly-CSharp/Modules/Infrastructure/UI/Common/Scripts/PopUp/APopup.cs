using System;
using System.Threading.Tasks;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.PopUp
{
	// Token: 0x0200018A RID: 394
	public abstract class APopup : MonoBehaviour, IPopUp
	{
		// Token: 0x060009A2 RID: 2466 RVA: 0x00004232 File Offset: 0x00002432
		public Task ShowAsync(PopUpArguments popupArguments)
		{
			return null;
		}

		// Token: 0x060009A3 RID: 2467
		public abstract void Show(PopUpArguments popupArguments);

		// Token: 0x060009A4 RID: 2468 RVA: 0x00004235 File Offset: 0x00002435
		protected void Close()
		{
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00004237 File Offset: 0x00002437
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x0000423A File Offset: 0x0000243A
		protected virtual void OnClose()
		{
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x0000423C File Offset: 0x0000243C
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x0400052B RID: 1323
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
