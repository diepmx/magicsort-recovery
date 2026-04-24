using System;
using System.Threading.Tasks;
using Modules.Contexts.Home.MagicPass.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.RefillPopUpNs.Scripts
{
	// Token: 0x020002DE RID: 734
	public class RefillPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06000D5C RID: 3420 RVA: 0x00005267 File Offset: 0x00003467
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x00005269 File Offset: 0x00003469
		private void OnMagicPassActivated()
		{
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x0000526B File Offset: 0x0000346B
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x0000526E File Offset: 0x0000346E
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x00005271 File Offset: 0x00003471
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x00005274 File Offset: 0x00003474
		private void Awake()
		{
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x00005276 File Offset: 0x00003476
		private void OnDestroy()
		{
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x00005278 File Offset: 0x00003478
		private void OnCloseButtonSelected()
		{
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x0000527A File Offset: 0x0000347A
		private void TryShowInviteFriends()
		{
		}

		// Token: 0x04000665 RID: 1637
		[SerializeField]
		private LifeRewardedButton _lifeRewardedButton;

		// Token: 0x04000666 RID: 1638
		[SerializeField]
		private RefillButton _refillButtonWithAd;

		// Token: 0x04000667 RID: 1639
		[SerializeField]
		private RefillButton _refillButtonWithoutAd;

		// Token: 0x04000668 RID: 1640
		[SerializeField]
		private RefillButton _refillButtonWithFreeLives;

		// Token: 0x04000669 RID: 1641
		[SerializeField]
		private FreeLivesButton _freeLivesButton;

		// Token: 0x0400066A RID: 1642
		[SerializeField]
		private GameObject _backgroundWithAd;

		// Token: 0x0400066B RID: 1643
		[SerializeField]
		private GameObject _backgroundWithoutAd;

		// Token: 0x0400066C RID: 1644
		[SerializeField]
		private GameObject _gameObjectWithAd;

		// Token: 0x0400066D RID: 1645
		[SerializeField]
		private GameObject _gameObjectWithoutAd;

		// Token: 0x0400066E RID: 1646
		[SerializeField]
		private GameObject _gameObjectWithFreeLives;

		// Token: 0x0400066F RID: 1647
		[SerializeField]
		private MagicPassOfferView _magicPassOfferView;

		// Token: 0x04000670 RID: 1648
		[SerializeField]
		private Button _closeButton;

		// Token: 0x04000671 RID: 1649
		private bool _fromClose;

		// Token: 0x04000672 RID: 1650
		private RefillButton _currentRefillButton;
	}
}
