using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x02000684 RID: 1668
	public class ShowSkyJumpWithStagePopupSequenceCommand : ICommand
	{
		// Token: 0x06003261 RID: 12897 RVA: 0x00010972 File Offset: 0x0000EB72
		public ShowSkyJumpWithStagePopupSequenceCommand(SkyJumpWithStageImpressionSource impressionSource)
		{
		}

		// Token: 0x06003262 RID: 12898 RVA: 0x0001097A File Offset: 0x0000EB7A
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06003263 RID: 12899 RVA: 0x0001097D File Offset: 0x0000EB7D
		private Task Open()
		{
			return null;
		}

		// Token: 0x06003264 RID: 12900 RVA: 0x00010980 File Offset: 0x0000EB80
		public void Dispose()
		{
		}

		// Token: 0x04001C58 RID: 7256
		private readonly SkyJumpWithStageImpressionSource _impressionSource;
	}
}
