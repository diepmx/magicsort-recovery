using System;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.NoAdsOffer.Scripts.UI
{
	// Token: 0x020007ED RID: 2029
	public class NoAdsOfferLobbyButton : MonoBehaviour
	{
		// Token: 0x060040A3 RID: 16547 RVA: 0x000153B0 File Offset: 0x000135B0
		private void Awake()
		{
		}

		// Token: 0x060040A4 RID: 16548 RVA: 0x000153B2 File Offset: 0x000135B2
		private void OnDestroy()
		{
		}

		// Token: 0x060040A5 RID: 16549 RVA: 0x000153B4 File Offset: 0x000135B4
		private void OnEnable()
		{
		}

		// Token: 0x060040A6 RID: 16550 RVA: 0x000153B6 File Offset: 0x000135B6
		private void OnNoAdsOfferStateChanged()
		{
		}

		// Token: 0x060040A7 RID: 16551 RVA: 0x000153B8 File Offset: 0x000135B8
		private void OnAdsDisabledFromBackend(bool areAdsDisabled)
		{
		}

		// Token: 0x060040A8 RID: 16552 RVA: 0x000153BA File Offset: 0x000135BA
		private void OnPurchaseCompleted(bool isSuccess)
		{
		}

		// Token: 0x060040A9 RID: 16553 RVA: 0x000153BC File Offset: 0x000135BC
		private void UpdateState()
		{
		}

		// Token: 0x060040AA RID: 16554 RVA: 0x000153BE File Offset: 0x000135BE
		private void OnButtonClick()
		{
		}

		// Token: 0x040024D6 RID: 9430
		[SerializeField]
		private Button _button;

		// Token: 0x040024D7 RID: 9431
		[SerializeField]
		private GameObject _root;

		// Token: 0x040024D8 RID: 9432
		[SerializeField]
		private Timer _noAdsTimer;

		// Token: 0x040024D9 RID: 9433
		private NoAdsOfferService _noAdsOfferService;
	}
}
