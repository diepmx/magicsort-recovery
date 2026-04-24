using System;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008C8 RID: 2248
	public class MagicStreakGaeDataService : IRestartableService, IService, IInitializable, IDisposable, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x06004993 RID: 18835 RVA: 0x0001819B File Offset: 0x0001639B
		public MagicStreakGaeDataService(ISaveLoad<MagicStreakGaeModel> saveLoad)
		{
		}

		// Token: 0x06004994 RID: 18836 RVA: 0x000181A3 File Offset: 0x000163A3
		public void Initialize()
		{
		}

		// Token: 0x06004995 RID: 18837 RVA: 0x000181A5 File Offset: 0x000163A5
		public void Dispose()
		{
		}

		// Token: 0x06004996 RID: 18838 RVA: 0x000181A7 File Offset: 0x000163A7
		public void LateUpdate()
		{
		}

		// Token: 0x06004997 RID: 18839 RVA: 0x000181A9 File Offset: 0x000163A9
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06004998 RID: 18840 RVA: 0x000181AC File Offset: 0x000163AC
		public void DataSynced()
		{
		}

		// Token: 0x06004999 RID: 18841 RVA: 0x000181AE File Offset: 0x000163AE
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x0600499A RID: 18842 RVA: 0x000181B1 File Offset: 0x000163B1
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x0600499B RID: 18843 RVA: 0x000181B4 File Offset: 0x000163B4
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x0600499C RID: 18844 RVA: 0x000181B6 File Offset: 0x000163B6
		public void DeleteData()
		{
		}

		// Token: 0x0600499D RID: 18845 RVA: 0x000181B8 File Offset: 0x000163B8
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x0600499E RID: 18846 RVA: 0x000181BA File Offset: 0x000163BA
		public MagicStreakGaeLiveOpModel GetCachedLiveOpModel()
		{
			return null;
		}

		// Token: 0x0600499F RID: 18847 RVA: 0x000181BD File Offset: 0x000163BD
		public void SetCachedLiveOpModel(MagicStreakGaeLiveOpModel MagicStreakGaeLiveOpModel)
		{
		}

		// Token: 0x060049A0 RID: 18848 RVA: 0x000181BF File Offset: 0x000163BF
		public void SetPlayOnCountBetweenSteps(int playOnCount)
		{
		}

		// Token: 0x060049A1 RID: 18849 RVA: 0x000181C1 File Offset: 0x000163C1
		public int GetPlayOnCountBetweenSteps()
		{
			return 0;
		}

		// Token: 0x060049A2 RID: 18850 RVA: 0x000181C4 File Offset: 0x000163C4
		public int GetCumulativePlayOnCount()
		{
			return 0;
		}

		// Token: 0x060049A3 RID: 18851 RVA: 0x000181C7 File Offset: 0x000163C7
		public void SetCumulativePlayOnCount(int count)
		{
		}

		// Token: 0x060049A4 RID: 18852 RVA: 0x000181C9 File Offset: 0x000163C9
		public void SetSegment(string segment)
		{
		}

		// Token: 0x060049A5 RID: 18853 RVA: 0x000181CB File Offset: 0x000163CB
		public string GetSegment()
		{
			return null;
		}

		// Token: 0x060049A6 RID: 18854 RVA: 0x000181CE File Offset: 0x000163CE
		public int GetRewardScore()
		{
			return 0;
		}

		// Token: 0x060049A7 RID: 18855 RVA: 0x000181D1 File Offset: 0x000163D1
		public bool GetIsEventIntroducedEverInLifeTime()
		{
			return false;
		}

		// Token: 0x060049A8 RID: 18856 RVA: 0x000181D4 File Offset: 0x000163D4
		public void SetIsEventIntroducedEverInLifeTime(bool isEventIntroducedEverInLifeTime)
		{
		}

		// Token: 0x060049A9 RID: 18857 RVA: 0x000181D6 File Offset: 0x000163D6
		public bool GetIsEventIntroduced()
		{
			return false;
		}

		// Token: 0x060049AA RID: 18858 RVA: 0x000181D9 File Offset: 0x000163D9
		public void SetEventIntroduced(bool isIntroduced)
		{
		}

		// Token: 0x060049AB RID: 18859 RVA: 0x000181DB File Offset: 0x000163DB
		public void SetRewardScore(int score)
		{
		}

		// Token: 0x060049AC RID: 18860 RVA: 0x000181DD File Offset: 0x000163DD
		public int GetStreakMultiplierIndex()
		{
			return 0;
		}

		// Token: 0x060049AD RID: 18861 RVA: 0x000181E0 File Offset: 0x000163E0
		public void SetStreakMultiplierIndex(int streakMultiplierIndex)
		{
		}

		// Token: 0x060049AE RID: 18862 RVA: 0x000181E2 File Offset: 0x000163E2
		public int GetLastSeenStreakMultiplierIndex()
		{
			return 0;
		}

		// Token: 0x060049AF RID: 18863 RVA: 0x000181E5 File Offset: 0x000163E5
		public void SetLastSeenStreakMultiplierIndex(int lastSeenIndex)
		{
		}

		// Token: 0x060049B0 RID: 18864 RVA: 0x000181E7 File Offset: 0x000163E7
		public int GetLastSeenRewardScore()
		{
			return 0;
		}

		// Token: 0x060049B1 RID: 18865 RVA: 0x000181EA File Offset: 0x000163EA
		public void SetLastSeenRewardScore(int lastSeenScore)
		{
		}

		// Token: 0x060049B2 RID: 18866 RVA: 0x000181EC File Offset: 0x000163EC
		public void SetLevelMultiplierForLevelWinAnimation(int earnedScore)
		{
		}

		// Token: 0x060049B3 RID: 18867 RVA: 0x000181EE File Offset: 0x000163EE
		public int GetLevelMultiplierForLevelWinAnimation()
		{
			return 0;
		}

		// Token: 0x060049B4 RID: 18868 RVA: 0x000181F1 File Offset: 0x000163F1
		public int GetMagicStreakGaeWinCount()
		{
			return 0;
		}

		// Token: 0x060049B5 RID: 18869 RVA: 0x000181F4 File Offset: 0x000163F4
		public void SetMagicStreakGaeWinCount(int winCount)
		{
		}

		// Token: 0x060049B6 RID: 18870 RVA: 0x000181F6 File Offset: 0x000163F6
		public void SetIsLastRewardClaimed(bool isClaimed)
		{
		}

		// Token: 0x060049B7 RID: 18871 RVA: 0x000181F8 File Offset: 0x000163F8
		public bool GetIsLastRewardClaimed()
		{
			return false;
		}

		// Token: 0x060049B8 RID: 18872 RVA: 0x000181FB File Offset: 0x000163FB
		public void SetOneSuccessfulResponseFetched(bool isFetched)
		{
		}

		// Token: 0x060049B9 RID: 18873 RVA: 0x000181FD File Offset: 0x000163FD
		public bool GetOneSuccessfulResponseFetched()
		{
			return false;
		}

		// Token: 0x04002A45 RID: 10821
		private readonly ISaveLoad<MagicStreakGaeModel> _saveLoad;

		// Token: 0x04002A46 RID: 10822
		private bool _isMarkedForLateUpdate;

		// Token: 0x04002A47 RID: 10823
		private bool _isDataChangedSinceLastSave;

		// Token: 0x04002A48 RID: 10824
		private MagicStreakGaeModel _model;

		// Token: 0x04002A49 RID: 10825
		private int _lastSeenStreakMultiplierIndex;

		// Token: 0x04002A4A RID: 10826
		private int _lastSeenRewardScore;

		// Token: 0x04002A4B RID: 10827
		private int _levelMultiplierForLevelWinAnimation;

		// Token: 0x04002A4C RID: 10828
		private bool _oneSuccessfulResponseFetched;
	}
}
