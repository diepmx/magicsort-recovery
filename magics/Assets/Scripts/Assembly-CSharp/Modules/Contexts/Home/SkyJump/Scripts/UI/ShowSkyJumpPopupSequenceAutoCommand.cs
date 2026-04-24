using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006BA RID: 1722
	public class ShowSkyJumpPopupSequenceAutoCommand : ICommand
	{
		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x06003535 RID: 13621 RVA: 0x000119B6 File Offset: 0x0000FBB6
		// (set) Token: 0x06003536 RID: 13622 RVA: 0x000119BE File Offset: 0x0000FBBE
		public bool IsShowed { get; private set; }

		// Token: 0x06003537 RID: 13623 RVA: 0x000119C7 File Offset: 0x0000FBC7
		public ShowSkyJumpPopupSequenceAutoCommand(SkyJumpImpressionSource impressionSource)
		{
		}

		// Token: 0x06003538 RID: 13624 RVA: 0x000119CF File Offset: 0x0000FBCF
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06003539 RID: 13625 RVA: 0x000119D2 File Offset: 0x0000FBD2
		private Task Open()
		{
			return null;
		}

		// Token: 0x0600353A RID: 13626 RVA: 0x000119D5 File Offset: 0x0000FBD5
		public void Dispose()
		{
		}

		// Token: 0x04001DE1 RID: 7649
		private readonly SkyJumpImpressionSource _impressionSource;
	}
}
