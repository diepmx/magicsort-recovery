using System;
using System.Runtime.CompilerServices;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.ChooseOneSpecialOffer.Scripts.UI
{
	// Token: 0x0200082A RID: 2090
	public class ChooseOneSpecialOfferIAPButton : Button
	{
		// Token: 0x14000053 RID: 83
		// (add) Token: 0x0600432A RID: 17194 RVA: 0x00016244 File Offset: 0x00014444
		// (remove) Token: 0x0600432B RID: 17195 RVA: 0x00016246 File Offset: 0x00014446
		public event Action<ChooseOneSpecialOfferPackageType> OnIAPButtonClicked
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x0600432C RID: 17196 RVA: 0x00016248 File Offset: 0x00014448
		public override void OnSelectSuccess()
		{
		}

		// Token: 0x04002627 RID: 9767
		[SerializeField]
		private ChooseOneSpecialOfferPackageType _packageType;
	}
}
