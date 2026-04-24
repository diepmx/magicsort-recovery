using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.Teams.Scripts.UI.Commands
{
	// Token: 0x0200059F RID: 1439
	public abstract class TeamsCommandBase : ICommand
	{
		// Token: 0x06002B53 RID: 11091
		public abstract Task ExecuteAsync();

		// Token: 0x06002B54 RID: 11092
		public abstract void Dispose();

		// Token: 0x06002B55 RID: 11093 RVA: 0x0000E677 File Offset: 0x0000C877
		protected void ProcessErrorCode(int errorCode)
		{
		}

		// Token: 0x06002B56 RID: 11094 RVA: 0x0000E679 File Offset: 0x0000C879
		private void ShowErrorPopup(int errorCode)
		{
		}
	}
}
