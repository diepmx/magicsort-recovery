using System;
using System.Collections.Generic;
using magicsort.schemas.v1.team;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.Common.Scripts.Pool;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000520 RID: 1312
	public class TeamsDataService : ILateUpdate, ISyncable, IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x0600276C RID: 10092 RVA: 0x0000D580 File Offset: 0x0000B780
		public TeamsDataService(ISaveLoad<TeamsDataModel> saveLoad)
		{
		}

		// Token: 0x0600276D RID: 10093 RVA: 0x0000D588 File Offset: 0x0000B788
		public void Initialize()
		{
		}

		// Token: 0x0600276E RID: 10094 RVA: 0x0000D58A File Offset: 0x0000B78A
		public void Dispose()
		{
		}

		// Token: 0x0600276F RID: 10095 RVA: 0x0000D58C File Offset: 0x0000B78C
		public void LateUpdate()
		{
		}

		// Token: 0x06002770 RID: 10096 RVA: 0x0000D58E File Offset: 0x0000B78E
		private void MarkForLateUpdate(bool shouldSyncWithBackend)
		{
		}

		// Token: 0x06002771 RID: 10097 RVA: 0x0000D590 File Offset: 0x0000B790
		public bool IsTeamsIntroduced()
		{
			return false;
		}

		// Token: 0x06002772 RID: 10098 RVA: 0x0000D593 File Offset: 0x0000B793
		public bool UserJoinedTeam()
		{
			return false;
		}

		// Token: 0x06002773 RID: 10099 RVA: 0x0000D596 File Offset: 0x0000B796
		public void SetTeamsIntroduced(bool isIntroduced)
		{
		}

		// Token: 0x06002774 RID: 10100 RVA: 0x0000D598 File Offset: 0x0000B798
		public void SetUserJoinedTeam(bool userJoined)
		{
		}

		// Token: 0x06002775 RID: 10101 RVA: 0x0000D59A File Offset: 0x0000B79A
		public List<TeamFreeLifeModel> GetLives()
		{
			return null;
		}

		// Token: 0x06002776 RID: 10102 RVA: 0x0000D59D File Offset: 0x0000B79D
		public List<TeamFreeLifeModel> GetClaimedLives()
		{
			return null;
		}

		// Token: 0x06002777 RID: 10103 RVA: 0x0000D5A0 File Offset: 0x0000B7A0
		public List<TeamFreeLifeModel> GetUnclaimedLives()
		{
			return null;
		}

		// Token: 0x06002778 RID: 10104 RVA: 0x0000D5A3 File Offset: 0x0000B7A3
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06002779 RID: 10105 RVA: 0x0000D5A6 File Offset: 0x0000B7A6
		public void DataSynced()
		{
		}

		// Token: 0x0600277A RID: 10106 RVA: 0x0000D5A8 File Offset: 0x0000B7A8
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x0600277B RID: 10107 RVA: 0x0000D5AB File Offset: 0x0000B7AB
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x0600277C RID: 10108 RVA: 0x0000D5AE File Offset: 0x0000B7AE
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x0600277D RID: 10109 RVA: 0x0000D5B0 File Offset: 0x0000B7B0
		private TeamFreeLifeModel GetFreeLife(List<TeamFreeLifeModel> lives, string messageId, string senderId)
		{
			return null;
		}

		// Token: 0x0600277E RID: 10110 RVA: 0x0000D5B3 File Offset: 0x0000B7B3
		public void AddFreeLife(TeamFreeLifeModel freeLife)
		{
		}

		// Token: 0x0600277F RID: 10111 RVA: 0x0000D5B5 File Offset: 0x0000B7B5
		public void RemoveClaimedLives()
		{
		}

		// Token: 0x06002780 RID: 10112 RVA: 0x0000D5B7 File Offset: 0x0000B7B7
		public bool LifeClaimed(string messageId, string userId)
		{
			return false;
		}

		// Token: 0x06002781 RID: 10113 RVA: 0x0000D5BA File Offset: 0x0000B7BA
		public void SetCountryLeaderboard(GetTeamLeaderboardResponse leaderboardResponse)
		{
		}

		// Token: 0x06002782 RID: 10114 RVA: 0x0000D5BC File Offset: 0x0000B7BC
		public void SetGlobalLeaderboard(GetTeamLeaderboardResponse leaderboardResponse)
		{
		}

		// Token: 0x06002783 RID: 10115 RVA: 0x0000D5BE File Offset: 0x0000B7BE
		public List<LeaderboardTeam> GetGlobalLeaderboard()
		{
			return null;
		}

		// Token: 0x06002784 RID: 10116 RVA: 0x0000D5C1 File Offset: 0x0000B7C1
		public List<LeaderboardTeam> GetCountryLeaderboard()
		{
			return null;
		}

		// Token: 0x06002785 RID: 10117 RVA: 0x0000D5C4 File Offset: 0x0000B7C4
		public void SetUserBelongsToTeam(bool belongsToTeam)
		{
		}

		// Token: 0x06002786 RID: 10118 RVA: 0x0000D5C6 File Offset: 0x0000B7C6
		public bool IsUserBelongsToTeam()
		{
			return false;
		}

		// Token: 0x06002787 RID: 10119 RVA: 0x0000D5C9 File Offset: 0x0000B7C9
		public void AddToHelpedMessages(string messageId)
		{
		}

		// Token: 0x06002788 RID: 10120 RVA: 0x0000D5CB File Offset: 0x0000B7CB
		public bool HasHelpedMessage(string messageId)
		{
			return false;
		}

		// Token: 0x06002789 RID: 10121 RVA: 0x0000D5CE File Offset: 0x0000B7CE
		public void CacheMessageSend(int messageType, string context)
		{
		}

		// Token: 0x0600278A RID: 10122 RVA: 0x0000D5D0 File Offset: 0x0000B7D0
		public TeamsMessageCacheModel GetCachedMessage()
		{
			return null;
		}

		// Token: 0x0600278B RID: 10123 RVA: 0x0000D5D3 File Offset: 0x0000B7D3
		public void ClearCachedMessage()
		{
		}

		// Token: 0x0600278C RID: 10124 RVA: 0x0000D5D5 File Offset: 0x0000B7D5
		public bool GetUserTeamInfoSend()
		{
			return false;
		}

		// Token: 0x0600278D RID: 10125 RVA: 0x0000D5D8 File Offset: 0x0000B7D8
		public void SetUserTeamInfoSend(bool send)
		{
		}

		// Token: 0x04001524 RID: 5412
		private ISaveLoad<TeamsDataModel> _saveLoad;

		// Token: 0x04001525 RID: 5413
		private TeamsDataModel _model;

		// Token: 0x04001526 RID: 5414
		private bool _isMarkedForLateUpdate;

		// Token: 0x04001527 RID: 5415
		private bool _isDataChangedSinceLastSave;

		// Token: 0x04001528 RID: 5416
		private ObjectPool<LeaderboardTeam> _objectPool;

		// Token: 0x04001529 RID: 5417
		private int _maxHelpedMessageCount;
	}
}
