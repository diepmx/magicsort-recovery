using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.DI.Injection;

namespace Modules.Contexts.Application.Common.Scripts.Commands
{
	// Token: 0x02000C0F RID: 3087
	public class StartSDKsCommand : ICommand
	{
		// Token: 0x06006C97 RID: 27799 RVA: 0x00022D58 File Offset: 0x00020F58
		public StartSDKsCommand(Container container, ApplicationContextMonoReferences applicationContextMonoReferences)
		{
		}

		// Token: 0x06006C98 RID: 27800 RVA: 0x00022D60 File Offset: 0x00020F60
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06006C99 RID: 27801 RVA: 0x00022D63 File Offset: 0x00020F63
		public void Dispose()
		{
		}

		// Token: 0x04003E18 RID: 15896
		private Container _container;

		// Token: 0x04003E19 RID: 15897
		private ApplicationContextMonoReferences _applicationContextMonoReferences;
	}
}
