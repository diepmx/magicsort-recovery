using System;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Rewards
{
	// Token: 0x0200089E RID: 2206
	public class MagicStreakTournamentRewardElement : BasicView
	{
		// Token: 0x17000CFC RID: 3324
		// (get) Token: 0x06004758 RID: 18264 RVA: 0x00017477 File Offset: 0x00015677
		// (set) Token: 0x06004759 RID: 18265 RVA: 0x0001747A File Offset: 0x0001567A
		public override int Id
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x17000CFD RID: 3325
		// (get) Token: 0x0600475A RID: 18266 RVA: 0x00029F34 File Offset: 0x00028134
		public Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x0600475B RID: 18267 RVA: 0x0001747C File Offset: 0x0001567C
		public void SetModel(MagicStreakProgressbarRewardElementViewModel model)
		{
		}

		// Token: 0x0600475C RID: 18268 RVA: 0x0001747E File Offset: 0x0001567E
		private void RecycleCurrencyView()
		{
		}

		// Token: 0x0600475D RID: 18269 RVA: 0x00017480 File Offset: 0x00015680
		public override void Initialize()
		{
		}

		// Token: 0x0600475E RID: 18270 RVA: 0x00017482 File Offset: 0x00015682
		public override void Recycle()
		{
		}

		// Token: 0x040028DA RID: 10458
		[SerializeField]
		private int _id;

		// Token: 0x040028DB RID: 10459
		[SerializeField]
		private UIElement _uiElement;

		// Token: 0x040028DC RID: 10460
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x040028DD RID: 10461
		[SerializeField]
		private GameObject _lastRewardBackground;

		// Token: 0x040028DE RID: 10462
		[SerializeField]
		private GameObject _lastRewardClaimedTick;

		// Token: 0x040028DF RID: 10463
		[SerializeField]
		private GameObject _defaultRewardBackground;

		// Token: 0x040028E0 RID: 10464
		[SerializeField]
		private GameObject _claimedBackground;

		// Token: 0x040028E1 RID: 10465
		[SerializeField]
		private GameObject _lockIcon;

		// Token: 0x040028E2 RID: 10466
		[SerializeField]
		private GameObject _rankShine;

		// Token: 0x040028E3 RID: 10467
		[SerializeField]
		private GameObject _rankGreenBackground;

		// Token: 0x040028E4 RID: 10468
		[SerializeField]
		private GameObject _rankDefaultBackground;

		// Token: 0x040028E5 RID: 10469
		[SerializeField]
		private GameObject _bottomStick;

		// Token: 0x040028E6 RID: 10470
		[SerializeField]
		private TextMeshPro _rankText;

		// Token: 0x040028E7 RID: 10471
		[SerializeField]
		private Transform _currencyContainer;

		// Token: 0x040028E8 RID: 10472
		private CurrencyView _currentCurrencyView;
	}
}
