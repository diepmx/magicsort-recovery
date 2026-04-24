using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts.UI
{
	// Token: 0x020007D9 RID: 2009
	public class SpecialOfferThemeController : MonoBehaviour
	{
		// Token: 0x0600402B RID: 16427 RVA: 0x000151A5 File Offset: 0x000133A5
		public void Show(IAPContext context)
		{
		}

		// Token: 0x0600402C RID: 16428 RVA: 0x000151A7 File Offset: 0x000133A7
		public void Hide()
		{
		}

		// Token: 0x0600402D RID: 16429 RVA: 0x000151A9 File Offset: 0x000133A9
		private void ActivateUIVariant(SpecialOfferThemeTpye themeType, SegmentedOfferPackage segmentedOfferPackage, IAPConfigModel iapConfigModel, IAPContext context)
		{
		}

		// Token: 0x04002498 RID: 9368
		[SerializeField]
		private List<SpecialOfferUIVariant> _specialOfferUIVariants;
	}
}
