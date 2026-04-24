using System;
using System.Threading.Tasks;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;

namespace Modules.Contexts.Application.Ban
{
	// Token: 0x02000C12 RID: 3090
	public class BanPopupArgs : PopUpArguments
	{
		// Token: 0x04003E1E RID: 15902
		public TaskCompletionSource<bool> Tcs;
	}
}
