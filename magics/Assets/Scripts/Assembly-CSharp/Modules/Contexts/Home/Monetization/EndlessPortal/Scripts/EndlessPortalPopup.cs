using System;
using System.Threading.Tasks;
using Modules.Contexts.Home.Monetization.EndlessPortal.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts
{
	// Token: 0x020007F8 RID: 2040
	public class EndlessPortalPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x060040EA RID: 16618 RVA: 0x00015519 File Offset: 0x00013719
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060040EB RID: 16619 RVA: 0x0001551B File Offset: 0x0001371B
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060040EC RID: 16620 RVA: 0x0001551E File Offset: 0x0001371E
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060040ED RID: 16621 RVA: 0x00015521 File Offset: 0x00013721
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x040024F8 RID: 9464
		[SerializeField]
		private EndlessPortalController _endlessPortalController;

		// Token: 0x040024F9 RID: 9465
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
