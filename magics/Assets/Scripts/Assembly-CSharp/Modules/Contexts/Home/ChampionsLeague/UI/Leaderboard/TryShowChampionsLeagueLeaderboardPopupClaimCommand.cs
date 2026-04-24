using System;
using System.Threading;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Levels.Scripts.Serialization;
using Modules.Contexts.Home.ChampionsLeague.Services;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.Home.ChampionsLeague.UI.Leaderboard
{
	// Token: 0x02000AD7 RID: 2775
	public class TryShowChampionsLeagueLeaderboardPopupClaimCommand : IReturnToHomeSequenceCommand, ICommand
	{
		// Token: 0x06005DB7 RID: 23991 RVA: 0x0001E79C File Offset: 0x0001C99C
		public void Initialize(CancellationToken cancellationToken, LevelAndLevelConfigModel lastWinLevelAndLevelConfigModel)
		{
		}

		// Token: 0x06005DB8 RID: 23992 RVA: 0x0001E79E File Offset: 0x0001C99E
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x06005DB9 RID: 23993 RVA: 0x0001E7A1 File Offset: 0x0001C9A1
		private Task Open()
		{
			return null;
		}

		// Token: 0x06005DBA RID: 23994 RVA: 0x0001E7A4 File Offset: 0x0001C9A4
		public void Dispose()
		{
		}

		// Token: 0x06005DBB RID: 23995 RVA: 0x0001E7A6 File Offset: 0x0001C9A6
		private bool CanShowLeaderboardPopup()
		{
			return false;
		}

		// Token: 0x06005DBC RID: 23996 RVA: 0x0001E7A9 File Offset: 0x0001C9A9
		public bool IsSkippable()
		{
			return false;
		}

		// Token: 0x06005DBD RID: 23997 RVA: 0x0001E7AC File Offset: 0x0001C9AC
		public bool ShouldTerminateTheFlow()
		{
			return false;
		}

		// Token: 0x17001178 RID: 4472
		// (get) Token: 0x06005DBE RID: 23998 RVA: 0x0001E7AF File Offset: 0x0001C9AF
		public bool ShouldShowForce
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001179 RID: 4473
		// (get) Token: 0x06005DBF RID: 23999 RVA: 0x0001E7B2 File Offset: 0x0001C9B2
		// (set) Token: 0x06005DC0 RID: 24000 RVA: 0x0001E7BA File Offset: 0x0001C9BA
		public bool IsShowed { get; private set; }

		// Token: 0x1700117A RID: 4474
		// (get) Token: 0x06005DC1 RID: 24001 RVA: 0x0001E7C3 File Offset: 0x0001C9C3
		public bool IsShowPopup
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040036AC RID: 13996
		private ChampionsLeagueService _championsLeagueService;
	}
}
