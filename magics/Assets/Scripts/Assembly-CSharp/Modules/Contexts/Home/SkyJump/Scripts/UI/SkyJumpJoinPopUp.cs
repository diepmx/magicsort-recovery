using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006C5 RID: 1733
	public class SkyJumpJoinPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06003645 RID: 13893 RVA: 0x000121C9 File Offset: 0x000103C9
		private void Awake()
		{
		}

		// Token: 0x06003646 RID: 13894 RVA: 0x000121CB File Offset: 0x000103CB
		private void OnDestroy()
		{
		}

		// Token: 0x06003647 RID: 13895 RVA: 0x000121CD File Offset: 0x000103CD
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06003648 RID: 13896 RVA: 0x000121CF File Offset: 0x000103CF
		private void OnJoinJoinButtonDown()
		{
		}

		// Token: 0x06003649 RID: 13897 RVA: 0x000121D1 File Offset: 0x000103D1
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x0600364A RID: 13898 RVA: 0x000121D4 File Offset: 0x000103D4
		public Task Hide()
		{
			return null;
		}

		// Token: 0x0600364B RID: 13899 RVA: 0x000121D7 File Offset: 0x000103D7
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04001E6A RID: 7786
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04001E6B RID: 7787
		[SerializeField]
		private Button _joinButton;

		// Token: 0x04001E6C RID: 7788
		[SerializeField]
		private GameObject _joinableUIContainer;

		// Token: 0x04001E6D RID: 7789
		[SerializeField]
		private GameObject _notJoinableUIContainer;

		// Token: 0x04001E6E RID: 7790
		private SkyJumpService _skyJumpService;

		// Token: 0x04001E6F RID: 7791
		private SkyJumpJoinPopUpArguments _popUpArguments;
	}
}
