using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts.UI
{
	// Token: 0x020007D1 RID: 2001
	public class SpecialOfferController : MonoBehaviour
	{
		// Token: 0x06003FE7 RID: 16359 RVA: 0x00015023 File Offset: 0x00013223
		public void Show(IAPContext context)
		{
		}

		// Token: 0x06003FE8 RID: 16360 RVA: 0x00015025 File Offset: 0x00013225
		private void ActivateUIVariant(int popupType, SegmentedOfferPackage segmentedOfferPackage, IAPConfigModel iapConfigModel, IAPContext context)
		{
		}

		// Token: 0x06003FE9 RID: 16361 RVA: 0x00015027 File Offset: 0x00013227
		public void Hide()
		{
		}

		// Token: 0x0400246F RID: 9327
		[SerializeField]
		private List<SpecialOfferUIVariant> _specialOfferUIVariants;
	}
}
