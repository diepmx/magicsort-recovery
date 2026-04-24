using System;
using DG.Tweening;
using Modules.Contexts.Application.IAP.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.EndlessPortal.Scripts.UI
{
	// Token: 0x02000802 RID: 2050
	public class EndlessPortalIAPButtonController : MonoBehaviour
	{
		// Token: 0x06004184 RID: 16772 RVA: 0x000158E8 File Offset: 0x00013AE8
		public void Show(IAPConfigModel iapModel, bool isUnlocked)
		{
		}

		// Token: 0x06004185 RID: 16773 RVA: 0x000158EA File Offset: 0x00013AEA
		private void ShowIAP(bool isUnlocked)
		{
		}

		// Token: 0x06004186 RID: 16774 RVA: 0x000158EC File Offset: 0x00013AEC
		private void ShowFree(bool isUnlocked)
		{
		}

		// Token: 0x06004187 RID: 16775 RVA: 0x000158EE File Offset: 0x00013AEE
		public void Recycle()
		{
		}

		// Token: 0x06004188 RID: 16776 RVA: 0x000158F0 File Offset: 0x00013AF0
		public void UnLock()
		{
		}

		// Token: 0x06004189 RID: 16777 RVA: 0x000158F2 File Offset: 0x00013AF2
		private void OnButtonClick()
		{
		}

		// Token: 0x0600418A RID: 16778 RVA: 0x000158F4 File Offset: 0x00013AF4
		public Tween PlayTextAnimation()
		{
			return null;
		}

		// Token: 0x04002553 RID: 9555
		[SerializeField]
		private IAPPriceView _iapPriceView;

		// Token: 0x04002554 RID: 9556
		[SerializeField]
		private GameObject _freeText;

		// Token: 0x04002555 RID: 9557
		[SerializeField]
		private Button _button;

		// Token: 0x04002556 RID: 9558
		[SerializeField]
		private Transform _iapTextContainer;

		// Token: 0x04002557 RID: 9559
		[SerializeField]
		private Transform _iapLockedPosition;

		// Token: 0x04002558 RID: 9560
		[SerializeField]
		private Transform _iapUnlockedPosition;

		// Token: 0x04002559 RID: 9561
		[SerializeField]
		private Transform _freeTextLockedPosition;

		// Token: 0x0400255A RID: 9562
		[SerializeField]
		private Transform _freeTextUnlockedPosition;

		// Token: 0x0400255B RID: 9563
		[SerializeField]
		private EndlessPortalAnimationConfig _animationConfig;

		// Token: 0x0400255C RID: 9564
		private IAPConfigModel _iapConfigModel;

		// Token: 0x0400255D RID: 9565
		private EndlessPortalService _endlessPortalService;

		// Token: 0x0400255E RID: 9566
		private bool _isUnlocked;

		// Token: 0x0400255F RID: 9567
		private bool _isIAP;
	}
}
