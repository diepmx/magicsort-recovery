using System;
using System.Collections.Generic;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts.UI
{
	// Token: 0x020007D3 RID: 2003
	public class SpecialOfferLobbyButton : MonoBehaviour
	{
		// Token: 0x06003FEC RID: 16364 RVA: 0x00015039 File Offset: 0x00013239
		private void Awake()
		{
		}

		// Token: 0x06003FED RID: 16365 RVA: 0x0001503B File Offset: 0x0001323B
		private void OnDestroy()
		{
		}

		// Token: 0x06003FEE RID: 16366 RVA: 0x0001503D File Offset: 0x0001323D
		private void OnEnable()
		{
		}

		// Token: 0x06003FEF RID: 16367 RVA: 0x0001503F File Offset: 0x0001323F
		private void OnButtonClick()
		{
		}

		// Token: 0x06003FF0 RID: 16368 RVA: 0x00015041 File Offset: 0x00013241
		private void UpdateState()
		{
		}

		// Token: 0x06003FF1 RID: 16369 RVA: 0x00015043 File Offset: 0x00013243
		private void SelectLobbyButtonVariant()
		{
		}

		// Token: 0x04002472 RID: 9330
		[SerializeField]
		private Button _button;

		// Token: 0x04002473 RID: 9331
		[SerializeField]
		private SpecialOfferTimer _timer;

		// Token: 0x04002474 RID: 9332
		[SerializeField]
		private List<GameObject> _lobbyButtonVariants;

		// Token: 0x04002475 RID: 9333
		[SerializeField]
		private GameObject _root;

		// Token: 0x04002476 RID: 9334
		[SerializeField]
		private LobbyIconVariantController _variantController;

		// Token: 0x04002477 RID: 9335
		[SerializeField]
		private SpecialOfferLobbyIconThemeVariants[] _themeVariants;

		// Token: 0x04002478 RID: 9336
		private SpecialOfferService _service;
	}
}
