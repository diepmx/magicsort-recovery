using System;
using DG.Tweening;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Home.UI.Chest.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.UI
{
	// Token: 0x020007A9 RID: 1961
	public class TreasureDrillRewardContainer : MonoBehaviour
	{
		// Token: 0x06003E62 RID: 15970 RVA: 0x00014874 File Offset: 0x00012A74
		public void SetReward(TreasureDrillStepViewModel treasureDrillStepViewModel)
		{
		}

		// Token: 0x06003E63 RID: 15971 RVA: 0x00014876 File Offset: 0x00012A76
		private void SetRewardTextColor(CurrencyView currencyView)
		{
		}

		// Token: 0x06003E64 RID: 15972 RVA: 0x00014878 File Offset: 0x00012A78
		public void SetRewardTextAsClaimable()
		{
		}

		// Token: 0x06003E65 RID: 15973 RVA: 0x0001487A File Offset: 0x00012A7A
		public void RecycleCurrencyView()
		{
		}

		// Token: 0x06003E66 RID: 15974 RVA: 0x0001487C File Offset: 0x00012A7C
		public Sequence PlayRevealAnimation()
		{
			return null;
		}

		// Token: 0x0400239C RID: 9116
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x0400239D RID: 9117
		[SerializeField]
		private RevealAnimationConfig _animationsConfig;

		// Token: 0x0400239E RID: 9118
		[SerializeField]
		private Transform _currencyContainer;

		// Token: 0x0400239F RID: 9119
		[SerializeField]
		private Material _greenMaterial;

		// Token: 0x040023A0 RID: 9120
		[SerializeField]
		private Material _redMaterial;

		// Token: 0x040023A1 RID: 9121
		private TreasureDrillStepViewModel _stepViewModel;

		// Token: 0x040023A2 RID: 9122
		private CurrencyView _currentCurrencyView;

		// Token: 0x040023A3 RID: 9123
		private Sequence _revealSequence;
	}
}
