using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.DI.Injection;

namespace Modules.Contexts.Application.Common.Scripts.Commands
{
	// Token: 0x02000C0C RID: 3084
	public class InstallAndInitializeApplicationContextServicesCommand : ICommand
	{
		// Token: 0x06006C8E RID: 27790 RVA: 0x00022D31 File Offset: 0x00020F31
		public InstallAndInitializeApplicationContextServicesCommand(Container container, ApplicationContextMonoReferences applicationContextMonoReferences)
		{
		}

		// Token: 0x06006C8F RID: 27791 RVA: 0x00022D39 File Offset: 0x00020F39
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06006C90 RID: 27792 RVA: 0x00022D3C File Offset: 0x00020F3C
		public void Dispose()
		{
		}

		// Token: 0x04003E11 RID: 15889
		private readonly Container _container;

		// Token: 0x04003E12 RID: 15890
		private readonly ApplicationContextMonoReferences _applicationContextMonoReferences;
	}
}
