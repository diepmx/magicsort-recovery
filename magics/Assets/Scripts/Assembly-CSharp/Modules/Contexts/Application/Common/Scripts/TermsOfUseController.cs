using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Application.Common.Scripts
{
	// Token: 0x02000C05 RID: 3077
	public class TermsOfUseController : MonoBehaviour
	{
		// Token: 0x06006C77 RID: 27767 RVA: 0x00022CD2 File Offset: 0x00020ED2
		public void Show()
		{
		}

		// Token: 0x06006C78 RID: 27768 RVA: 0x00022CD4 File Offset: 0x00020ED4
		private void CompleteShowTask()
		{
		}

		// Token: 0x06006C79 RID: 27769 RVA: 0x00022CD6 File Offset: 0x00020ED6
		public Task GetCloseTask()
		{
			return null;
		}

		// Token: 0x04003E06 RID: 15878
		[SerializeField]
		private Button _termsOfUseButton;

		// Token: 0x04003E07 RID: 15879
		[SerializeField]
		private Button _privacyPolicyButton;

		// Token: 0x04003E08 RID: 15880
		[SerializeField]
		private Button _privacyPolicyButton2;

		// Token: 0x04003E09 RID: 15881
		[SerializeField]
		private Button _confirmButton;

		// Token: 0x04003E0A RID: 15882
		private TaskCompletionSource<bool> _showTaskCompletionSource;
	}
}
