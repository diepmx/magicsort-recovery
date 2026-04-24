using System;
using DG.Tweening;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Contexts.Home.Monetization.EndlessPortal.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.PawTouchOffer.Scripts.UI
{
	// Token: 0x020007C3 RID: 1987
	public class PawTouchOfferContainerView : MonoBehaviour
	{
		// Token: 0x06003F62 RID: 16226 RVA: 0x00014DBC File Offset: 0x00012FBC
		public void Show(PawTouchOfferPackage offerPackage, IAPConfigModel iapConfigModel)
		{
		}

		// Token: 0x06003F63 RID: 16227 RVA: 0x00014DBE File Offset: 0x00012FBE
		private void OnClickBuyButton()
		{
		}

		// Token: 0x06003F64 RID: 16228 RVA: 0x00014DC0 File Offset: 0x00012FC0
		private Sequence PlayPurchaseAnimation()
		{
			return null;
		}

		// Token: 0x06003F65 RID: 16229 RVA: 0x00014DC3 File Offset: 0x00012FC3
		private Sequence PlayCardHideAnimation()
		{
			return null;
		}

		// Token: 0x06003F66 RID: 16230 RVA: 0x00014DC6 File Offset: 0x00012FC6
		private void Hide(bool isPurchased)
		{
		}

		// Token: 0x06003F67 RID: 16231 RVA: 0x00014DC8 File Offset: 0x00012FC8
		private void OnHide()
		{
		}

		// Token: 0x06003F68 RID: 16232 RVA: 0x00014DCA File Offset: 0x00012FCA
		private void OnDestroy()
		{
		}

		// Token: 0x0400241F RID: 9247
		[SerializeField]
		private Timer _timer;

		// Token: 0x04002420 RID: 9248
		[SerializeField]
		private Button _buyButton;

		// Token: 0x04002421 RID: 9249
		[SerializeField]
		private TextMeshPro _coinText;

		// Token: 0x04002422 RID: 9250
		[SerializeField]
		private TextMeshPro _limitlessLifeText;

		// Token: 0x04002423 RID: 9251
		[SerializeField]
		private TextMeshPro _offText;

		// Token: 0x04002424 RID: 9252
		[SerializeField]
		private IAPPriceView _iapPriceView;

		// Token: 0x04002425 RID: 9253
		[SerializeField]
		private Transform _tickContainer;

		// Token: 0x04002426 RID: 9254
		[SerializeField]
		private Transform _buyButtonTransform;

		// Token: 0x04002427 RID: 9255
		[SerializeField]
		private ParticleSystem _tickHitParticle;

		// Token: 0x04002428 RID: 9256
		[SerializeField]
		private PawTouchOfferContainerAnimationConfig _animation;

		// Token: 0x04002429 RID: 9257
		private IAPConfigModel _iapConfigModel;

		// Token: 0x0400242A RID: 9258
		private bool _isHidden;

		// Token: 0x0400242B RID: 9259
		private bool _isHiding;

		// Token: 0x0400242C RID: 9260
		private bool _buttonTriggered;
	}
}
