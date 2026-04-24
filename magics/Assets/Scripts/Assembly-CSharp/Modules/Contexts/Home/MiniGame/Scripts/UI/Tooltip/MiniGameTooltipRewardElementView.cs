using System;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.UI.Tooltip
{
	// Token: 0x02000854 RID: 2132
	public class MiniGameTooltipRewardElementView : BasicView
	{
		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x060044DA RID: 17626 RVA: 0x00016A70 File Offset: 0x00014C70
		// (set) Token: 0x060044DB RID: 17627 RVA: 0x00016A73 File Offset: 0x00014C73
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

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x060044DC RID: 17628 RVA: 0x00029E2C File Offset: 0x0002802C
		public Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x060044DD RID: 17629 RVA: 0x00016A75 File Offset: 0x00014C75
		public void SetModel(MiniGameStageViewModel viewModel)
		{
		}

		// Token: 0x060044DE RID: 17630 RVA: 0x00016A77 File Offset: 0x00014C77
		private void RecycleCurrencyView()
		{
		}

		// Token: 0x060044DF RID: 17631 RVA: 0x00016A79 File Offset: 0x00014C79
		public override void Initialize()
		{
		}

		// Token: 0x060044E0 RID: 17632 RVA: 0x00016A7B File Offset: 0x00014C7B
		public override void Recycle()
		{
		}

		// Token: 0x04002759 RID: 10073
		[SerializeField]
		private int _id;

		// Token: 0x0400275A RID: 10074
		[SerializeField]
		private UIElement _uiElement;

		// Token: 0x0400275B RID: 10075
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x0400275C RID: 10076
		[SerializeField]
		private GameObject _lastRewardBackground;

		// Token: 0x0400275D RID: 10077
		[SerializeField]
		private GameObject _lastRewardClaimedTick;

		// Token: 0x0400275E RID: 10078
		[SerializeField]
		private GameObject _defaultRewardBackground;

		// Token: 0x0400275F RID: 10079
		[SerializeField]
		private GameObject _claimedBackground;

		// Token: 0x04002760 RID: 10080
		[SerializeField]
		private GameObject _lockIcon;

		// Token: 0x04002761 RID: 10081
		[SerializeField]
		private GameObject _rankShine;

		// Token: 0x04002762 RID: 10082
		[SerializeField]
		private GameObject _rankGreenBackground;

		// Token: 0x04002763 RID: 10083
		[SerializeField]
		private GameObject _rankDefaultBackground;

		// Token: 0x04002764 RID: 10084
		[SerializeField]
		private GameObject _bottomStick;

		// Token: 0x04002765 RID: 10085
		[SerializeField]
		private TextMeshPro _rankText;

		// Token: 0x04002766 RID: 10086
		[SerializeField]
		private Transform _currencyContainer;

		// Token: 0x04002767 RID: 10087
		[SerializeField]
		private float _scaleMultiplier;

		// Token: 0x04002768 RID: 10088
		private CurrencyView _currentCurrencyView;
	}
}
