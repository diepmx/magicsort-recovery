using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.ChampionsLeague.Services
{
	// Token: 0x02000AE0 RID: 2784
	public class ChampionsLeagueDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, IDeletable, ISyncable
	{
		// Token: 0x06005E11 RID: 24081 RVA: 0x0001E9C7 File Offset: 0x0001CBC7
		public ChampionsLeagueDataService(ISaveLoad<ChampionsLeagueModel> saveLoad)
		{
		}

		// Token: 0x06005E12 RID: 24082 RVA: 0x0001E9CF File Offset: 0x0001CBCF
		public void Initialize()
		{
		}

		// Token: 0x06005E13 RID: 24083 RVA: 0x0001E9D1 File Offset: 0x0001CBD1
		public void Dispose()
		{
		}

		// Token: 0x06005E14 RID: 24084 RVA: 0x0001E9D3 File Offset: 0x0001CBD3
		public bool HasCachedData()
		{
			return false;
		}

		// Token: 0x06005E15 RID: 24085 RVA: 0x0001E9D6 File Offset: 0x0001CBD6
		public bool HasNoCachedLeaderboardData()
		{
			return false;
		}

		// Token: 0x06005E16 RID: 24086 RVA: 0x0001E9D9 File Offset: 0x0001CBD9
		public bool IsLocalTimeUpWithinTournament()
		{
			return false;
		}

		// Token: 0x06005E17 RID: 24087 RVA: 0x0001E9DC File Offset: 0x0001CBDC
		public bool IsPreJoinWindowLocalTimeUpWithinPreJoin()
		{
			return false;
		}

		// Token: 0x06005E18 RID: 24088 RVA: 0x0001E9DF File Offset: 0x0001CBDF
		public bool IsTournamentLocalTimeUpWithinPreJoining()
		{
			return false;
		}

		// Token: 0x06005E19 RID: 24089 RVA: 0x0001E9E2 File Offset: 0x0001CBE2
		public bool IsInClaimableFinish()
		{
			return false;
		}

		// Token: 0x06005E1A RID: 24090 RVA: 0x0001E9E5 File Offset: 0x0001CBE5
		public bool IsInUnclaimableFinish()
		{
			return false;
		}

		// Token: 0x06005E1B RID: 24091 RVA: 0x0001E9E8 File Offset: 0x0001CBE8
		public bool IsNonJoinable()
		{
			return false;
		}

		// Token: 0x06005E1C RID: 24092 RVA: 0x0001E9EB File Offset: 0x0001CBEB
		public bool IsInPreJoinState()
		{
			return false;
		}

		// Token: 0x06005E1D RID: 24093 RVA: 0x0001E9EE File Offset: 0x0001CBEE
		public bool IsClaimed()
		{
			return false;
		}

		// Token: 0x06005E1E RID: 24094 RVA: 0x0001E9F1 File Offset: 0x0001CBF1
		public long GetEndTime()
		{
			return 0L;
		}

		// Token: 0x06005E1F RID: 24095 RVA: 0x0001E9F5 File Offset: 0x0001CBF5
		public long GetStartTime()
		{
			return 0L;
		}

		// Token: 0x06005E20 RID: 24096 RVA: 0x0001E9F9 File Offset: 0x0001CBF9
		public long GetJoinWindowEndTime()
		{
			return 0L;
		}

		// Token: 0x06005E21 RID: 24097 RVA: 0x0001E9FD File Offset: 0x0001CBFD
		public string GetTournamentId()
		{
			return null;
		}

		// Token: 0x06005E22 RID: 24098 RVA: 0x0001EA00 File Offset: 0x0001CC00
		public void IncreasePreJoinScore()
		{
		}

		// Token: 0x06005E23 RID: 24099 RVA: 0x0001EA02 File Offset: 0x0001CC02
		public void IncreaseLeaderboardScore()
		{
		}

		// Token: 0x06005E24 RID: 24100 RVA: 0x0001EA04 File Offset: 0x0001CC04
		public void UpdateLeaderboardLocally()
		{
		}

		// Token: 0x06005E25 RID: 24101 RVA: 0x0001EA06 File Offset: 0x0001CC06
		public void SavePromotionAnimationShown()
		{
		}

		// Token: 0x06005E26 RID: 24102 RVA: 0x0001EA08 File Offset: 0x0001CC08
		public bool IsPromotionAnimationShown()
		{
			return false;
		}

		// Token: 0x06005E27 RID: 24103 RVA: 0x0001EA0B File Offset: 0x0001CC0B
		public void SaveTournamentRewardClaimed()
		{
		}

		// Token: 0x06005E28 RID: 24104 RVA: 0x0001EA0D File Offset: 0x0001CC0D
		public bool IsTournamentRewardClaimed()
		{
			return false;
		}

		// Token: 0x06005E29 RID: 24105 RVA: 0x0001EA10 File Offset: 0x0001CC10
		public void SaveLastElo()
		{
		}

		// Token: 0x06005E2A RID: 24106 RVA: 0x0001EA12 File Offset: 0x0001CC12
		public int GetLastElo()
		{
			return 0;
		}

		// Token: 0x06005E2B RID: 24107 RVA: 0x0001EA15 File Offset: 0x0001CC15
		public int GetPreviousPromotionInfo()
		{
			return 0;
		}

		// Token: 0x06005E2C RID: 24108 RVA: 0x0001EA18 File Offset: 0x0001CC18
		public int GetCurrentElo()
		{
			return 0;
		}

		// Token: 0x06005E2D RID: 24109 RVA: 0x0001EA1B File Offset: 0x0001CC1B
		public int GetPreJoinScore()
		{
			return 0;
		}

		// Token: 0x06005E2E RID: 24110 RVA: 0x0002A69C File Offset: 0x0002889C
		public int? GetLastSeenRank()
		{
			return null;
		}

		// Token: 0x06005E2F RID: 24111 RVA: 0x0001EA1E File Offset: 0x0001CC1E
		public void SetLastSeenRank(int lastSeenRank)
		{
		}

		// Token: 0x06005E30 RID: 24112 RVA: 0x0002A6B4 File Offset: 0x000288B4
		public bool? GetLastSeenPromotionZoneState()
		{
			return null;
		}

		// Token: 0x06005E31 RID: 24113 RVA: 0x0001EA20 File Offset: 0x0001CC20
		public void SetLastSeenPromotionZoneState(bool lastSeenPromotionZoneState)
		{
		}

		// Token: 0x06005E32 RID: 24114 RVA: 0x0002A6CC File Offset: 0x000288CC
		public int? GetLastSeenScore()
		{
			return null;
		}

		// Token: 0x06005E33 RID: 24115 RVA: 0x0002A6E4 File Offset: 0x000288E4
		public int? GetPreviousScore()
		{
			return null;
		}

		// Token: 0x06005E34 RID: 24116 RVA: 0x0001EA22 File Offset: 0x0001CC22
		public void SetPreviousScore(int score)
		{
		}

		// Token: 0x06005E35 RID: 24117 RVA: 0x0001EA24 File Offset: 0x0001CC24
		public void SetLastSeenScore(int lastSeenScore)
		{
		}

		// Token: 0x06005E36 RID: 24118 RVA: 0x0001EA26 File Offset: 0x0001CC26
		public int GetPromotionCountOfElo(int elo)
		{
			return 0;
		}

		// Token: 0x06005E37 RID: 24119 RVA: 0x0001EA29 File Offset: 0x0001CC29
		public int GetDemotionCountOfElo(int elo)
		{
			return 0;
		}

		// Token: 0x06005E38 RID: 24120 RVA: 0x0001EA2C File Offset: 0x0001CC2C
		public int GetRemainingSecondsOfEvent()
		{
			return 0;
		}

		// Token: 0x06005E39 RID: 24121 RVA: 0x0001EA2F File Offset: 0x0001CC2F
		public int GetRemainingSecondsToPreJoinWindow()
		{
			return 0;
		}

		// Token: 0x06005E3A RID: 24122 RVA: 0x0001EA32 File Offset: 0x0001CC32
		[CanBeNull]
		public List<ChampionsLeagueLeaderboardPlayer> GetLeaderboardPlayerList()
		{
			return null;
		}

		// Token: 0x06005E3B RID: 24123 RVA: 0x0001EA35 File Offset: 0x0001CC35
		public void IncreaseEloProfileWinCount(int elo)
		{
		}

		// Token: 0x06005E3C RID: 24124 RVA: 0x0001EA37 File Offset: 0x0001CC37
		public void CacheState(GetPreJoinLeagueLeaderboardResponse responseData)
		{
		}

		// Token: 0x06005E3D RID: 24125 RVA: 0x0001EA39 File Offset: 0x0001CC39
		public void CacheState(GetChampionsLeagueLeaderboardResponse responseData)
		{
		}

		// Token: 0x06005E3E RID: 24126 RVA: 0x0001EA3B File Offset: 0x0001CC3B
		public void CacheStateOverwrite(GetPreJoinLeagueLeaderboardResponse responseData)
		{
		}

		// Token: 0x06005E3F RID: 24127 RVA: 0x0001EA3D File Offset: 0x0001CC3D
		private void ResetSyncModel()
		{
		}

		// Token: 0x06005E40 RID: 24128 RVA: 0x0001EA3F File Offset: 0x0001CC3F
		public void SavePreviousPromotionInfo(int previousPromotionInfo)
		{
		}

		// Token: 0x06005E41 RID: 24129 RVA: 0x0001EA41 File Offset: 0x0001CC41
		[CanBeNull]
		public ChampionsLeagueLeaderboardPlayer GetMyPlayer()
		{
			return null;
		}

		// Token: 0x06005E42 RID: 24130 RVA: 0x0001EA44 File Offset: 0x0001CC44
		private void CacheMyPlayerFresh()
		{
		}

		// Token: 0x06005E43 RID: 24131 RVA: 0x0001EA46 File Offset: 0x0001CC46
		public void ClearCacheState()
		{
		}

		// Token: 0x06005E44 RID: 24132 RVA: 0x0001EA48 File Offset: 0x0001CC48
		public void LateUpdate()
		{
		}

		// Token: 0x06005E45 RID: 24133 RVA: 0x0001EA4A File Offset: 0x0001CC4A
		public void DeleteData()
		{
		}

		// Token: 0x06005E46 RID: 24134 RVA: 0x0001EA4C File Offset: 0x0001CC4C
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06005E47 RID: 24135 RVA: 0x0001EA4F File Offset: 0x0001CC4F
		public void DataSynced()
		{
		}

		// Token: 0x06005E48 RID: 24136 RVA: 0x0001EA51 File Offset: 0x0001CC51
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x06005E49 RID: 24137 RVA: 0x0001EA53 File Offset: 0x0001CC53
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06005E4A RID: 24138 RVA: 0x0001EA56 File Offset: 0x0001CC56
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06005E4B RID: 24139 RVA: 0x0001EA59 File Offset: 0x0001CC59
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06005E4C RID: 24140 RVA: 0x0001EA5B File Offset: 0x0001CC5B
		public void ResetLeaderboard()
		{
		}

		// Token: 0x06005E4D RID: 24141 RVA: 0x0001EA5D File Offset: 0x0001CC5D
		public ChampionsLeagueSessionCacheModel GetSessionCacheModel()
		{
			return null;
		}

		// Token: 0x06005E4E RID: 24142 RVA: 0x0002A6FC File Offset: 0x000288FC
		public ChampionsLeagueProfileData GetProfileData()
		{
			return default(ChampionsLeagueProfileData);
		}

		// Token: 0x06005E4F RID: 24143 RVA: 0x0001EA60 File Offset: 0x0001CC60
		public bool GetIsPosterSelected()
		{
			return false;
		}

		// Token: 0x06005E50 RID: 24144 RVA: 0x0001EA63 File Offset: 0x0001CC63
		public void SetIsPosterSelected(bool isPosterSelected)
		{
		}

		// Token: 0x040036D3 RID: 14035
		private readonly ISaveLoad<ChampionsLeagueModel> _saveLoad;

		// Token: 0x040036D4 RID: 14036
		private ChampionsLeagueModel _model;

		// Token: 0x040036D5 RID: 14037
		private ChampionsLeagueLeaderboardPlayer _myPlayer;

		// Token: 0x040036D6 RID: 14038
		private bool _isDataChangedSinceLastSave;

		// Token: 0x040036D7 RID: 14039
		private bool _isMarkedForLateUpdate;

		// Token: 0x040036D8 RID: 14040
		private ChampionsLeagueSessionCacheModel _sessionCacheModel;
	}
}
