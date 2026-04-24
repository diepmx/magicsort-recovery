using System;
using System.Collections.Generic;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;
using Modules.Infrastructure.DI;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Persistence;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.Application.Player.Scripts
{
	// Token: 0x02000B9C RID: 2972
	public class PlayerService : IPlayerService, IRestartableService, IService, IInitializable, IDisposable, IDataInitializable, IInitializeForNewDownload, ILateUpdate, ISyncable, IDeletable
	{
		// Token: 0x060065FC RID: 26108 RVA: 0x000210C7 File Offset: 0x0001F2C7
		public PlayerService(ISaveLoad<PlayerModel> playerModelSaveLoad)
		{
		}

		// Token: 0x060065FD RID: 26109 RVA: 0x000210CF File Offset: 0x0001F2CF
		public void Initialize()
		{
		}

		// Token: 0x060065FE RID: 26110 RVA: 0x000210D1 File Offset: 0x0001F2D1
		public void InitializeData()
		{
		}

		// Token: 0x060065FF RID: 26111 RVA: 0x000210D3 File Offset: 0x0001F2D3
		public void Dispose()
		{
		}

		// Token: 0x06006600 RID: 26112 RVA: 0x000210D5 File Offset: 0x0001F2D5
		public bool CanUseNewFailFlow()
		{
			return false;
		}

		// Token: 0x06006601 RID: 26113 RVA: 0x000210D8 File Offset: 0x0001F2D8
		public bool CanUsePlayIntegrityToken()
		{
			return false;
		}

		// Token: 0x06006602 RID: 26114 RVA: 0x000210DB File Offset: 0x0001F2DB
		public bool IsOldUserBefore920()
		{
			return false;
		}

		// Token: 0x06006603 RID: 26115 RVA: 0x000210DE File Offset: 0x0001F2DE
		public AdjustAttributionModel GetAttributionModel()
		{
			return null;
		}

		// Token: 0x06006604 RID: 26116 RVA: 0x000210E1 File Offset: 0x0001F2E1
		public void SetAttributionModel(AdjustAttributionModel adjustAttributionModel)
		{
		}

		// Token: 0x06006605 RID: 26117 RVA: 0x000210E3 File Offset: 0x0001F2E3
		public bool HasAttributionModel()
		{
			return false;
		}

		// Token: 0x06006606 RID: 26118 RVA: 0x000210E6 File Offset: 0x0001F2E6
		private void TrySetFirstInstallApplicationVersion()
		{
		}

		// Token: 0x06006607 RID: 26119 RVA: 0x000210E8 File Offset: 0x0001F2E8
		public Version GetParsedFirstInstallVersion()
		{
			return null;
		}

		// Token: 0x06006608 RID: 26120 RVA: 0x000210EB File Offset: 0x0001F2EB
		public void UpdateUserName(string userName)
		{
		}

		// Token: 0x06006609 RID: 26121 RVA: 0x000210ED File Offset: 0x0001F2ED
		public void IncreaseStreakCount()
		{
		}

		// Token: 0x0600660A RID: 26122 RVA: 0x000210EF File Offset: 0x0001F2EF
		public void ResetStreakCount()
		{
		}

		// Token: 0x0600660B RID: 26123 RVA: 0x000210F1 File Offset: 0x0001F2F1
		public int GetStreakCount()
		{
			return 0;
		}

		// Token: 0x0600660C RID: 26124 RVA: 0x000210F4 File Offset: 0x0001F2F4
		public void IncreaseStreakCountStartsFrom20()
		{
		}

		// Token: 0x0600660D RID: 26125 RVA: 0x000210F6 File Offset: 0x0001F2F6
		public void ResetStreakCountStartsFrom20()
		{
		}

		// Token: 0x0600660E RID: 26126 RVA: 0x000210F8 File Offset: 0x0001F2F8
		public int GetStreakCountStartsFrom20()
		{
			return 0;
		}

		// Token: 0x0600660F RID: 26127 RVA: 0x000210FB File Offset: 0x0001F2FB
		public void TryCacheFirstCpm(double cpmAsDollar)
		{
		}

		// Token: 0x06006610 RID: 26128 RVA: 0x000210FD File Offset: 0x0001F2FD
		public double GetFirstCpmAsDollar()
		{
			return 0.0;
		}

		// Token: 0x06006611 RID: 26129 RVA: 0x00021108 File Offset: 0x0001F308
		public void TryCacheLastCpm(double cpmAsDollar)
		{
		}

		// Token: 0x06006612 RID: 26130 RVA: 0x0002110A File Offset: 0x0001F30A
		public double GetLastCpmAsDollar()
		{
			return 0.0;
		}

		// Token: 0x06006613 RID: 26131 RVA: 0x00021115 File Offset: 0x0001F315
		public int GetLevel()
		{
			return 0;
		}

		// Token: 0x06006614 RID: 26132 RVA: 0x00021118 File Offset: 0x0001F318
		public int PeekNextLevel()
		{
			return 0;
		}

		// Token: 0x06006615 RID: 26133 RVA: 0x0002111B File Offset: 0x0001F31B
		public void SetLevel(int level)
		{
		}

		// Token: 0x06006616 RID: 26134 RVA: 0x0002111D File Offset: 0x0001F31D
		public bool TryIncreaseFirstTryLevelWinCount()
		{
			return false;
		}

		// Token: 0x06006617 RID: 26135 RVA: 0x00021120 File Offset: 0x0001F320
		public int GetFirstTryLevelWinCount()
		{
			return 0;
		}

		// Token: 0x06006618 RID: 26136 RVA: 0x00021123 File Offset: 0x0001F323
		public void SetSessionCount(int sessionCount)
		{
		}

		// Token: 0x06006619 RID: 26137 RVA: 0x00021125 File Offset: 0x0001F325
		public int GetSessionCount()
		{
			return 0;
		}

		// Token: 0x0600661A RID: 26138 RVA: 0x00021128 File Offset: 0x0001F328
		public void SaveLastSelectedSeedId(string lastSelectedSeedId)
		{
		}

		// Token: 0x0600661B RID: 26139 RVA: 0x0002112A File Offset: 0x0001F32A
		public string GetLastSelectedSeedId()
		{
			return null;
		}

		// Token: 0x0600661C RID: 26140 RVA: 0x0002112D File Offset: 0x0001F32D
		public void CacheLevelSeeds(LevelSeedCacheData cacheData)
		{
		}

		// Token: 0x0600661D RID: 26141 RVA: 0x0002112F File Offset: 0x0001F32F
		public LevelSeedCacheData GetLevelSeedCache()
		{
			return null;
		}

		// Token: 0x0600661E RID: 26142 RVA: 0x00021132 File Offset: 0x0001F332
		public void IncreaseLevel()
		{
		}

		// Token: 0x0600661F RID: 26143 RVA: 0x00021134 File Offset: 0x0001F334
		public void IncreaseRetryCount()
		{
		}

		// Token: 0x06006620 RID: 26144 RVA: 0x00021136 File Offset: 0x0001F336
		public int GetRetryCount()
		{
			return 0;
		}

		// Token: 0x06006621 RID: 26145 RVA: 0x00021139 File Offset: 0x0001F339
		public void IncreaseDailyRetryCount()
		{
		}

		// Token: 0x06006622 RID: 26146 RVA: 0x0002113B File Offset: 0x0001F33B
		public int GetDailyRetryCount()
		{
			return 0;
		}

		// Token: 0x06006623 RID: 26147 RVA: 0x0002113E File Offset: 0x0001F33E
		public void SetLastEnteredDaily(DateTime dateTime)
		{
		}

		// Token: 0x06006624 RID: 26148 RVA: 0x00021140 File Offset: 0x0001F340
		public void SetIsLevelInProgress(bool isLevelInProgress)
		{
		}

		// Token: 0x06006625 RID: 26149 RVA: 0x00021142 File Offset: 0x0001F342
		public bool GetIsLevelInProgress()
		{
			return false;
		}

		// Token: 0x06006626 RID: 26150 RVA: 0x00021145 File Offset: 0x0001F345
		public void SetNewUserId()
		{
		}

		// Token: 0x06006627 RID: 26151 RVA: 0x00021147 File Offset: 0x0001F347
		public string GetUserId()
		{
			return null;
		}

		// Token: 0x06006628 RID: 26152 RVA: 0x0002114A File Offset: 0x0001F34A
		public void SetUserId(string userId)
		{
		}

		// Token: 0x06006629 RID: 26153 RVA: 0x0002114C File Offset: 0x0001F34C
		public string GetFacebookId()
		{
			return null;
		}

		// Token: 0x0600662A RID: 26154 RVA: 0x0002114F File Offset: 0x0001F34F
		public string GetAppleId()
		{
			return null;
		}

		// Token: 0x0600662B RID: 26155 RVA: 0x00021152 File Offset: 0x0001F352
		public ProfileInfo GetProfileInfo()
		{
			return null;
		}

		// Token: 0x0600662C RID: 26156 RVA: 0x00021155 File Offset: 0x0001F355
		public void SetProfileInfo(ProfileInfo profileInfo)
		{
		}

		// Token: 0x0600662D RID: 26157 RVA: 0x00021157 File Offset: 0x0001F357
		public bool IsSignedInToFacebook()
		{
			return false;
		}

		// Token: 0x0600662E RID: 26158 RVA: 0x0002115A File Offset: 0x0001F35A
		public void SetFacebookId(string facebookId)
		{
		}

		// Token: 0x0600662F RID: 26159 RVA: 0x0002115C File Offset: 0x0001F35C
		public void SetAppleId(string appleId)
		{
		}

		// Token: 0x06006630 RID: 26160 RVA: 0x0002115E File Offset: 0x0001F35E
		public bool IsSignedInToApple()
		{
			return false;
		}

		// Token: 0x06006631 RID: 26161 RVA: 0x00021161 File Offset: 0x0001F361
		public bool IsBlockerIntroduced(int blockerId)
		{
			return false;
		}

		// Token: 0x06006632 RID: 26162 RVA: 0x00021164 File Offset: 0x0001F364
		public void SetIsBlockerIntroduced(int blockerId)
		{
		}

		// Token: 0x06006633 RID: 26163 RVA: 0x00021166 File Offset: 0x0001F366
		public bool IsBlockerIntroducedOld(ItemType blockerType)
		{
			return false;
		}

		// Token: 0x06006634 RID: 26164 RVA: 0x00021169 File Offset: 0x0001F369
		public void LateUpdate()
		{
		}

		// Token: 0x06006635 RID: 26165 RVA: 0x0002116B File Offset: 0x0001F36B
		private void MarkDataForLateUpdate()
		{
		}

		// Token: 0x06006636 RID: 26166 RVA: 0x0002116D File Offset: 0x0001F36D
		public bool IsDataChangedSinceLastSave()
		{
			return false;
		}

		// Token: 0x06006637 RID: 26167 RVA: 0x00021170 File Offset: 0x0001F370
		private int GetLevelIncrement()
		{
			return 0;
		}

		// Token: 0x06006638 RID: 26168 RVA: 0x00021173 File Offset: 0x0001F373
		public void DataSynced()
		{
		}

		// Token: 0x06006639 RID: 26169 RVA: 0x00021175 File Offset: 0x0001F375
		public string SerializeModelForSync()
		{
			return null;
		}

		// Token: 0x0600663A RID: 26170 RVA: 0x00021178 File Offset: 0x0001F378
		public string GetSyncName()
		{
			return null;
		}

		// Token: 0x0600663B RID: 26171 RVA: 0x0002117B File Offset: 0x0001F37B
		public void OverwriteModelFromSync(string data)
		{
		}

		// Token: 0x0600663C RID: 26172 RVA: 0x0002117D File Offset: 0x0001F37D
		public void DeleteData()
		{
		}

		// Token: 0x0600663D RID: 26173 RVA: 0x0002117F File Offset: 0x0001F37F
		public int GetSnitchRetryCount()
		{
			return 0;
		}

		// Token: 0x0600663E RID: 26174 RVA: 0x00021182 File Offset: 0x0001F382
		public void IncreaseSnitchRetryCount()
		{
		}

		// Token: 0x0600663F RID: 26175 RVA: 0x00021184 File Offset: 0x0001F384
		public void SetUserPublicId(string userPublicId)
		{
		}

		// Token: 0x06006640 RID: 26176 RVA: 0x00021186 File Offset: 0x0001F386
		public string GetUserPublicId()
		{
			return null;
		}

		// Token: 0x06006641 RID: 26177 RVA: 0x0002AAA4 File Offset: 0x00028CA4
		public DateTime GetFirstOpenTime()
		{
			return default(DateTime);
		}

		// Token: 0x06006642 RID: 26178 RVA: 0x00021189 File Offset: 0x0001F389
		public List<string> GetProfileTokens()
		{
			return null;
		}

		// Token: 0x06006643 RID: 26179 RVA: 0x0002118C File Offset: 0x0001F38C
		public void AddProfileToken(string tokenId)
		{
		}

		// Token: 0x06006644 RID: 26180 RVA: 0x0002118E File Offset: 0x0001F38E
		public void ClearProfileTokens()
		{
		}

		// Token: 0x06006645 RID: 26181 RVA: 0x00021190 File Offset: 0x0001F390
		public List<ProfileFrameInfo> GetProfileFrames()
		{
			return null;
		}

		// Token: 0x06006646 RID: 26182 RVA: 0x00021193 File Offset: 0x0001F393
		public void AddProfileFrame(ProfileFrameInfo frameInfo)
		{
		}

		// Token: 0x06006647 RID: 26183 RVA: 0x00021195 File Offset: 0x0001F395
		public List<ProfileNameStyleInfo> GetProfileNameStyles()
		{
			return null;
		}

		// Token: 0x06006648 RID: 26184 RVA: 0x00021198 File Offset: 0x0001F398
		public void AddProfileNameStyle(ProfileNameStyleInfo nameStyleInfo)
		{
		}

		// Token: 0x06006649 RID: 26185 RVA: 0x0002119A File Offset: 0x0001F39A
		public void InitializeForNewDownload()
		{
		}

		// Token: 0x0600664A RID: 26186 RVA: 0x0002119C File Offset: 0x0001F39C
		public bool IsMegaShuffleIntroduced()
		{
			return false;
		}

		// Token: 0x0600664B RID: 26187 RVA: 0x0002119F File Offset: 0x0001F39F
		public void SetMegaShuffleIntroduced()
		{
		}

		// Token: 0x0600664C RID: 26188 RVA: 0x000211A1 File Offset: 0x0001F3A1
		public bool IsRevealIntroduced()
		{
			return false;
		}

		// Token: 0x0600664D RID: 26189 RVA: 0x000211A4 File Offset: 0x0001F3A4
		public void SetRevealIntroduced()
		{
		}

		// Token: 0x0600664E RID: 26190 RVA: 0x000211A6 File Offset: 0x0001F3A6
		public void ResetMegaShuffleIntroduction()
		{
		}

		// Token: 0x0600664F RID: 26191 RVA: 0x000211A8 File Offset: 0x0001F3A8
		public void ResetRevealIntroduction()
		{
		}

		// Token: 0x06006650 RID: 26192 RVA: 0x000211AA File Offset: 0x0001F3AA
		private void SetFourthBoosterIntroduced()
		{
		}

		// Token: 0x04003B40 RID: 15168
		private PlayerModel _playerModel;

		// Token: 0x04003B41 RID: 15169
		private readonly ISaveLoad<PlayerModel> _playerModelSaveLoad;

		// Token: 0x04003B42 RID: 15170
		private bool _isMarkedForLateUpdate;

		// Token: 0x04003B43 RID: 15171
		private bool _isDataChangedSinceLastSave;

		// Token: 0x04003B44 RID: 15172
		private bool _isInitialized;

		// Token: 0x04003B45 RID: 15173
		private string _userPublicId;
	}
}
