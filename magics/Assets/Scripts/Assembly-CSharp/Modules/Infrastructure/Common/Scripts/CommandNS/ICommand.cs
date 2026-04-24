using System;
using System.Threading.Tasks;

namespace Modules.Infrastructure.Common.Scripts.CommandNS
{
	// Token: 0x020002C1 RID: 705
	public interface ICommand
	{
		// Token: 0x06000CC8 RID: 3272
		Task ExecuteAsync();

		// Token: 0x06000CC9 RID: 3273
		void Dispose();
	}
}
