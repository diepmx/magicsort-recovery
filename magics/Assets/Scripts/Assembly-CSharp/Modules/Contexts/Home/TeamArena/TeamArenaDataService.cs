using System;
using System.Collections.Generic;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.Home.Collection.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.TeamArena
{
	// Token: 0x020005DD RID: 1501
	public class TeamArenaDataService : IRestartableService, IService, IInitializable, IDisposable, ISyncable, ILateUpdate, IDeletable
	{
		// Token: 0x06002D82 RID: 11650 RVA: 0x0000F2E3 File Offset: 0x0000D4E3
		public TeamArenaDataService(SaveLoad<TeamArenaModel> saveLoad, RemoteConfigs remoteConfigs)
		{
		}

		// Token: 0x06002D83 RID: 11651 RVA: 0x0000F2EB File Offset: 0x0000D4EB
		public void Initialize()
		{
		}

		// Token: 0x06002D84 RID: 11652 RVA: 0x0000F2ED File Offset: 0x0000D4ED
		public void Dispose()
		{
		}

		// Token: 0x06002D85 RID: 11653 RVA: 0x0000F2EF File Offset: 0x0000D4EF
		public TeamArenaModel GetEventCache()
		{
			return null;
		}

		// Token: 0x06002D86 RID: 11654 RVA: 0x0000F2F2 File Offset: 0x0000D4F2
		public bool IsClaimed()
		{
			return false;
		}

		// Token: 0x06002D87 RID: 11655 RVA: 0x0000F2F5 File Offset: 0x0000D4F5
		public bool IsJoined()
		{
			return false;
		}

		// Token: 0x06002D88 RID: 11656 RVA: 0x0000F2F8 File Offset: 0x0000D4F8
		public bool IsFinished()
		{
			return false;
		}

		// Token: 0x06002D89 RID: 11657 RVA: 0x0000F2FB File Offset: 0x0000D4FB
		public bool HasTournamentCache()
		{
			return false;
		}

		// Token: 0x06002D8A RID: 11658 RVA: 0x0000F2FE File Offset: 0x0000D4FE
		public bool IsJoinIntroduced()
		{
			return false;
		}

		// Token: 0x06002D8B RID: 11659 RVA: 0x0000F301 File Offset: 0x0000D501
		public long GetEventEndTime()
		{
			return 0L;
		}

		// Token: 0x06002D8C RID: 11660 RVA: 0x0000F305 File Offset: 0x0000D505
		public bool IsEventIntroducedEver()
		{
			return false;
		}

		// Token: 0x06002D8D RID: 11661 RVA: 0x0000F308 File Offset: 0x0000D508
		public void SetEventIntroducedEver(bool value)
		{
		}

		// Token: 0x06002D8E RID: 11662 RVA: 0x0000F30A File Offset: 0x0000D50A
		public bool IsJoinWindowEnded()
		{
			return false;
		}

		// Token: 0x06002D8F RID: 11663 RVA: 0x0000F30D File Offset: 0x0000D50D
		public void ResetEventData()
		{
		}

		// Token: 0x06002D90 RID: 11664 RVA: 0x0000F30F File Offset: 0x0000D50F
		public void ResetTournamentCache()
		{
		}

		// Token: 0x06002D91 RID: 11665 RVA: 0x0000F311 File Offset: 0x0000D511
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06002D92 RID: 11666 RVA: 0x0000F314 File Offset: 0x0000D514
		public void DataSynced()
		{
		}

		// Token: 0x06002D93 RID: 11667 RVA: 0x0000F316 File Offset: 0x0000D516
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06002D94 RID: 11668 RVA: 0x0000F319 File Offset: 0x0000D519
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06002D95 RID: 11669 RVA: 0x0000F31C File Offset: 0x0000D51C
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06002D96 RID: 11670 RVA: 0x0000F31E File Offset: 0x0000D51E
		private void MarkForLateUpdate(bool shouldSyncWithBackend)
		{
		}

		// Token: 0x06002D97 RID: 11671 RVA: 0x0000F320 File Offset: 0x0000D520
		public void LateUpdate()
		{
		}

		// Token: 0x06002D98 RID: 11672 RVA: 0x0000F322 File Offset: 0x0000D522
		public void DeleteData()
		{
		}

		// Token: 0x06002D99 RID: 11673 RVA: 0x0000F324 File Offset: 0x0000D524
		public void UpdateStatusCache(TeamArenaStatusCacheModel statusCache)
		{
		}

		// Token: 0x06002D9A RID: 11674 RVA: 0x0000F326 File Offset: 0x0000D526
		public void UpdateTournamentCache(TeamArenaTournamentCacheModel tournamentCache)
		{
		}

		// Token: 0x06002D9B RID: 11675 RVA: 0x0000F328 File Offset: 0x0000D528
		public void UpdateSeenProgress()
		{
		}

		// Token: 0x06002D9C RID: 11676 RVA: 0x0000F32A File Offset: 0x0000D52A
		public void SetJoinIntroduced(bool isIntroduced)
		{
		}

		// Token: 0x06002D9D RID: 11677 RVA: 0x0000F32C File Offset: 0x0000D52C
		public void IncreaseProgress(int progress)
		{
		}

		// Token: 0x06002D9E RID: 11678 RVA: 0x0000F32E File Offset: 0x0000D52E
		public void ResetLobbyProgressCount()
		{
		}

		// Token: 0x06002D9F RID: 11679 RVA: 0x0000F330 File Offset: 0x0000D530
		public void UpdateLastClaimedStep()
		{
		}

		// Token: 0x06002DA0 RID: 11680 RVA: 0x0000F332 File Offset: 0x0000D532
		public List<TeamArenaStepModel> GetSteps()
		{
			return null;
		}

		// Token: 0x06002DA1 RID: 11681 RVA: 0x0000F335 File Offset: 0x0000D535
		public List<RewardModel> GetLeaderboardRewards()
		{
			return null;
		}

		// Token: 0x06002DA2 RID: 11682 RVA: 0x0000F338 File Offset: 0x0000D538
		public List<RewardModel> GetTeamLeaderboardRewards()
		{
			return null;
		}

		// Token: 0x06002DA3 RID: 11683 RVA: 0x0000F33B File Offset: 0x0000D53B
		public bool GetCanContribute()
		{
			return false;
		}

		// Token: 0x06002DA4 RID: 11684 RVA: 0x0000F33E File Offset: 0x0000D53E
		public int GetProgress()
		{
			return 0;
		}

		// Token: 0x06002DA5 RID: 11685 RVA: 0x0000F341 File Offset: 0x0000D541
		public string GetTournamentId()
		{
			return null;
		}

		// Token: 0x06002DA6 RID: 11686 RVA: 0x0000F344 File Offset: 0x0000D544
		public bool GetInfoViewExpanded()
		{
			return false;
		}

		// Token: 0x06002DA7 RID: 11687 RVA: 0x0000F347 File Offset: 0x0000D547
		public void SetInfoViewExpanded(bool expanded)
		{
		}

		// Token: 0x06002DA8 RID: 11688 RVA: 0x0000F349 File Offset: 0x0000D549
		public void SetIsJoined(bool isJoined)
		{
		}

		// Token: 0x0400193C RID: 6460
		private ISaveLoad<TeamArenaModel> _saveLoad;

		// Token: 0x0400193D RID: 6461
		private bool _isMarkedForLateUpdate;

		// Token: 0x0400193E RID: 6462
		private bool _isDataChangedSinceLastSave;

		// Token: 0x0400193F RID: 6463
		private readonly RemoteConfigs _remoteConfigs;

		// Token: 0x04001940 RID: 6464
		private readonly CollectionService _collectionService;

		// Token: 0x04001941 RID: 6465
		private TeamArenaModel _model;
	}
}
