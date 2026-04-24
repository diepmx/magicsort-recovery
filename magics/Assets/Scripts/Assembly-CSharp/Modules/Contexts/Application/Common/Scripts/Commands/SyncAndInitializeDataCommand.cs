using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;
using Modules.Infrastructure.DI.Injection;

namespace Modules.Contexts.Application.Common.Scripts.Commands
{
	// Token: 0x02000C10 RID: 3088
	public class SyncAndInitializeDataCommand : ICommand
	{
		// Token: 0x06006C9A RID: 27802 RVA: 0x00022D65 File Offset: 0x00020F65
		public SyncAndInitializeDataCommand(Container container)
		{
		}

		// Token: 0x06006C9B RID: 27803 RVA: 0x00022D6D File Offset: 0x00020F6D
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06006C9C RID: 27804 RVA: 0x00022D70 File Offset: 0x00020F70
		public void Dispose()
		{
		}

		// Token: 0x04003E1A RID: 15898
		private Container _container;
	}
}
