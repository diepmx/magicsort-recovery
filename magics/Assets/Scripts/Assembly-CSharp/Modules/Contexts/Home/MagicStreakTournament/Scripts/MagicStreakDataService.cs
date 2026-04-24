using System;
using JetBrains.Annotations;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts
{
	// Token: 0x0200087D RID: 2173
	public class MagicStreakDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x0600461F RID: 17951 RVA: 0x00017057 File Offset: 0x00015257
		public MagicStreakDataService(ISaveLoad<MagicStreakModel> saveLoad)
		{
		}

		// Token: 0x06004620 RID: 17952 RVA: 0x0001705F File Offset: 0x0001525F
		public void Initialize()
		{
		}

		// Token: 0x06004621 RID: 17953 RVA: 0x00017061 File Offset: 0x00015261
		public void Dispose()
		{
		}

		// Token: 0x06004622 RID: 17954 RVA: 0x00017063 File Offset: 0x00015263
		public void LateUpdate()
		{
		}

		// Token: 0x06004623 RID: 17955 RVA: 0x00017065 File Offset: 0x00015265
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06004624 RID: 17956 RVA: 0x00017068 File Offset: 0x00015268
		public void DataSynced()
		{
		}

		// Token: 0x06004625 RID: 17957 RVA: 0x0001706A File Offset: 0x0001526A
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x06004626 RID: 17958 RVA: 0x0001706D File Offset: 0x0001526D
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x06004627 RID: 17959 RVA: 0x00017070 File Offset: 0x00015270
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x06004628 RID: 17960 RVA: 0x00017072 File Offset: 0x00015272
		public void DeleteData()
		{
		}

		// Token: 0x06004629 RID: 17961 RVA: 0x00017074 File Offset: 0x00015274
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x0600462A RID: 17962 RVA: 0x00017076 File Offset: 0x00015276
		[CanBeNull]
		public MagicStreakTournamentModel GetCachedTournamentModel()
		{
			return null;
		}

		// Token: 0x0600462B RID: 17963 RVA: 0x00017079 File Offset: 0x00015279
		public void SetTournamentCache(MagicStreakTournamentModel model)
		{
		}

		// Token: 0x0600462C RID: 17964 RVA: 0x0001707B File Offset: 0x0001527B
		public int GetLastSeenProgressbarRewardIndex()
		{
			return 0;
		}

		// Token: 0x0600462D RID: 17965 RVA: 0x0001707E File Offset: 0x0001527E
		public void SetLastSeenProgressbarRewardIndex(int index)
		{
		}

		// Token: 0x0600462E RID: 17966 RVA: 0x00017080 File Offset: 0x00015280
		public int GetProgressbarRewardIndex()
		{
			return 0;
		}

		// Token: 0x0600462F RID: 17967 RVA: 0x00017083 File Offset: 0x00015283
		public void SetProgressbarRewardIndex(int rewardIndex)
		{
		}

		// Token: 0x06004630 RID: 17968 RVA: 0x00017085 File Offset: 0x00015285
		public int GetLastSeenProgressbarRewardScore()
		{
			return 0;
		}

		// Token: 0x06004631 RID: 17969 RVA: 0x00017088 File Offset: 0x00015288
		public void SetLastSeenProgressbarRewardScore(int score)
		{
		}

		// Token: 0x06004632 RID: 17970 RVA: 0x0001708A File Offset: 0x0001528A
		public int GetProgressbarRewardScore()
		{
			return 0;
		}

		// Token: 0x06004633 RID: 17971 RVA: 0x0001708D File Offset: 0x0001528D
		public void SetProgressbarRewardScore(int rewardScore)
		{
		}

		// Token: 0x06004634 RID: 17972 RVA: 0x0001708F File Offset: 0x0001528F
		public int GetLastSeenMultiplierIndex()
		{
			return 0;
		}

		// Token: 0x06004635 RID: 17973 RVA: 0x00017092 File Offset: 0x00015292
		public void SetLastSeenMultiplierIndex(int index)
		{
		}

		// Token: 0x06004636 RID: 17974 RVA: 0x00017094 File Offset: 0x00015294
		public int GetMultiplierIndex()
		{
			return 0;
		}

		// Token: 0x06004637 RID: 17975 RVA: 0x00017097 File Offset: 0x00015297
		public void SetMultiplierIndex(int multiplierIndex)
		{
		}

		// Token: 0x06004638 RID: 17976 RVA: 0x00017099 File Offset: 0x00015299
		public void SetTournamentScore(int newScore)
		{
		}

		// Token: 0x06004639 RID: 17977 RVA: 0x0001709B File Offset: 0x0001529B
		public bool GetIsIntroduced()
		{
			return false;
		}

		// Token: 0x0600463A RID: 17978 RVA: 0x0001709E File Offset: 0x0001529E
		public void SetIsIntroduced(bool isIntroduced)
		{
		}

		// Token: 0x0600463B RID: 17979 RVA: 0x000170A0 File Offset: 0x000152A0
		public bool GetIsClaimedLocally()
		{
			return false;
		}

		// Token: 0x0600463C RID: 17980 RVA: 0x000170A3 File Offset: 0x000152A3
		public void SetIsClaimedLocally(bool isClaimed)
		{
		}

		// Token: 0x0600463D RID: 17981 RVA: 0x000170A5 File Offset: 0x000152A5
		public void SetLastSeenRank(int rank)
		{
		}

		// Token: 0x0600463E RID: 17982 RVA: 0x000170A7 File Offset: 0x000152A7
		public int GetLastSeenRank()
		{
			return 0;
		}

		// Token: 0x0600463F RID: 17983 RVA: 0x000170AA File Offset: 0x000152AA
		public void SetLastSeenTournamentScore(int score)
		{
		}

		// Token: 0x06004640 RID: 17984 RVA: 0x000170AC File Offset: 0x000152AC
		public int GetLastSeenTournamentScore()
		{
			return 0;
		}

		// Token: 0x06004641 RID: 17985 RVA: 0x000170AF File Offset: 0x000152AF
		public void SetLastSeenLevel(int level)
		{
		}

		// Token: 0x06004642 RID: 17986 RVA: 0x000170B1 File Offset: 0x000152B1
		public int GetLastSeenLevel()
		{
			return 0;
		}

		// Token: 0x06004643 RID: 17987 RVA: 0x000170B4 File Offset: 0x000152B4
		public int GetTournamentWinCount()
		{
			return 0;
		}

		// Token: 0x06004644 RID: 17988 RVA: 0x000170B7 File Offset: 0x000152B7
		public void SetTournamentWinCount(int currentWinCount)
		{
		}

		// Token: 0x0400281C RID: 10268
		private readonly ISaveLoad<MagicStreakModel> _saveLoad;

		// Token: 0x0400281D RID: 10269
		private bool _isMarkedForLateUpdate;

		// Token: 0x0400281E RID: 10270
		private bool _isDataChangedSinceLastSave;

		// Token: 0x0400281F RID: 10271
		private MagicStreakModel _model;

		// Token: 0x04002820 RID: 10272
		private int _lastSeenProgressbarRewardScore;

		// Token: 0x04002821 RID: 10273
		private int _lastSeenProgressbarRewardIndex;

		// Token: 0x04002822 RID: 10274
		private int _lastSeenTournamentScore;

		// Token: 0x04002823 RID: 10275
		private int _lastSeenMultiplierIndex;

		// Token: 0x04002824 RID: 10276
		private int _lastSeenRank;

		// Token: 0x04002825 RID: 10277
		private int _lastSeenLevel;
	}
}
