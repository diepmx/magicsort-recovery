using System;
using System.Collections.Generic;
using Modules.Contexts.Application.RemoteConfig.Scripts;
using Modules.Contexts.Application.Reward.Scripts;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.Home.DuckFestival.Scripts.UI;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.DuckFestival.Scripts
{
	// Token: 0x02000A16 RID: 2582
	public class DuckFestivalDataService : ISyncable, ILateUpdate, IRestartableService, IService, IInitializable, IDisposable
	{
		// Token: 0x0600571F RID: 22303 RVA: 0x0001C898 File Offset: 0x0001AA98
		public DuckFestivalDataService(SaveLoad<DuckFestivalModel> saveLoad, RemoteConfigs remoteConfigs)
		{
		}

		// Token: 0x06005720 RID: 22304 RVA: 0x0001C8A0 File Offset: 0x0001AAA0
		public void Initialize()
		{
		}

		// Token: 0x06005721 RID: 22305 RVA: 0x0001C8A2 File Offset: 0x0001AAA2
		public void MarkLastSeenData()
		{
		}

		// Token: 0x06005722 RID: 22306 RVA: 0x0001C8A4 File Offset: 0x0001AAA4
		public bool HasCache()
		{
			return false;
		}

		// Token: 0x06005723 RID: 22307 RVA: 0x0001C8A7 File Offset: 0x0001AAA7
		public bool IsEventEnabled()
		{
			return false;
		}

		// Token: 0x06005724 RID: 22308 RVA: 0x0001C8AA File Offset: 0x0001AAAA
		public int GetEventOpenLevel()
		{
			return 0;
		}

		// Token: 0x06005725 RID: 22309 RVA: 0x0001C8AD File Offset: 0x0001AAAD
		public int GetProgress()
		{
			return 0;
		}

		// Token: 0x06005726 RID: 22310 RVA: 0x0001C8B0 File Offset: 0x0001AAB0
		public bool HasLeaderboardId()
		{
			return false;
		}

		// Token: 0x06005727 RID: 22311 RVA: 0x0001C8B3 File Offset: 0x0001AAB3
		public bool IsFinished()
		{
			return false;
		}

		// Token: 0x06005728 RID: 22312 RVA: 0x0001C8B6 File Offset: 0x0001AAB6
		public bool IsClaimed()
		{
			return false;
		}

		// Token: 0x06005729 RID: 22313 RVA: 0x0001C8B9 File Offset: 0x0001AAB9
		public bool IsIntroduced()
		{
			return false;
		}

		// Token: 0x0600572A RID: 22314 RVA: 0x0001C8BC File Offset: 0x0001AABC
		public long GetEventEndDate()
		{
			return 0L;
		}

		// Token: 0x0600572B RID: 22315 RVA: 0x0001C8C0 File Offset: 0x0001AAC0
		public long GetPreJoinEndDate()
		{
			return 0L;
		}

		// Token: 0x0600572C RID: 22316 RVA: 0x0001C8C4 File Offset: 0x0001AAC4
		public void IncreaseScore(int increment)
		{
		}

		// Token: 0x0600572D RID: 22317 RVA: 0x0001C8C6 File Offset: 0x0001AAC6
		private void SortLeaderboardIfNeeded()
		{
		}

		// Token: 0x0600572E RID: 22318 RVA: 0x0001C8C8 File Offset: 0x0001AAC8
		public bool IsInfoEverShown()
		{
			return false;
		}

		// Token: 0x0600572F RID: 22319 RVA: 0x0001C8CB File Offset: 0x0001AACB
		public void SetInfoShown(bool status)
		{
		}

		// Token: 0x06005730 RID: 22320 RVA: 0x0001C8CD File Offset: 0x0001AACD
		public void LateUpdate()
		{
		}

		// Token: 0x06005731 RID: 22321 RVA: 0x0001C8CF File Offset: 0x0001AACF
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06005732 RID: 22322 RVA: 0x0001C8D2 File Offset: 0x0001AAD2
		public void DataSynced()
		{
		}

		// Token: 0x06005733 RID: 22323 RVA: 0x0001C8D4 File Offset: 0x0001AAD4
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x06005734 RID: 22324 RVA: 0x0001C8D6 File Offset: 0x0001AAD6
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06005735 RID: 22325 RVA: 0x0001C8D9 File Offset: 0x0001AAD9
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06005736 RID: 22326 RVA: 0x0001C8DC File Offset: 0x0001AADC
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06005737 RID: 22327 RVA: 0x0001C8DE File Offset: 0x0001AADE
		public void Dispose()
		{
		}

		// Token: 0x06005738 RID: 22328 RVA: 0x0001C8E0 File Offset: 0x0001AAE0
		public void DeleteCache()
		{
		}

		// Token: 0x06005739 RID: 22329 RVA: 0x0001C8E2 File Offset: 0x0001AAE2
		public void UpdateDataFromRemoteResponse(DuckFestivalResponse responseData)
		{
		}

		// Token: 0x0600573A RID: 22330 RVA: 0x0001C8E4 File Offset: 0x0001AAE4
		public void SetIsIntroduced(bool state)
		{
		}

		// Token: 0x0600573B RID: 22331 RVA: 0x0001C8E6 File Offset: 0x0001AAE6
		public List<DuckFestivalRewardStepModel> GetRewardSteps()
		{
			return null;
		}

		// Token: 0x0600573C RID: 22332 RVA: 0x0001C8E9 File Offset: 0x0001AAE9
		public int GetFirstStepCompleteScore()
		{
			return 0;
		}

		// Token: 0x0600573D RID: 22333 RVA: 0x0001C8EC File Offset: 0x0001AAEC
		public List<DuckFestivalLeaderboardPlayer> GetLeaderboardPlayers()
		{
			return null;
		}

		// Token: 0x0600573E RID: 22334 RVA: 0x0001C8EF File Offset: 0x0001AAEF
		public DuckFestivalLeaderboardPlayer GetMyPlayer()
		{
			return null;
		}

		// Token: 0x0600573F RID: 22335 RVA: 0x0001C8F2 File Offset: 0x0001AAF2
		public void MarkSeenProgress()
		{
		}

		// Token: 0x06005740 RID: 22336 RVA: 0x0001C8F4 File Offset: 0x0001AAF4
		public void MarkLobbySeen()
		{
		}

		// Token: 0x06005741 RID: 22337 RVA: 0x0002A48C File Offset: 0x0002868C
		public int? TryGetLastClaimedStep()
		{
			return null;
		}

		// Token: 0x06005742 RID: 22338 RVA: 0x0001C8F6 File Offset: 0x0001AAF6
		public int GetTournamentType()
		{
			return 0;
		}

		// Token: 0x06005743 RID: 22339 RVA: 0x0001C8F9 File Offset: 0x0001AAF9
		public string GetTournamentId()
		{
			return null;
		}

		// Token: 0x06005744 RID: 22340 RVA: 0x0001C8FC File Offset: 0x0001AAFC
		public List<RewardModel> GetLeaderboardRewards()
		{
			return null;
		}

		// Token: 0x06005745 RID: 22341 RVA: 0x0001C8FF File Offset: 0x0001AAFF
		public bool IsPreJoinProgressCompleted()
		{
			return false;
		}

		// Token: 0x06005746 RID: 22342 RVA: 0x0001C902 File Offset: 0x0001AB02
		public List<DuckFestivalProgressModel> GetProgressModels()
		{
			return null;
		}

		// Token: 0x06005747 RID: 22343 RVA: 0x0001C905 File Offset: 0x0001AB05
		private DuckFestivalProgressModel GetProgressModelFromRewardModel(DuckFestivalRewardStepModel duckFestivalRewardStepModel, int stepIndex, int totalStepCount)
		{
			return null;
		}

		// Token: 0x06005748 RID: 22344 RVA: 0x0001C908 File Offset: 0x0001AB08
		public int GetLastSeenRank()
		{
			return 0;
		}

		// Token: 0x06005749 RID: 22345 RVA: 0x0001C90B File Offset: 0x0001AB0B
		public void SetLastSeenRank(int currentRank)
		{
		}

		// Token: 0x0600574A RID: 22346 RVA: 0x0001C90D File Offset: 0x0001AB0D
		public int GetLastSeenLeaderboardProgress()
		{
			return 0;
		}

		// Token: 0x0600574B RID: 22347 RVA: 0x0001C910 File Offset: 0x0001AB10
		public bool IsFirstStepSeen()
		{
			return false;
		}

		// Token: 0x0600574C RID: 22348 RVA: 0x0001C913 File Offset: 0x0001AB13
		public int GetUnclaimCount()
		{
			return 0;
		}

		// Token: 0x0600574D RID: 22349 RVA: 0x0001C916 File Offset: 0x0001AB16
		public int GetRewardStage()
		{
			return 0;
		}

		// Token: 0x0600574E RID: 22350 RVA: 0x0001C919 File Offset: 0x0001AB19
		public bool IsJoinWindowEnded()
		{
			return false;
		}

		// Token: 0x0600574F RID: 22351 RVA: 0x0001C91C File Offset: 0x0001AB1C
		public void SetMyPlayerLastSeenLeaderboardProgress(int progress)
		{
		}

		// Token: 0x06005750 RID: 22352 RVA: 0x0001C91E File Offset: 0x0001AB1E
		public bool HasLeaderboard()
		{
			return false;
		}

		// Token: 0x06005751 RID: 22353 RVA: 0x0001C921 File Offset: 0x0001AB21
		public int GetTournamentStartTime()
		{
			return 0;
		}

		// Token: 0x06005752 RID: 22354 RVA: 0x0001C924 File Offset: 0x0001AB24
		public long GetAvgProgress()
		{
			return 0L;
		}

		// Token: 0x06005753 RID: 22355 RVA: 0x0001C928 File Offset: 0x0001AB28
		public int GetElo()
		{
			return 0;
		}

		// Token: 0x06005754 RID: 22356 RVA: 0x0001C92B File Offset: 0x0001AB2B
		private void OnStepComplete(DuckFestivalProgressModel progressModel)
		{
		}

		// Token: 0x06005755 RID: 22357 RVA: 0x0001C92D File Offset: 0x0001AB2D
		public int GetExtraEarnedProgress()
		{
			return 0;
		}

		// Token: 0x06005756 RID: 22358 RVA: 0x0001C930 File Offset: 0x0001AB30
		public List<DuckFestivalProgressViewModel> GetProgressViewModels()
		{
			return null;
		}

		// Token: 0x06005757 RID: 22359 RVA: 0x0001C933 File Offset: 0x0001AB33
		public string GetLeaderboardId()
		{
			return null;
		}

		// Token: 0x06005758 RID: 22360 RVA: 0x0001C936 File Offset: 0x0001AB36
		public int GetPreviousElo()
		{
			return 0;
		}

		// Token: 0x040031E2 RID: 12770
		private DuckFestivalModel _model;

		// Token: 0x040031E3 RID: 12771
		private DuckFestivalSessionCacheModel _sessionCacheModel;

		// Token: 0x040031E4 RID: 12772
		private RemoteConfigs _remoteConfigs;

		// Token: 0x040031E5 RID: 12773
		private readonly SaveLoad<DuckFestivalModel> _saveLoad;

		// Token: 0x040031E6 RID: 12774
		private bool _isMarkedForLateUpdate;

		// Token: 0x040031E7 RID: 12775
		private bool _isDataChangedSinceLastSave;
	}
}
