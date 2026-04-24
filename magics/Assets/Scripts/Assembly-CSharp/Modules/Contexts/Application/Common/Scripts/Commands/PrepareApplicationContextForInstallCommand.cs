using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Application.Common.Scripts.Commands
{
	// Token: 0x02000C0E RID: 3086
	public class PrepareApplicationContextForInstallCommand : ICommand
	{
		// Token: 0x06006C94 RID: 27796 RVA: 0x00022D4B File Offset: 0x00020F4B
		public PrepareApplicationContextForInstallCommand(ApplicationContextMonoReferences applicationContextMonoReferences)
		{
		}

		// Token: 0x06006C95 RID: 27797 RVA: 0x00022D53 File Offset: 0x00020F53
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06006C96 RID: 27798 RVA: 0x00022D56 File Offset: 0x00020F56
		public void Dispose()
		{
		}

		// Token: 0x04003E17 RID: 15895
		private readonly ApplicationContextMonoReferences _applicationContextMonoReferences;
	}
}
