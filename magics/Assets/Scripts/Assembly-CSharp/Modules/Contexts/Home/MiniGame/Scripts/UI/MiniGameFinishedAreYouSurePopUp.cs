using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.UI
{
	// Token: 0x0200084A RID: 2122
	public class MiniGameFinishedAreYouSurePopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x0600447C RID: 17532 RVA: 0x00016884 File Offset: 0x00014A84
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x0600447D RID: 17533 RVA: 0x00016886 File Offset: 0x00014A86
		private void OnPlayOnButtonClicked()
		{
		}

		// Token: 0x0600447E RID: 17534 RVA: 0x00016888 File Offset: 0x00014A88
		private void OnQuitButtonClicked()
		{
		}

		// Token: 0x0600447F RID: 17535 RVA: 0x0001688A File Offset: 0x00014A8A
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06004480 RID: 17536 RVA: 0x0001688D File Offset: 0x00014A8D
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06004481 RID: 17537 RVA: 0x00016890 File Offset: 0x00014A90
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002713 RID: 10003
		[SerializeField]
		private Button _playOnButton;

		// Token: 0x04002714 RID: 10004
		[SerializeField]
		private Button _quitOnButton;

		// Token: 0x04002715 RID: 10005
		private TaskCompletionSource<bool> _popupDisplayFlow;
	}
}
