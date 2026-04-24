using System;
using System.Collections.Generic;
using Modules.Contexts.Home.DuckFestival.Scripts.UI;

namespace Modules.Contexts.Home.DuckFestival.Scripts
{
	// Token: 0x02000A12 RID: 2578
	public class DuckFestivalModel
	{
		// Token: 0x17001059 RID: 4185
		// (get) Token: 0x060056E9 RID: 22249 RVA: 0x0001C6CF File Offset: 0x0001A8CF
		// (set) Token: 0x060056EA RID: 22250 RVA: 0x0001C6D7 File Offset: 0x0001A8D7
		public long StartDate { get; set; }

		// Token: 0x1700105A RID: 4186
		// (get) Token: 0x060056EB RID: 22251 RVA: 0x0001C6E0 File Offset: 0x0001A8E0
		// (set) Token: 0x060056EC RID: 22252 RVA: 0x0001C6E8 File Offset: 0x0001A8E8
		public long EndDate { get; set; }

		// Token: 0x1700105B RID: 4187
		// (get) Token: 0x060056ED RID: 22253 RVA: 0x0001C6F1 File Offset: 0x0001A8F1
		// (set) Token: 0x060056EE RID: 22254 RVA: 0x0001C6F9 File Offset: 0x0001A8F9
		public string LeaderboardId { get; set; }

		// Token: 0x1700105C RID: 4188
		// (get) Token: 0x060056EF RID: 22255 RVA: 0x0001C702 File Offset: 0x0001A902
		// (set) Token: 0x060056F0 RID: 22256 RVA: 0x0001C70A File Offset: 0x0001A90A
		public string TournamentId { get; set; }

		// Token: 0x1700105D RID: 4189
		// (get) Token: 0x060056F1 RID: 22257 RVA: 0x0001C713 File Offset: 0x0001A913
		// (set) Token: 0x060056F2 RID: 22258 RVA: 0x0001C71B File Offset: 0x0001A91B
		public int? LastClaimedStep { get; set; }

		// Token: 0x1700105E RID: 4190
		// (get) Token: 0x060056F3 RID: 22259 RVA: 0x0001C724 File Offset: 0x0001A924
		// (set) Token: 0x060056F4 RID: 22260 RVA: 0x0001C72C File Offset: 0x0001A92C
		public bool IsFinished { get; set; }

		// Token: 0x1700105F RID: 4191
		// (get) Token: 0x060056F5 RID: 22261 RVA: 0x0001C735 File Offset: 0x0001A935
		// (set) Token: 0x060056F6 RID: 22262 RVA: 0x0001C73D File Offset: 0x0001A93D
		public bool IsClaimed { get; set; }

		// Token: 0x17001060 RID: 4192
		// (get) Token: 0x060056F7 RID: 22263 RVA: 0x0001C746 File Offset: 0x0001A946
		// (set) Token: 0x060056F8 RID: 22264 RVA: 0x0001C74E File Offset: 0x0001A94E
		public int Progress { get; set; }

		// Token: 0x17001061 RID: 4193
		// (get) Token: 0x060056F9 RID: 22265 RVA: 0x0001C757 File Offset: 0x0001A957
		// (set) Token: 0x060056FA RID: 22266 RVA: 0x0001C75F File Offset: 0x0001A95F
		public bool IsIntroduced { get; set; }

		// Token: 0x17001062 RID: 4194
		// (get) Token: 0x060056FB RID: 22267 RVA: 0x0001C768 File Offset: 0x0001A968
		// (set) Token: 0x060056FC RID: 22268 RVA: 0x0001C770 File Offset: 0x0001A970
		public bool IsInfoIntroduced { get; set; }

		// Token: 0x17001063 RID: 4195
		// (get) Token: 0x060056FD RID: 22269 RVA: 0x0001C779 File Offset: 0x0001A979
		// (set) Token: 0x060056FE RID: 22270 RVA: 0x0001C781 File Offset: 0x0001A981
		public bool IsJoinWindowEnded { get; set; }

		// Token: 0x17001064 RID: 4196
		// (get) Token: 0x060056FF RID: 22271 RVA: 0x0001C78A File Offset: 0x0001A98A
		// (set) Token: 0x06005700 RID: 22272 RVA: 0x0001C792 File Offset: 0x0001A992
		public List<DuckFestivalLeaderboardPlayer> Players { get; set; }

		// Token: 0x17001065 RID: 4197
		// (get) Token: 0x06005701 RID: 22273 RVA: 0x0001C79B File Offset: 0x0001A99B
		// (set) Token: 0x06005702 RID: 22274 RVA: 0x0001C7A3 File Offset: 0x0001A9A3
		public int LastSeenLeaderboardRank { get; set; }

		// Token: 0x17001066 RID: 4198
		// (get) Token: 0x06005703 RID: 22275 RVA: 0x0001C7AC File Offset: 0x0001A9AC
		// (set) Token: 0x06005704 RID: 22276 RVA: 0x0001C7B4 File Offset: 0x0001A9B4
		public List<DuckFestivalProgressModel> CompletedProgressModels { get; set; }

		// Token: 0x17001067 RID: 4199
		// (get) Token: 0x06005705 RID: 22277 RVA: 0x0001C7BD File Offset: 0x0001A9BD
		// (set) Token: 0x06005706 RID: 22278 RVA: 0x0001C7C5 File Offset: 0x0001A9C5
		public DuckFestivalProgressModel ActiveProgressModel { get; set; }

		// Token: 0x17001068 RID: 4200
		// (get) Token: 0x06005707 RID: 22279 RVA: 0x0001C7CE File Offset: 0x0001A9CE
		// (set) Token: 0x06005708 RID: 22280 RVA: 0x0001C7D6 File Offset: 0x0001A9D6
		public int LastSeenLeaderboardProgress { get; set; }

		// Token: 0x17001069 RID: 4201
		// (get) Token: 0x06005709 RID: 22281 RVA: 0x0001C7DF File Offset: 0x0001A9DF
		// (set) Token: 0x0600570A RID: 22282 RVA: 0x0001C7E7 File Offset: 0x0001A9E7
		public long AvgProgress { get; set; }

		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x0600570B RID: 22283 RVA: 0x0001C7F0 File Offset: 0x0001A9F0
		// (set) Token: 0x0600570C RID: 22284 RVA: 0x0001C7F8 File Offset: 0x0001A9F8
		public int Elo { get; set; }

		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x0600570D RID: 22285 RVA: 0x0001C801 File Offset: 0x0001AA01
		// (set) Token: 0x0600570E RID: 22286 RVA: 0x0001C809 File Offset: 0x0001AA09
		public int PreviousElo { get; set; }

		// Token: 0x1700106C RID: 4204
		// (get) Token: 0x0600570F RID: 22287 RVA: 0x0001C812 File Offset: 0x0001AA12
		// (set) Token: 0x06005710 RID: 22288 RVA: 0x0001C81A File Offset: 0x0001AA1A
		public long JoinWindowEndEpoch { get; set; }
	}
}
