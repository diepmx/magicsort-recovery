using System;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts.UI
{
	// Token: 0x0200082B RID: 2091
	public class ChooseOneSpecialOfferLobbyButton : MonoBehaviour
	{
		// Token: 0x0600432E RID: 17198 RVA: 0x00016252 File Offset: 0x00014452
		private void Awake()
		{
		}

		// Token: 0x0600432F RID: 17199 RVA: 0x00016254 File Offset: 0x00014454
		private void OnDestroy()
		{
		}

		// Token: 0x06004330 RID: 17200 RVA: 0x00016256 File Offset: 0x00014456
		private void OnEnable()
		{
		}

		// Token: 0x06004331 RID: 17201 RVA: 0x00016258 File Offset: 0x00014458
		private void OnButtonClick()
		{
		}

		// Token: 0x06004332 RID: 17202 RVA: 0x0001625A File Offset: 0x0001445A
		private void UpdateState()
		{
		}

		// Token: 0x04002629 RID: 9769
		[SerializeField]
		private Button _button;

		// Token: 0x0400262A RID: 9770
		[SerializeField]
		private ChooseOneSpecialOfferTimer _timer;

		// Token: 0x0400262B RID: 9771
		[SerializeField]
		private GameObject _root;

		// Token: 0x0400262C RID: 9772
		[SerializeField]
		private LobbyIconVariantController _variantController;

		// Token: 0x0400262D RID: 9773
		private ChooseOneSpecialOfferService _service;
	}
}
