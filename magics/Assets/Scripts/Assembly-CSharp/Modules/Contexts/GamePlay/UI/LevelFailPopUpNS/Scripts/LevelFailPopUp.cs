using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.ImageNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts
{
	// Token: 0x020002FC RID: 764
	public class LevelFailPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06000E07 RID: 3591 RVA: 0x00005500 File Offset: 0x00003700
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x00005502 File Offset: 0x00003702
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x00005505 File Offset: 0x00003705
		private void ShowLevelFailedBanner()
		{
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x00005507 File Offset: 0x00003707
		private void OnBannerLeave()
		{
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x00005509 File Offset: 0x00003709
		private void ShowAndIterateLevelFailedContainers()
		{
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x0000550B File Offset: 0x0000370B
		public void HidePanelWithAnimation()
		{
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x0000550D File Offset: 0x0000370D
		public void ShowPanelWithAnimation()
		{
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x0000550F File Offset: 0x0000370F
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x00005512 File Offset: 0x00003712
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x0400070B RID: 1803
		[SerializeField]
		private List<AreYouSureContainer> _areYouSureContainers;

		// Token: 0x0400070C RID: 1804
		[SerializeField]
		private GameObject _levelFailedBanner;

		// Token: 0x0400070D RID: 1805
		[SerializeField]
		private AnimationController _animationController;

		// Token: 0x0400070E RID: 1806
		[SerializeField]
		private GameObject _panelRoot;

		// Token: 0x0400070F RID: 1807
		[SerializeField]
		private Image _backgroundImage;

		// Token: 0x04000710 RID: 1808
		[SerializeField]
		private Image _levelShowBackgroundImage;

		// Token: 0x04000711 RID: 1809
		[SerializeField]
		private Button _hidePanelButton;

		// Token: 0x04000712 RID: 1810
		[SerializeField]
		private Button _showPanelButton;
	}
}
