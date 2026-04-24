using System;
using System.Collections.Generic;

namespace Modules.Contexts.Home.JetpackRace.Scripts
{
	// Token: 0x020009A7 RID: 2471
	[Serializable]
	public class JetPackRaceCacheModel
	{
		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x06005303 RID: 21251 RVA: 0x0001B107 File Offset: 0x00019307
		// (set) Token: 0x06005304 RID: 21252 RVA: 0x0001B10F File Offset: 0x0001930F
		public string TournamentId { get; set; }

		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x06005305 RID: 21253 RVA: 0x0001B118 File Offset: 0x00019318
		// (set) Token: 0x06005306 RID: 21254 RVA: 0x0001B120 File Offset: 0x00019320
		public int TournamentType { get; set; }

		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x06005307 RID: 21255 RVA: 0x0001B129 File Offset: 0x00019329
		// (set) Token: 0x06005308 RID: 21256 RVA: 0x0001B131 File Offset: 0x00019331
		public long StartTime { get; set; }

		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x06005309 RID: 21257 RVA: 0x0001B13A File Offset: 0x0001933A
		// (set) Token: 0x0600530A RID: 21258 RVA: 0x0001B142 File Offset: 0x00019342
		public long FinishTime { get; set; }

		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x0600530B RID: 21259 RVA: 0x0001B14B File Offset: 0x0001934B
		// (set) Token: 0x0600530C RID: 21260 RVA: 0x0001B153 File Offset: 0x00019353
		public bool IsFinished { get; set; }

		// Token: 0x17000F73 RID: 3955
		// (get) Token: 0x0600530D RID: 21261 RVA: 0x0001B15C File Offset: 0x0001935C
		// (set) Token: 0x0600530E RID: 21262 RVA: 0x0001B164 File Offset: 0x00019364
		public bool IsClaimed { get; set; }

		// Token: 0x17000F74 RID: 3956
		// (get) Token: 0x0600530F RID: 21263 RVA: 0x0001B16D File Offset: 0x0001936D
		// (set) Token: 0x06005310 RID: 21264 RVA: 0x0001B175 File Offset: 0x00019375
		public bool IsClaimedLocally { get; set; }

		// Token: 0x17000F75 RID: 3957
		// (get) Token: 0x06005311 RID: 21265 RVA: 0x0001B17E File Offset: 0x0001937E
		// (set) Token: 0x06005312 RID: 21266 RVA: 0x0001B186 File Offset: 0x00019386
		public int Score { get; set; }

		// Token: 0x17000F76 RID: 3958
		// (get) Token: 0x06005313 RID: 21267 RVA: 0x0001B18F File Offset: 0x0001938F
		// (set) Token: 0x06005314 RID: 21268 RVA: 0x0001B197 File Offset: 0x00019397
		public int MaxScoreReached { get; set; }

		// Token: 0x17000F77 RID: 3959
		// (get) Token: 0x06005315 RID: 21269 RVA: 0x0001B1A0 File Offset: 0x000193A0
		// (set) Token: 0x06005316 RID: 21270 RVA: 0x0001B1A8 File Offset: 0x000193A8
		public int LastSeenScore { get; set; }

		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x06005317 RID: 21271 RVA: 0x0001B1B1 File Offset: 0x000193B1
		// (set) Token: 0x06005318 RID: 21272 RVA: 0x0001B1B9 File Offset: 0x000193B9
		public int LastSeenBannerScore { get; set; }

		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x06005319 RID: 21273 RVA: 0x0001B1C2 File Offset: 0x000193C2
		// (set) Token: 0x0600531A RID: 21274 RVA: 0x0001B1CA File Offset: 0x000193CA
		public bool IsIntroduced { get; set; }

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x0600531B RID: 21275 RVA: 0x0001B1D3 File Offset: 0x000193D3
		// (set) Token: 0x0600531C RID: 21276 RVA: 0x0001B1DB File Offset: 0x000193DB
		public int MaxReachableScore { get; set; }

		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x0600531D RID: 21277 RVA: 0x0001B1E4 File Offset: 0x000193E4
		// (set) Token: 0x0600531E RID: 21278 RVA: 0x0001B1EC File Offset: 0x000193EC
		public List<JetpackRaceUserModel> Players { get; set; }

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x0600531F RID: 21279 RVA: 0x0001B1F5 File Offset: 0x000193F5
		// (set) Token: 0x06005320 RID: 21280 RVA: 0x0001B1FD File Offset: 0x000193FD
		public List<JetpackRaceUserModel> LastSeenPlayers { get; set; }

		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x06005321 RID: 21281 RVA: 0x0001B206 File Offset: 0x00019406
		// (set) Token: 0x06005322 RID: 21282 RVA: 0x0001B20E File Offset: 0x0001940E
		public List<JetpackRaceUserModel> LastSeenBannerPlayers { get; set; }

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x06005323 RID: 21283 RVA: 0x0001B217 File Offset: 0x00019417
		// (set) Token: 0x06005324 RID: 21284 RVA: 0x0001B21F File Offset: 0x0001941F
		public int LastScoreBeforeReset { get; set; }
	}
}
