using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Application.Player.Scripts
{
	// Token: 0x02000B95 RID: 2965
	public interface IPlayerService : IRestartableService, IService, IInitializable, IDisposable, IDataInitializable, IInitializeForNewDownload
	{
		// Token: 0x0600655A RID: 25946
		int PeekNextLevel();

		// Token: 0x0600655B RID: 25947
		int GetLevel();

		// Token: 0x0600655C RID: 25948
		void SetLevel(int level);

		// Token: 0x0600655D RID: 25949
		void IncreaseLevel();

		// Token: 0x0600655E RID: 25950
		void IncreaseRetryCount();

		// Token: 0x0600655F RID: 25951
		void IncreaseDailyRetryCount();

		// Token: 0x06006560 RID: 25952
		void SetLastEnteredDaily(DateTime dateTime);

		// Token: 0x06006561 RID: 25953
		void SetIsLevelInProgress(bool isLevelInProgress);

		// Token: 0x06006562 RID: 25954
		bool GetIsLevelInProgress();

		// Token: 0x06006563 RID: 25955
		int GetRetryCount();

		// Token: 0x06006564 RID: 25956
		int GetDailyRetryCount();

		// Token: 0x06006565 RID: 25957
		string GetUserId();

		// Token: 0x06006566 RID: 25958
		string GetFacebookId();

		// Token: 0x06006567 RID: 25959
		string GetAppleId();

		// Token: 0x06006568 RID: 25960
		ProfileInfo GetProfileInfo();

		// Token: 0x06006569 RID: 25961
		void SetProfileInfo(ProfileInfo profileInfo);

		// Token: 0x0600656A RID: 25962
		bool IsSignedInToFacebook();

		// Token: 0x0600656B RID: 25963
		bool IsSignedInToApple();

		// Token: 0x0600656C RID: 25964
		void SetFacebookId(string facebookId);

		// Token: 0x0600656D RID: 25965
		void SetAppleId(string appleId);

		// Token: 0x0600656E RID: 25966
		bool IsBlockerIntroduced(int blockerId);

		// Token: 0x0600656F RID: 25967
		void SetIsBlockerIntroduced(int blockerId);

		// Token: 0x06006570 RID: 25968
		bool IsBlockerIntroducedOld(ItemType blockerType);

		// Token: 0x06006571 RID: 25969
		bool TryIncreaseFirstTryLevelWinCount();

		// Token: 0x06006572 RID: 25970
		int GetFirstTryLevelWinCount();

		// Token: 0x06006573 RID: 25971
		int GetSessionCount();

		// Token: 0x06006574 RID: 25972
		void SaveLastSelectedSeedId(string selectedSeedId);

		// Token: 0x06006575 RID: 25973
		string GetLastSelectedSeedId();

		// Token: 0x06006576 RID: 25974
		void CacheLevelSeeds(LevelSeedCacheData cacheData);

		// Token: 0x06006577 RID: 25975
		LevelSeedCacheData GetLevelSeedCache();

		// Token: 0x06006578 RID: 25976
		void UpdateUserName(string dataUserName);

		// Token: 0x06006579 RID: 25977
		void IncreaseStreakCount();

		// Token: 0x0600657A RID: 25978
		void ResetStreakCount();

		// Token: 0x0600657B RID: 25979
		int GetStreakCount();

		// Token: 0x0600657C RID: 25980
		void IncreaseStreakCountStartsFrom20();

		// Token: 0x0600657D RID: 25981
		void ResetStreakCountStartsFrom20();

		// Token: 0x0600657E RID: 25982
		int GetStreakCountStartsFrom20();

		// Token: 0x0600657F RID: 25983
		void TryCacheFirstCpm(double adInfoRevenue);

		// Token: 0x06006580 RID: 25984
		double GetFirstCpmAsDollar();

		// Token: 0x06006581 RID: 25985
		void TryCacheLastCpm(double cpmAsDollar);

		// Token: 0x06006582 RID: 25986
		double GetLastCpmAsDollar();

		// Token: 0x06006583 RID: 25987
		bool CanUseNewFailFlow();

		// Token: 0x06006584 RID: 25988
		AdjustAttributionModel GetAttributionModel();

		// Token: 0x06006585 RID: 25989
		void SetAttributionModel(AdjustAttributionModel adjustAttributionModel);

		// Token: 0x06006586 RID: 25990
		bool HasAttributionModel();

		// Token: 0x06006587 RID: 25991
		bool IsOldUserBefore920();

		// Token: 0x06006588 RID: 25992
		bool CanUsePlayIntegrityToken();

		// Token: 0x06006589 RID: 25993
		int GetSnitchRetryCount();

		// Token: 0x0600658A RID: 25994
		void IncreaseSnitchRetryCount();

		// Token: 0x0600658B RID: 25995
		void SetUserPublicId(string userPublicId);

		// Token: 0x0600658C RID: 25996
		string GetUserPublicId();

		// Token: 0x0600658D RID: 25997
		DateTime GetFirstOpenTime();

		// Token: 0x0600658E RID: 25998
		List<string> GetProfileTokens();

		// Token: 0x0600658F RID: 25999
		void AddProfileToken(string tokenId);

		// Token: 0x06006590 RID: 26000
		void ClearProfileTokens();

		// Token: 0x06006591 RID: 26001
		List<ProfileFrameInfo> GetProfileFrames();

		// Token: 0x06006592 RID: 26002
		void AddProfileFrame(ProfileFrameInfo frameInfo);

		// Token: 0x06006593 RID: 26003
		List<ProfileNameStyleInfo> GetProfileNameStyles();

		// Token: 0x06006594 RID: 26004
		void AddProfileNameStyle(ProfileNameStyleInfo nameStyleInfo);

		// Token: 0x06006595 RID: 26005
		bool IsMegaShuffleIntroduced();

		// Token: 0x06006596 RID: 26006
		bool IsRevealIntroduced();

		// Token: 0x06006597 RID: 26007
		void SetMegaShuffleIntroduced();

		// Token: 0x06006598 RID: 26008
		void SetRevealIntroduced();

		// Token: 0x06006599 RID: 26009
		void ResetMegaShuffleIntroduction();

		// Token: 0x0600659A RID: 26010
		void ResetRevealIntroduction();
	}
}
