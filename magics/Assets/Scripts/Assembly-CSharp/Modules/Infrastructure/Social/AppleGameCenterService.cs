using System;
using System.Threading.Tasks;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Infrastructure.Social
{
	// Token: 0x020000CC RID: 204
	public class AppleGameCenterService : IService, IInitializable, IDisposable
	{
		// Token: 0x06000524 RID: 1316 RVA: 0x000032C2 File Offset: 0x000014C2
		public void Initialize()
		{
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x000032C4 File Offset: 0x000014C4
		public void Dispose()
		{
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x000032C6 File Offset: 0x000014C6
		public bool IsEnabled()
		{
			return false;
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x000032C9 File Offset: 0x000014C9
		public Task Login()
		{
			return null;
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x000032CC File Offset: 0x000014CC
		private Task<bool> EnsurePlayerSignedIn()
		{
			return null;
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x000032CF File Offset: 0x000014CF
		public bool IsPlayerSignedIn()
		{
			return false;
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x000032D2 File Offset: 0x000014D2
		private void InitializeLeaderboardAndAchievements()
		{
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x000032D4 File Offset: 0x000014D4
		private void OnLevelWin()
		{
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x000032D6 File Offset: 0x000014D6
		private void UpdateLeaderboard(long score)
		{
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x000032D8 File Offset: 0x000014D8
		private void UnlockAchievement(string achievementId)
		{
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x000032DA File Offset: 0x000014DA
		private void UnlockPastAchievements(int playerLevel)
		{
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x000032DC File Offset: 0x000014DC
		public void OpenGameCenterDashboard()
		{
		}

		// Token: 0x040002BB RID: 699
		private string _signature;

		// Token: 0x040002BC RID: 700
		private string _teamPlayerId;

		// Token: 0x040002BD RID: 701
		private string _salt;

		// Token: 0x040002BE RID: 702
		private string _publicKeyURL;

		// Token: 0x040002BF RID: 703
		private ulong _timestamp;

		// Token: 0x040002C0 RID: 704
		private const string leaderboard_id = "leaderboard_level";

		// Token: 0x040002C1 RID: 705
		private const string achievement_id_prefix = "achievement_level_";

		// Token: 0x040002C2 RID: 706
		private const int achievement_min_level = 50;

		// Token: 0x040002C3 RID: 707
		private const int achievement_level_interval = 100;

		// Token: 0x040002C4 RID: 708
		private bool _isPlayerSignedIn;
	}
}
