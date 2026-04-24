using System;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Infrastructure.Common.Scripts.Generation.Basic;
using Modules.Infrastructure.UI.Common.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008D5 RID: 2261
	public class MagicStreakGaeRewardElement : BasicView
	{
		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x06004A50 RID: 19024 RVA: 0x0001858C File Offset: 0x0001678C
		// (set) Token: 0x06004A51 RID: 19025 RVA: 0x0001858F File Offset: 0x0001678F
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

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x06004A52 RID: 19026 RVA: 0x00029FDC File Offset: 0x000281DC
		public Vector3 Size
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x06004A53 RID: 19027 RVA: 0x00018591 File Offset: 0x00016791
		public override void Initialize()
		{
		}

		// Token: 0x06004A54 RID: 19028 RVA: 0x00018593 File Offset: 0x00016793
		public void SetModel(MagicStreakGaeRewardElementViewModel model)
		{
		}

		// Token: 0x06004A55 RID: 19029 RVA: 0x00018595 File Offset: 0x00016795
		private void RecycleCurrencyView()
		{
		}

		// Token: 0x06004A56 RID: 19030 RVA: 0x00018597 File Offset: 0x00016797
		public override void Recycle()
		{
		}

		// Token: 0x04002AC6 RID: 10950
		[SerializeField]
		private int _id;

		// Token: 0x04002AC7 RID: 10951
		[SerializeField]
		private UIElement _uiElement;

		// Token: 0x04002AC8 RID: 10952
		[SerializeField]
		private CurrencyViewFactory _currencyViewFactory;

		// Token: 0x04002AC9 RID: 10953
		[SerializeField]
		private GameObject _lockIcon;

		// Token: 0x04002ACA RID: 10954
		[SerializeField]
		private GameObject _bottomStick;

		// Token: 0x04002ACB RID: 10955
		[SerializeField]
		private GameObject _topStick;

		// Token: 0x04002ACC RID: 10956
		[SerializeField]
		private TextMeshPro _rankText;

		// Token: 0x04002ACD RID: 10957
		[SerializeField]
		private Transform _currencyContainer;

		// Token: 0x04002ACE RID: 10958
		[SerializeField]
		private MagicStreakGaeSpriteConfig _spriteConfig;

		// Token: 0x04002ACF RID: 10959
		[SerializeField]
		private SpriteRenderer _backgroundRenderer;

		// Token: 0x04002AD0 RID: 10960
		[SerializeField]
		private SpriteRenderer _backgroundTipRenderer;

		// Token: 0x04002AD1 RID: 10961
		[SerializeField]
		private SpriteRenderer _rankBackgroundRenderer;

		// Token: 0x04002AD2 RID: 10962
		[SerializeField]
		private ParticleSystem _shineParticle;

		// Token: 0x04002AD3 RID: 10963
		[SerializeField]
		private GameObject _lastRewardContainer;

		// Token: 0x04002AD4 RID: 10964
		[SerializeField]
		private SpriteRenderer _greenTickRenderer;

		// Token: 0x04002AD5 RID: 10965
		private CurrencyView _currentCurrencyView;
	}
}
