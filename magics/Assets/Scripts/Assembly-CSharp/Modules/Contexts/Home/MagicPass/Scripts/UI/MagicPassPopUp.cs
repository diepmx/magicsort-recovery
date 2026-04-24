using System;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x02000903 RID: 2307
	public class MagicPassPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06004C6F RID: 19567 RVA: 0x00018FA1 File Offset: 0x000171A1
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06004C70 RID: 19568 RVA: 0x00018FA3 File Offset: 0x000171A3
		private void UpdateActivateButtonView()
		{
		}

		// Token: 0x06004C71 RID: 19569 RVA: 0x00018FA5 File Offset: 0x000171A5
		private void PlayProgressAnimation()
		{
		}

		// Token: 0x06004C72 RID: 19570 RVA: 0x00018FA7 File Offset: 0x000171A7
		private void UpdateLastSeenProgress()
		{
		}

		// Token: 0x06004C73 RID: 19571 RVA: 0x00018FA9 File Offset: 0x000171A9
		private void UpdateViewModel()
		{
		}

		// Token: 0x06004C74 RID: 19572 RVA: 0x00018FAB File Offset: 0x000171AB
		private void OnMagicPassActivated()
		{
		}

		// Token: 0x06004C75 RID: 19573 RVA: 0x00018FAD File Offset: 0x000171AD
		private void OnStepClaimed(int step)
		{
		}

		// Token: 0x06004C76 RID: 19574 RVA: 0x00018FAF File Offset: 0x000171AF
		private void OnInfoButtonClicked()
		{
		}

		// Token: 0x06004C77 RID: 19575 RVA: 0x00018FB1 File Offset: 0x000171B1
		private void OpenInfoPopUp(MagicPassInfoPopUpImpressionSource source)
		{
		}

		// Token: 0x06004C78 RID: 19576 RVA: 0x00018FB3 File Offset: 0x000171B3
		private void OnActivateButtonClicked()
		{
		}

		// Token: 0x06004C79 RID: 19577 RVA: 0x00018FB5 File Offset: 0x000171B5
		private void OpenActivationPopUp(MagicPassActivationSource source)
		{
		}

		// Token: 0x06004C7A RID: 19578 RVA: 0x00018FB7 File Offset: 0x000171B7
		private void SetInputBlockerActive(bool isActive)
		{
		}

		// Token: 0x06004C7B RID: 19579 RVA: 0x00018FB9 File Offset: 0x000171B9
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06004C7C RID: 19580 RVA: 0x00018FBC File Offset: 0x000171BC
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06004C7D RID: 19581 RVA: 0x00018FBF File Offset: 0x000171BF
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002BE9 RID: 11241
		[SerializeField]
		private MagicPassRewardsSwipeController _swipeController;

		// Token: 0x04002BEA RID: 11242
		[SerializeField]
		private MagicPassProgressBarView _progressBarView;

		// Token: 0x04002BEB RID: 11243
		[SerializeField]
		private Timer _timer;

		// Token: 0x04002BEC RID: 11244
		[SerializeField]
		private Button _infoButton;

		// Token: 0x04002BED RID: 11245
		[SerializeField]
		private Button _activateButton;

		// Token: 0x04002BEE RID: 11246
		[SerializeField]
		private Transform _activateButtonParent;

		// Token: 0x04002BEF RID: 11247
		[SerializeField]
		private Transform _activatedButtonParent;

		// Token: 0x04002BF0 RID: 11248
		[SerializeField]
		private Transform _inputBlocker;

		// Token: 0x04002BF1 RID: 11249
		[SerializeField]
		private MagicPassAnimationConfig _animationConfig;

		// Token: 0x04002BF2 RID: 11250
		private MagicPassService _service;

		// Token: 0x04002BF3 RID: 11251
		private MagicPassViewModel _viewModel;

		// Token: 0x04002BF4 RID: 11252
		private Sequence _progressSequence;

		// Token: 0x04002BF5 RID: 11253
		private bool _playIntroduction;

		// Token: 0x04002BF6 RID: 11254
		private bool _playInfoIntroduction;

		// Token: 0x04002BF7 RID: 11255
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
