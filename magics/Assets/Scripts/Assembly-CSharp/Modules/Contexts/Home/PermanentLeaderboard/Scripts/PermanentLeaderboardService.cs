using System;
using System.Collections.Generic;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.PermanentLeaderboard.Scripts
{
	// Token: 0x02000758 RID: 1880
	public class PermanentLeaderboardService : IRestartableService, IService, IInitializable, IDisposable, IIntervalUpdate, ILateLoginService
	{
		// Token: 0x06003B27 RID: 15143 RVA: 0x0001388B File Offset: 0x00011A8B
		public PermanentLeaderboardService(PermanentLeaderboardRemoteService permanentLeaderboardRemoteService, PermanentLeaderboardDataService permanentLeaderboardDataService, CustomUpdater customUpdater, RemoteConfigs remoteConfigs)
		{
		}

		// Token: 0x06003B28 RID: 15144 RVA: 0x00013893 File Offset: 0x00011A93
		public void Initialize()
		{
		}

		// Token: 0x06003B29 RID: 15145 RVA: 0x00013895 File Offset: 0x00011A95
		public void Dispose()
		{
		}

		// Token: 0x06003B2A RID: 15146 RVA: 0x00013897 File Offset: 0x00011A97
		public void IntervalUpdate()
		{
		}

		// Token: 0x06003B2B RID: 15147 RVA: 0x00013899 File Offset: 0x00011A99
		private void OnLevelWin()
		{
		}

		// Token: 0x06003B2C RID: 15148 RVA: 0x0001389B File Offset: 0x00011A9B
		private void UpdateLeaderboard()
		{
		}

		// Token: 0x06003B2D RID: 15149 RVA: 0x0001389D File Offset: 0x00011A9D
		private void UpdateLeaderboardAsFlatBuffer()
		{
		}

		// Token: 0x06003B2E RID: 15150 RVA: 0x0001389F File Offset: 0x00011A9F
		private void UpdateLeaderboardAsJson()
		{
		}

		// Token: 0x06003B2F RID: 15151 RVA: 0x000138A1 File Offset: 0x00011AA1
		public List<LeaderboardPlayer> GetWorldLeaderboard()
		{
			return null;
		}

		// Token: 0x06003B30 RID: 15152 RVA: 0x000138A4 File Offset: 0x00011AA4
		public List<LeaderboardPlayer> GetCountryLeaderboard()
		{
			return null;
		}

		// Token: 0x040021EC RID: 8684
		private PermanentLeaderboardRemoteService _permanentLeaderboardRemoteService;

		// Token: 0x040021ED RID: 8685
		private PermanentLeaderboardDataService _permanentLeaderboardDataService;

		// Token: 0x040021EE RID: 8686
		private CustomUpdater _customUpdater;

		// Token: 0x040021EF RID: 8687
		private readonly RemoteConfigs _remoteConfigs;

		// Token: 0x040021F0 RID: 8688
		private bool _shouldSyncLeaderboard;
	}
}
