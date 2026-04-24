using System;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.WatchAndWin.Scripts.UI
{
	// Token: 0x0200077F RID: 1919
	public class WatchAndWinLobbyButton : MonoBehaviour
	{
		// Token: 0x06003C9A RID: 15514 RVA: 0x00013EF0 File Offset: 0x000120F0
		private void Awake()
		{
		}

		// Token: 0x06003C9B RID: 15515 RVA: 0x00013EF2 File Offset: 0x000120F2
		private void OnDestroy()
		{
		}

		// Token: 0x06003C9C RID: 15516 RVA: 0x00013EF4 File Offset: 0x000120F4
		private void OnEnable()
		{
		}

		// Token: 0x06003C9D RID: 15517 RVA: 0x00013EF6 File Offset: 0x000120F6
		private void OnButtonClick()
		{
		}

		// Token: 0x06003C9E RID: 15518 RVA: 0x00013EF8 File Offset: 0x000120F8
		private void UpdateState()
		{
		}

		// Token: 0x06003C9F RID: 15519 RVA: 0x00013EFA File Offset: 0x000120FA
		public void UpdateTotalAdProgress()
		{
		}

		// Token: 0x040022BD RID: 8893
		[SerializeField]
		private Button _button;

		// Token: 0x040022BE RID: 8894
		[SerializeField]
		private WatchAndWinTimer _timer;

		// Token: 0x040022BF RID: 8895
		[SerializeField]
		private GameObject _root;

		// Token: 0x040022C0 RID: 8896
		[SerializeField]
		private TextMeshPro _totalAdProgress;

		// Token: 0x040022C1 RID: 8897
		[SerializeField]
		private LobbyIconVariantController _variantController;

		// Token: 0x040022C2 RID: 8898
		private WatchAndWinService _service;
	}
}
