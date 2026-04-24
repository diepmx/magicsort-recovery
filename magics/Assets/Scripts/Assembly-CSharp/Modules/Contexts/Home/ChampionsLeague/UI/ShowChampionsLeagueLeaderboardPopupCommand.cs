using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000ACB RID: 2763
	public class ShowChampionsLeagueLeaderboardPopupCommand : ICommand
	{
		// Token: 0x06005D7E RID: 23934 RVA: 0x0001E6C9 File Offset: 0x0001C8C9
		public ShowChampionsLeagueLeaderboardPopupCommand(bool shouldForceShowIncreaseProgressAnimation)
		{
		}

		// Token: 0x06005D7F RID: 23935 RVA: 0x0001E6D1 File Offset: 0x0001C8D1
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06005D80 RID: 23936 RVA: 0x0001E6D4 File Offset: 0x0001C8D4
		public void Dispose()
		{
		}

		// Token: 0x0400366C RID: 13932
		private readonly bool _shouldForceShowIncreaseProgressAnimation;
	}
}
