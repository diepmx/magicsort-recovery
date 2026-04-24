using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.DI.Injection;

namespace Modules.Contexts.Application.Common.Scripts.Commands
{
	// Token: 0x02000C0A RID: 3082
	public class InitializeNotificationsCommand : ICommand
	{
		// Token: 0x06006C88 RID: 27784 RVA: 0x00022D17 File Offset: 0x00020F17
		public InitializeNotificationsCommand(Container container, ApplicationContextMonoReferences applicationContextMonoReferences)
		{
		}

		// Token: 0x06006C89 RID: 27785 RVA: 0x00022D1F File Offset: 0x00020F1F
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06006C8A RID: 27786 RVA: 0x00022D22 File Offset: 0x00020F22
		public void Dispose()
		{
		}

		// Token: 0x04003E0F RID: 15887
		private Container _container;

		// Token: 0x04003E10 RID: 15888
		private ApplicationContextMonoReferences _applicationContextMonoReferences;
	}
}
