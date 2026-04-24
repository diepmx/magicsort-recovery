using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x02000683 RID: 1667
	public class ShowSkyJumpWithStagePopupSequenceAutoCommand : ICommand
	{
		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x0600325B RID: 12891 RVA: 0x00010951 File Offset: 0x0000EB51
		// (set) Token: 0x0600325C RID: 12892 RVA: 0x00010959 File Offset: 0x0000EB59
		public bool IsShowed { get; private set; }

		// Token: 0x0600325D RID: 12893 RVA: 0x00010962 File Offset: 0x0000EB62
		public ShowSkyJumpWithStagePopupSequenceAutoCommand(SkyJumpWithStageImpressionSource impressionSource)
		{
		}

		// Token: 0x0600325E RID: 12894 RVA: 0x0001096A File Offset: 0x0000EB6A
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x0600325F RID: 12895 RVA: 0x0001096D File Offset: 0x0000EB6D
		private Task Open()
		{
			return null;
		}

		// Token: 0x06003260 RID: 12896 RVA: 0x00010970 File Offset: 0x0000EB70
		public void Dispose()
		{
		}

		// Token: 0x04001C57 RID: 7255
		private readonly SkyJumpWithStageImpressionSource _impressionSource;
	}
}
