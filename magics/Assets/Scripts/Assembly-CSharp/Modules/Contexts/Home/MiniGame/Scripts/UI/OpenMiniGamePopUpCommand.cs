using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.MiniGame.Scripts.UI
{
	// Token: 0x02000845 RID: 2117
	public class OpenMiniGamePopUpCommand : ICommand
	{
		// Token: 0x06004459 RID: 17497 RVA: 0x0001680B File Offset: 0x00014A0B
		public OpenMiniGamePopUpCommand(MiniGamePopUpImpressionSource source)
		{
		}

		// Token: 0x0600445A RID: 17498 RVA: 0x00016813 File Offset: 0x00014A13
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x0600445B RID: 17499 RVA: 0x00016816 File Offset: 0x00014A16
		public void Dispose()
		{
		}

		// Token: 0x040026FB RID: 9979
		private readonly MiniGamePopUpImpressionSource _source;
	}
}
