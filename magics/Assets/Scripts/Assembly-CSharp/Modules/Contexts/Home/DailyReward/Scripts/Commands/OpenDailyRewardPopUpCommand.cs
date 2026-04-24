using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.DailyReward.Scripts.Commands
{
	// Token: 0x02000A61 RID: 2657
	public class OpenDailyRewardPopUpCommand : ICommand
	{
		// Token: 0x06005A24 RID: 23076 RVA: 0x0001D818 File Offset: 0x0001BA18
		public OpenDailyRewardPopUpCommand(DailyRewardPopUpImpressionSource impressionSource)
		{
		}

		// Token: 0x06005A25 RID: 23077 RVA: 0x0001D820 File Offset: 0x0001BA20
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06005A26 RID: 23078 RVA: 0x0001D823 File Offset: 0x0001BA23
		public void Dispose()
		{
		}

		// Token: 0x040033B1 RID: 13233
		private readonly DailyRewardPopUpImpressionSource _impressionSource;
	}
}
