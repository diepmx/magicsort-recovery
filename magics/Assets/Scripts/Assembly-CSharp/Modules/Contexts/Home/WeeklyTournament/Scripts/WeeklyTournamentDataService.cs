using System;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.WeeklyTournament.Scripts
{
	// Token: 0x020004CF RID: 1231
	public class WeeklyTournamentDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x06002380 RID: 9088 RVA: 0x0000C080 File Offset: 0x0000A280
		public WeeklyTournamentDataService(ISaveLoad<WeeklyTournamentModel> saveLoad)
		{
		}

		// Token: 0x06002381 RID: 9089 RVA: 0x0000C088 File Offset: 0x0000A288
		public void Initialize()
		{
		}

		// Token: 0x06002382 RID: 9090 RVA: 0x0000C08A File Offset: 0x0000A28A
		public void Dispose()
		{
		}

		// Token: 0x06002383 RID: 9091 RVA: 0x0000C08C File Offset: 0x0000A28C
		public void SetScore(int score)
		{
		}

		// Token: 0x06002384 RID: 9092 RVA: 0x0000C08E File Offset: 0x0000A28E
		public int GetCurrentScore()
		{
			return 0;
		}

		// Token: 0x06002385 RID: 9093 RVA: 0x0000C091 File Offset: 0x0000A291
		public string GetTournamentId()
		{
			return null;
		}

		// Token: 0x06002386 RID: 9094 RVA: 0x0000C094 File Offset: 0x0000A294
		public WeeklyGetLeaderboardResponse GetCachedLeaderboard()
		{
			return null;
		}

		// Token: 0x06002387 RID: 9095 RVA: 0x0000C097 File Offset: 0x0000A297
		public void CacheLeaderboardResponse(WeeklyGetLeaderboardResponse weeklyGetLeaderboardResponse)
		{
		}

		// Token: 0x06002388 RID: 9096 RVA: 0x0000C099 File Offset: 0x0000A299
		public int GetRank()
		{
			return 0;
		}

		// Token: 0x06002389 RID: 9097 RVA: 0x0000C09C File Offset: 0x0000A29C
		public void IncreaseWinCount()
		{
		}

		// Token: 0x0600238A RID: 9098 RVA: 0x0000C09E File Offset: 0x0000A29E
		public int GetWeeklyTournamentWinCount()
		{
			return 0;
		}

		// Token: 0x0600238B RID: 9099 RVA: 0x0000C0A1 File Offset: 0x0000A2A1
		public void MarkWeeklyIntroduced()
		{
		}

		// Token: 0x0600238C RID: 9100 RVA: 0x0000C0A3 File Offset: 0x0000A2A3
		public bool IsWeeklyIntroduced()
		{
			return false;
		}

		// Token: 0x0600238D RID: 9101 RVA: 0x0000C0A6 File Offset: 0x0000A2A6
		public void SetLastSeenRank(int rank)
		{
		}

		// Token: 0x0600238E RID: 9102 RVA: 0x0000C0A8 File Offset: 0x0000A2A8
		public void SetLastFetchedRank(int rank)
		{
		}

		// Token: 0x0600238F RID: 9103 RVA: 0x0000C0AA File Offset: 0x0000A2AA
		public int GetLastFetchRank()
		{
			return 0;
		}

		// Token: 0x06002390 RID: 9104 RVA: 0x0000C0AD File Offset: 0x0000A2AD
		public bool DidUserRankChange()
		{
			return false;
		}

		// Token: 0x06002391 RID: 9105 RVA: 0x0000C0B0 File Offset: 0x0000A2B0
		public void DeleteData()
		{
		}

		// Token: 0x06002392 RID: 9106 RVA: 0x0000C0B2 File Offset: 0x0000A2B2
		public void LateUpdate()
		{
		}

		// Token: 0x06002393 RID: 9107 RVA: 0x0000C0B4 File Offset: 0x0000A2B4
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x06002394 RID: 9108 RVA: 0x0000C0B6 File Offset: 0x0000A2B6
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06002395 RID: 9109 RVA: 0x0000C0B9 File Offset: 0x0000A2B9
		public void DataSynced()
		{
		}

		// Token: 0x06002396 RID: 9110 RVA: 0x0000C0BB File Offset: 0x0000A2BB
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06002397 RID: 9111 RVA: 0x0000C0BE File Offset: 0x0000A2BE
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06002398 RID: 9112 RVA: 0x0000C0C1 File Offset: 0x0000A2C1
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06002399 RID: 9113 RVA: 0x0000C0C3 File Offset: 0x0000A2C3
		public bool IsResultIntroduced()
		{
			return false;
		}

		// Token: 0x0600239A RID: 9114 RVA: 0x0000C0C6 File Offset: 0x0000A2C6
		public void SetIsResultIntroduced(bool isResultIntroduced)
		{
		}

		// Token: 0x040012F7 RID: 4855
		private ISaveLoad<WeeklyTournamentModel> _saveLoad;

		// Token: 0x040012F8 RID: 4856
		private bool _isMarkedForLateUpdate;

		// Token: 0x040012F9 RID: 4857
		private bool _isDataChangedSinceLastSave;

		// Token: 0x040012FA RID: 4858
		private WeeklyTournamentModel _model;

		// Token: 0x040012FB RID: 4859
		private WeeklyTournamentSyncModel _modelForSync;
	}
}
