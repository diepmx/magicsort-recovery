using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts
{
	// Token: 0x0200066B RID: 1643
	public class ShowSkyJumpWithStageJoinPopup : ICommand
	{
		// Token: 0x06003139 RID: 12601 RVA: 0x00010306 File Offset: 0x0000E506
		public ShowSkyJumpWithStageJoinPopup(SkyJumpWithStageImpressionSource impressionSource)
		{
		}

		// Token: 0x0600313A RID: 12602 RVA: 0x0001030E File Offset: 0x0000E50E
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x0600313B RID: 12603 RVA: 0x00010311 File Offset: 0x0000E511
		public void Dispose()
		{
		}

		// Token: 0x04001BEA RID: 7146
		private readonly SkyJumpWithStageImpressionSource _impressionSource;
	}
}
