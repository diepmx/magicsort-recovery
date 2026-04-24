using System;
using System.Collections.Generic;
using magicsort.schemas.v1.liveops.global_leaderboard;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.Common.Scripts.Pool;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.PermanentLeaderboard.Scripts
{
	// Token: 0x02000754 RID: 1876
	public class PermanentLeaderboardDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, IDeletable
	{
		// Token: 0x06003AF7 RID: 15095 RVA: 0x00013759 File Offset: 0x00011959
		public PermanentLeaderboardDataService(ISaveLoad<LeaderboardModel> saveLoad)
		{
		}

		// Token: 0x06003AF8 RID: 15096 RVA: 0x00013761 File Offset: 0x00011961
		public void Initialize()
		{
		}

		// Token: 0x06003AF9 RID: 15097 RVA: 0x00013763 File Offset: 0x00011963
		public void Dispose()
		{
		}

		// Token: 0x06003AFA RID: 15098 RVA: 0x00013765 File Offset: 0x00011965
		public List<LeaderboardPlayer> GetCachedWorldLeaderboard()
		{
			return null;
		}

		// Token: 0x06003AFB RID: 15099 RVA: 0x00013768 File Offset: 0x00011968
		public List<LeaderboardPlayer> GetCachedCountryLeaderboard()
		{
			return null;
		}

		// Token: 0x06003AFC RID: 15100 RVA: 0x0001376B File Offset: 0x0001196B
		public void SetWorldLeaderboard(GetLeaderboardsResponse model)
		{
		}

		// Token: 0x06003AFD RID: 15101 RVA: 0x0001376D File Offset: 0x0001196D
		public void SetCountryLeaderboard(GetLeaderboardsResponse model)
		{
		}

		// Token: 0x06003AFE RID: 15102 RVA: 0x0001376F File Offset: 0x0001196F
		public void SetWorldLeaderboard(List<PermanentLeaderboardPlayerResponse> remoteLeaderboardPlayers)
		{
		}

		// Token: 0x06003AFF RID: 15103 RVA: 0x00013771 File Offset: 0x00011971
		public void SetCountryLeaderboard(List<PermanentLeaderboardPlayerResponse> remoteLeaderboardPlayers, string country)
		{
		}

		// Token: 0x06003B00 RID: 15104 RVA: 0x00013773 File Offset: 0x00011973
		private void CacheRemoteLeaderboard(List<PermanentLeaderboardPlayerResponse> remoteLeaderboardPlayers, List<LeaderboardPlayer> cachedLeaderboardPlayers)
		{
		}

		// Token: 0x06003B01 RID: 15105 RVA: 0x00013775 File Offset: 0x00011975
		public void LateUpdate()
		{
		}

		// Token: 0x06003B02 RID: 15106 RVA: 0x00013777 File Offset: 0x00011977
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x06003B03 RID: 15107 RVA: 0x00013779 File Offset: 0x00011979
		public void DeleteData()
		{
		}

		// Token: 0x040021D7 RID: 8663
		private LeaderboardModel _model;

		// Token: 0x040021D8 RID: 8664
		private ISaveLoad<LeaderboardModel> _saveLoad;

		// Token: 0x040021D9 RID: 8665
		private bool _isMarkedForLateUpdate;

		// Token: 0x040021DA RID: 8666
		private ObjectPool<LeaderboardPlayer> _objectPool;
	}
}
