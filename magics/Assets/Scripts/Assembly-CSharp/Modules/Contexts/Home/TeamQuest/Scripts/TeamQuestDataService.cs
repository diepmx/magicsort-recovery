using System;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.Home.Collection.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.TeamQuest.Scripts
{
	// Token: 0x020005A8 RID: 1448
	public class TeamQuestDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable
	{
		// Token: 0x06002BAE RID: 11182 RVA: 0x0000E926 File Offset: 0x0000CB26
		public TeamQuestDataService(SaveLoad<TeamQuestDataModel> saveLoad, RemoteConfigs remoteConfigs)
		{
		}

		// Token: 0x06002BAF RID: 11183 RVA: 0x0000E92E File Offset: 0x0000CB2E
		public void Initialize()
		{
		}

		// Token: 0x06002BB0 RID: 11184 RVA: 0x0000E930 File Offset: 0x0000CB30
		public void Dispose()
		{
		}

		// Token: 0x06002BB1 RID: 11185 RVA: 0x0000E932 File Offset: 0x0000CB32
		public void LateUpdate()
		{
		}

		// Token: 0x06002BB2 RID: 11186 RVA: 0x0000E934 File Offset: 0x0000CB34
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06002BB3 RID: 11187 RVA: 0x0000E937 File Offset: 0x0000CB37
		public void DataSynced()
		{
		}

		// Token: 0x06002BB4 RID: 11188 RVA: 0x0000E939 File Offset: 0x0000CB39
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06002BB5 RID: 11189 RVA: 0x0000E93C File Offset: 0x0000CB3C
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06002BB6 RID: 11190 RVA: 0x0000E93F File Offset: 0x0000CB3F
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06002BB7 RID: 11191 RVA: 0x0000E941 File Offset: 0x0000CB41
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x06002BB8 RID: 11192 RVA: 0x0000E943 File Offset: 0x0000CB43
		public TeamQuestTournamentCacheModel GetCachedTeamQuestModel()
		{
			return null;
		}

		// Token: 0x06002BB9 RID: 11193 RVA: 0x0000E946 File Offset: 0x0000CB46
		public void SetTournamentCache(TeamQuestLeaderboardModel model)
		{
		}

		// Token: 0x06002BBA RID: 11194 RVA: 0x0000E948 File Offset: 0x0000CB48
		public TeamQuestStatusCacheModel GetCachedEventStatus()
		{
			return null;
		}

		// Token: 0x06002BBB RID: 11195 RVA: 0x0000E94B File Offset: 0x0000CB4B
		public void SetEventStatusCache(TeamQuestStatusModel statusModel)
		{
		}

		// Token: 0x06002BBC RID: 11196 RVA: 0x0000E94D File Offset: 0x0000CB4D
		public TeamQuestTournamentProgress GetTournamentProgress()
		{
			return null;
		}

		// Token: 0x06002BBD RID: 11197 RVA: 0x0000E950 File Offset: 0x0000CB50
		public void SetQuestProgress(int extraEarnedProgress)
		{
		}

		// Token: 0x06002BBE RID: 11198 RVA: 0x0000E952 File Offset: 0x0000CB52
		private void IncrementUserScore(int amount)
		{
		}

		// Token: 0x06002BBF RID: 11199 RVA: 0x0000E954 File Offset: 0x0000CB54
		public bool GetIsTeamChatElementVisible()
		{
			return false;
		}

		// Token: 0x06002BC0 RID: 11200 RVA: 0x0000E957 File Offset: 0x0000CB57
		public void SetIsTeamChatElementVisible(bool isVisible)
		{
		}

		// Token: 0x06002BC1 RID: 11201 RVA: 0x0000E959 File Offset: 0x0000CB59
		public void MarkLobbySeen()
		{
		}

		// Token: 0x06002BC2 RID: 11202 RVA: 0x0000E95B File Offset: 0x0000CB5B
		public long GetEventEndDate()
		{
			return 0L;
		}

		// Token: 0x06002BC3 RID: 11203 RVA: 0x0000E95F File Offset: 0x0000CB5F
		public long GetEventStartDate()
		{
			return 0L;
		}

		// Token: 0x06002BC4 RID: 11204 RVA: 0x0000E963 File Offset: 0x0000CB63
		public bool IsIntroduced()
		{
			return false;
		}

		// Token: 0x06002BC5 RID: 11205 RVA: 0x0000E966 File Offset: 0x0000CB66
		public void SetEventIntroduced(bool isIntroduced)
		{
		}

		// Token: 0x06002BC6 RID: 11206 RVA: 0x0000E968 File Offset: 0x0000CB68
		public bool IsEverIntroduced()
		{
			return false;
		}

		// Token: 0x06002BC7 RID: 11207 RVA: 0x0000E96B File Offset: 0x0000CB6B
		public void SetEventEverIntroduced(bool isIntroduced)
		{
		}

		// Token: 0x06002BC8 RID: 11208 RVA: 0x0000E96D File Offset: 0x0000CB6D
		public bool IsJoinWindowEnded()
		{
			return false;
		}

		// Token: 0x06002BC9 RID: 11209 RVA: 0x0000E970 File Offset: 0x0000CB70
		public bool HasLeaderboard()
		{
			return false;
		}

		// Token: 0x06002BCA RID: 11210 RVA: 0x0000E973 File Offset: 0x0000CB73
		public string GetTournamentID()
		{
			return null;
		}

		// Token: 0x06002BCB RID: 11211 RVA: 0x0000E976 File Offset: 0x0000CB76
		public void DeleteTournamentCache()
		{
		}

		// Token: 0x06002BCC RID: 11212 RVA: 0x0000E978 File Offset: 0x0000CB78
		public void ResetEventData()
		{
		}

		// Token: 0x06002BCD RID: 11213 RVA: 0x0000E97A File Offset: 0x0000CB7A
		public int GetLobbyProgress()
		{
			return 0;
		}

		// Token: 0x06002BCE RID: 11214 RVA: 0x0000E97D File Offset: 0x0000CB7D
		public void SetIsJoined(bool isJoined)
		{
		}

		// Token: 0x06002BCF RID: 11215 RVA: 0x0000E97F File Offset: 0x0000CB7F
		public int GetLastSeenProgress()
		{
			return 0;
		}

		// Token: 0x06002BD0 RID: 11216 RVA: 0x0000E982 File Offset: 0x0000CB82
		public int SetLastSeenProgress(int progress)
		{
			return 0;
		}

		// Token: 0x06002BD1 RID: 11217 RVA: 0x0000E985 File Offset: 0x0000CB85
		public void SetStepAsClaimed(int stepIndex, string teamId)
		{
		}

		// Token: 0x06002BD2 RID: 11218 RVA: 0x0000E987 File Offset: 0x0000CB87
		public RewardModel GetStepReward(TeamQuestStepModel stepModel)
		{
			return null;
		}

		// Token: 0x06002BD3 RID: 11219 RVA: 0x0000E98A File Offset: 0x0000CB8A
		public TeamQuestConfigModel GetConfig()
		{
			return null;
		}

		// Token: 0x040017F4 RID: 6132
		private readonly ISaveLoad<TeamQuestDataModel> _saveLoad;

		// Token: 0x040017F5 RID: 6133
		private bool _isMarkedForLateUpdate;

		// Token: 0x040017F6 RID: 6134
		private bool _isDataChangedSinceLastSave;

		// Token: 0x040017F7 RID: 6135
		private TeamQuestDataModel _model;

		// Token: 0x040017F8 RID: 6136
		private readonly CollectionService _collectionService;

		// Token: 0x040017F9 RID: 6137
		private readonly RemoteConfigs _remoteConfigs;
	}
}
