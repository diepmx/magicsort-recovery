using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006BB RID: 1723
	public class ShowSkyJumpPopupSequenceCommand : ICommand
	{
		// Token: 0x0600353B RID: 13627 RVA: 0x000119D7 File Offset: 0x0000FBD7
		public ShowSkyJumpPopupSequenceCommand(SkyJumpImpressionSource impressionSource)
		{
		}

		// Token: 0x0600353C RID: 13628 RVA: 0x000119DF File Offset: 0x0000FBDF
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x0600353D RID: 13629 RVA: 0x000119E2 File Offset: 0x0000FBE2
		private Task Open()
		{
			return null;
		}

		// Token: 0x0600353E RID: 13630 RVA: 0x000119E5 File Offset: 0x0000FBE5
		public void Dispose()
		{
		}

		// Token: 0x04001DE2 RID: 7650
		private readonly SkyJumpImpressionSource _impressionSource;
	}
}
