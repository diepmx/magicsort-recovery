using System;
using Modules.Contexts.Home.Monetization.EndlessPortal.Scripts.UI;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts
{
	// Token: 0x020007F7 RID: 2039
	public class EndlessPortalLobbyButton : MonoBehaviour
	{
		// Token: 0x060040E4 RID: 16612 RVA: 0x00015507 File Offset: 0x00013707
		private void Awake()
		{
		}

		// Token: 0x060040E5 RID: 16613 RVA: 0x00015509 File Offset: 0x00013709
		private void OnDestroy()
		{
		}

		// Token: 0x060040E6 RID: 16614 RVA: 0x0001550B File Offset: 0x0001370B
		public void OnEnable()
		{
		}

		// Token: 0x060040E7 RID: 16615 RVA: 0x0001550D File Offset: 0x0001370D
		private void OnButtonClick()
		{
		}

		// Token: 0x060040E8 RID: 16616 RVA: 0x0001550F File Offset: 0x0001370F
		private void UpdateState()
		{
		}

		// Token: 0x040024F3 RID: 9459
		[SerializeField]
		private Button _button;

		// Token: 0x040024F4 RID: 9460
		[SerializeField]
		private EndlessPortalTimer _timer;

		// Token: 0x040024F5 RID: 9461
		[SerializeField]
		private GameObject _root;

		// Token: 0x040024F6 RID: 9462
		[SerializeField]
		private LobbyIconVariantController _variantController;

		// Token: 0x040024F7 RID: 9463
		private EndlessPortalService _service;
	}
}
