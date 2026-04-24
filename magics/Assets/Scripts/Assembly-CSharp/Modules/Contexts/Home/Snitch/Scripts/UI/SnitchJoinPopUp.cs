using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Snitch.Scripts.UI
{
	// Token: 0x02000664 RID: 1636
	public class SnitchJoinPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x060030EF RID: 12527 RVA: 0x000101A6 File Offset: 0x0000E3A6
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060030F0 RID: 12528 RVA: 0x000101A8 File Offset: 0x0000E3A8
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060030F1 RID: 12529 RVA: 0x000101AB File Offset: 0x0000E3AB
		private void PlayFirstShowEverAnimations()
		{
		}

		// Token: 0x060030F2 RID: 12530 RVA: 0x000101AD File Offset: 0x0000E3AD
		private Task OpenAutomaticallyInfoPopUp()
		{
			return null;
		}

		// Token: 0x060030F3 RID: 12531 RVA: 0x000101B0 File Offset: 0x0000E3B0
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060030F4 RID: 12532 RVA: 0x000101B3 File Offset: 0x0000E3B3
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04001BBF RID: 7103
		private SnitchService _snitchService;

		// Token: 0x04001BC0 RID: 7104
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04001BC1 RID: 7105
		[SerializeField]
		private SnitchProgressView _progressView;
	}
}
