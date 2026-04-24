using System;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Contexts.Home.MiniGame.Scripts.Board;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.UI
{
	// Token: 0x0200084E RID: 2126
	public class MiniGamePopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06004493 RID: 17555 RVA: 0x000168E4 File Offset: 0x00014AE4
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06004494 RID: 17556 RVA: 0x000168E6 File Offset: 0x00014AE6
		private void OnStageRewardClaimed(int stageIndex)
		{
		}

		// Token: 0x06004495 RID: 17557 RVA: 0x000168E8 File Offset: 0x00014AE8
		private void OnInfoButtonClicked()
		{
		}

		// Token: 0x06004496 RID: 17558 RVA: 0x000168EA File Offset: 0x00014AEA
		private void OpenInfoPopUp(MiniGameInfoPopUpImpressionSource source)
		{
		}

		// Token: 0x06004497 RID: 17559 RVA: 0x000168EC File Offset: 0x00014AEC
		private void OnCloseButtonClicked()
		{
		}

		// Token: 0x06004498 RID: 17560 RVA: 0x000168EE File Offset: 0x00014AEE
		private void UpdateLobbyButtonState()
		{
		}

		// Token: 0x06004499 RID: 17561 RVA: 0x000168F0 File Offset: 0x00014AF0
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x0600449A RID: 17562 RVA: 0x000168F3 File Offset: 0x00014AF3
		public Task Hide()
		{
			return null;
		}

		// Token: 0x0600449B RID: 17563 RVA: 0x000168F6 File Offset: 0x00014AF6
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002727 RID: 10023
		[SerializeField]
		private MiniGameController _controller;

		// Token: 0x04002728 RID: 10024
		[SerializeField]
		private MiniGameProgressBarView _progressBarView;

		// Token: 0x04002729 RID: 10025
		[SerializeField]
		private Timer _timer;

		// Token: 0x0400272A RID: 10026
		[SerializeField]
		private Button _infoButton;

		// Token: 0x0400272B RID: 10027
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400272C RID: 10028
		private MiniGameService _service;

		// Token: 0x0400272D RID: 10029
		private MiniGameViewModel _viewModel;

		// Token: 0x0400272E RID: 10030
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
