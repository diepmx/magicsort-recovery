using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts.UI
{
	// Token: 0x02000829 RID: 2089
	public class ChooseOneSpecialOfferController : MonoBehaviour
	{
		// Token: 0x06004326 RID: 17190 RVA: 0x00016236 File Offset: 0x00014436
		public void Show()
		{
		}

		// Token: 0x06004327 RID: 17191 RVA: 0x00016238 File Offset: 0x00014438
		private void SetChooseOneModelView(List<SegmentedChooseOneOfferPackage> segmentedChooseOneOfferPackage, List<IAPConfigModel> iapConfigModels)
		{
		}

		// Token: 0x06004328 RID: 17192 RVA: 0x0001623A File Offset: 0x0001443A
		public void Hide()
		{
		}

		// Token: 0x04002626 RID: 9766
		[SerializeField]
		private ChooseOneSpecialOfferView _chooseOneSpecialOfferView;
	}
}
