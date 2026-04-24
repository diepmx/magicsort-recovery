using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Application.Common.Scripts
{
	// Token: 0x02000C02 RID: 3074
	public class RestartGameCommand : ICommand
	{
		// Token: 0x06006C67 RID: 27751 RVA: 0x00022C9E File Offset: 0x00020E9E
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06006C68 RID: 27752 RVA: 0x00022CA1 File Offset: 0x00020EA1
		public void Dispose()
		{
		}

		// Token: 0x06006C69 RID: 27753 RVA: 0x00022CA3 File Offset: 0x00020EA3
		private Task OpenScene(string scene)
		{
			return null;
		}
	}
}
