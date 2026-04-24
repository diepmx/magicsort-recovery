using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.SkyJump.Scripts
{
	// Token: 0x020006A2 RID: 1698
	public class ShowSkyJumpJoinPopup : ICommand
	{
		// Token: 0x06003422 RID: 13346 RVA: 0x000113CF File Offset: 0x0000F5CF
		public ShowSkyJumpJoinPopup(SkyJumpImpressionSource impressionSource)
		{
		}

		// Token: 0x06003423 RID: 13347 RVA: 0x000113D7 File Offset: 0x0000F5D7
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06003424 RID: 13348 RVA: 0x000113DA File Offset: 0x0000F5DA
		public void Dispose()
		{
		}

		// Token: 0x04001D79 RID: 7545
		private readonly SkyJumpImpressionSource _impressionSource;
	}
}
