using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.WatchAndWin.Scripts.UI
{
	// Token: 0x02000782 RID: 1922
	public class WatchAndWinPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x06003CC1 RID: 15553 RVA: 0x00013FF9 File Offset: 0x000121F9
		// (set) Token: 0x06003CC2 RID: 15554 RVA: 0x00014001 File Offset: 0x00012201
		public WatchAndWinPopupImpressionSource PopupSource { get; set; }

		// Token: 0x06003CC3 RID: 15555 RVA: 0x0001400A File Offset: 0x0001220A
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06003CC4 RID: 15556 RVA: 0x0001400C File Offset: 0x0001220C
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06003CC5 RID: 15557 RVA: 0x0001400F File Offset: 0x0001220F
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06003CC6 RID: 15558 RVA: 0x00014012 File Offset: 0x00012212
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x040022D5 RID: 8917
		[SerializeField]
		private WatchAndWinController _watchAndWinController;

		// Token: 0x040022D6 RID: 8918
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
