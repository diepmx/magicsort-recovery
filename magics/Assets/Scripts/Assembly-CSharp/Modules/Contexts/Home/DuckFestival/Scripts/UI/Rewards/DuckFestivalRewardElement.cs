using System;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI.Rewards
{
	// Token: 0x02000A33 RID: 2611
	public class DuckFestivalRewardElement : BasicView
	{
		// Token: 0x170010BD RID: 4285
		// (get) Token: 0x0600588E RID: 22670 RVA: 0x0001D057 File Offset: 0x0001B257
		// (set) Token: 0x0600588F RID: 22671 RVA: 0x0001D05A File Offset: 0x0001B25A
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

		// Token: 0x170010BE RID: 4286
		// (get) Token: 0x06005890 RID: 22672 RVA: 0x0002A51C File Offset: 0x0002871C
		public Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x06005891 RID: 22673 RVA: 0x0001D05C File Offset: 0x0001B25C
		public void SetModel(DuckFestivalProgressbarRewardElementViewModel model)
		{
		}

		// Token: 0x06005892 RID: 22674 RVA: 0x0001D05E File Offset: 0x0001B25E
		private void RecycleCurrencyView()
		{
		}

		// Token: 0x06005893 RID: 22675 RVA: 0x0001D060 File Offset: 0x0001B260
		public override void Initialize()
		{
		}

		// Token: 0x06005894 RID: 22676 RVA: 0x0001D062 File Offset: 0x0001B262
		public override void Recycle()
		{
		}

		// Token: 0x040032BA RID: 12986
		[SerializeField]
		private int _id;

		// Token: 0x040032BB RID: 12987
		[SerializeField]
		private UIElement _uiElement;

		// Token: 0x040032BC RID: 12988
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x040032BD RID: 12989
		[SerializeField]
		private GameObject _lastRewardBackground;

		// Token: 0x040032BE RID: 12990
		[SerializeField]
		private GameObject _lastRewardClaimedTick;

		// Token: 0x040032BF RID: 12991
		[SerializeField]
		private GameObject _defaultRewardBackground;

		// Token: 0x040032C0 RID: 12992
		[SerializeField]
		private GameObject _claimedBackground;

		// Token: 0x040032C1 RID: 12993
		[SerializeField]
		private GameObject _lockIcon;

		// Token: 0x040032C2 RID: 12994
		[SerializeField]
		private GameObject _rankShine;

		// Token: 0x040032C3 RID: 12995
		[SerializeField]
		private GameObject _rankGreenBackground;

		// Token: 0x040032C4 RID: 12996
		[SerializeField]
		private GameObject _rankDefaultBackground;

		// Token: 0x040032C5 RID: 12997
		[SerializeField]
		private GameObject _bottomStick;

		// Token: 0x040032C6 RID: 12998
		[SerializeField]
		private TextMeshPro _rankText;

		// Token: 0x040032C7 RID: 12999
		[SerializeField]
		private Transform _currencyContainer;

		// Token: 0x040032C8 RID: 13000
		[SerializeField]
		private float _scaleMultiplier;

		// Token: 0x040032C9 RID: 13001
		private CurrencyView _currentCurrencyView;
	}
}
