using System;
using System.Threading.Tasks;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts
{
	// Token: 0x020002F8 RID: 760
	public abstract class EndGameOfferButtonController : MonoBehaviour
	{
		// Token: 0x06000DF1 RID: 3569 RVA: 0x0000549D File Offset: 0x0000369D
		public Task<bool> WaitForButtonResponse()
		{
			return null;
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x000054A0 File Offset: 0x000036A0
		protected void SetCancellationToken(bool result)
		{
		}

		// Token: 0x06000DF3 RID: 3571
		public abstract void Initialize();

		// Token: 0x06000DF4 RID: 3572
		protected abstract void RegisterButtons();

		// Token: 0x06000DF5 RID: 3573
		protected abstract void UnregisterButtons();

		// Token: 0x04000700 RID: 1792
		private TaskCompletionSource<bool> _completionSource;
	}
}
