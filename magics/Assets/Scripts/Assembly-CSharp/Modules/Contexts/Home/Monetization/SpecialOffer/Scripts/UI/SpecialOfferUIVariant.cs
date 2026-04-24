using System;
using System.Collections.Generic;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.SpecialOffer.Scripts.UI
{
	// Token: 0x020007DB RID: 2011
	public class SpecialOfferUIVariant : MonoBehaviour
	{
		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x06004034 RID: 16436 RVA: 0x00029CDC File Offset: 0x00027EDC
		public SpecialOfferThemeTpye SpecialOfferTheme
		{
			get
			{
				return SpecialOfferThemeTpye.Default;
			}
		}

		// Token: 0x06004035 RID: 16437 RVA: 0x000151C3 File Offset: 0x000133C3
		public void Show(SegmentedOfferPackage segmentedOfferPackage, IAPConfigModel iapConfigModel, IAPContext context)
		{
		}

		// Token: 0x06004036 RID: 16438 RVA: 0x000151C5 File Offset: 0x000133C5
		public void Hide()
		{
		}

		// Token: 0x06004037 RID: 16439 RVA: 0x000151C7 File Offset: 0x000133C7
		private void Awake()
		{
		}

		// Token: 0x06004038 RID: 16440 RVA: 0x000151C9 File Offset: 0x000133C9
		private void OnDestroy()
		{
		}

		// Token: 0x06004039 RID: 16441 RVA: 0x000151CB File Offset: 0x000133CB
		private void OnClick()
		{
		}

		// Token: 0x0600403A RID: 16442 RVA: 0x000151CD File Offset: 0x000133CD
		private void ShowRewards(List<RewardModel> rewardModels)
		{
		}

		// Token: 0x0400249A RID: 9370
		[SerializeField]
		private TextMeshPro _coinText;

		// Token: 0x0400249B RID: 9371
		[SerializeField]
		private TextMeshPro _limitlessLifeText;

		// Token: 0x0400249C RID: 9372
		[SerializeField]
		private TextMeshPro _undoText;

		// Token: 0x0400249D RID: 9373
		[SerializeField]
		private TextMeshPro _shuffleText;

		// Token: 0x0400249E RID: 9374
		[SerializeField]
		private TextMeshPro _extraBottleText;

		// Token: 0x0400249F RID: 9375
		[SerializeField]
		private TextMeshPro _offText;

		// Token: 0x040024A0 RID: 9376
		[SerializeField]
		private IAPPriceView _iapPriceView;

		// Token: 0x040024A1 RID: 9377
		[SerializeField]
		private Button _iapButton;

		// Token: 0x040024A2 RID: 9378
		[SerializeField]
		private SpecialOfferThemeTpye _specialOfferTheme;

		// Token: 0x040024A3 RID: 9379
		private IAPConfigModel _iapConfigModel;

		// Token: 0x040024A4 RID: 9380
		private IAPContext _context;
	}
}
