using System;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;

namespace Modules.Contexts.Application.Ads.Scripts
{
	// Token: 0x02000C1B RID: 3099
	[Serializable]
	public class AdConfigModel
	{
		// Token: 0x17001445 RID: 5189
		// (get) Token: 0x06006CC4 RID: 27844 RVA: 0x00022E10 File Offset: 0x00021010
		// (set) Token: 0x06006CC5 RID: 27845 RVA: 0x00022E18 File Offset: 0x00021018
		public bool IsMaxSdkEnabled { get; set; }

		// Token: 0x17001446 RID: 5190
		// (get) Token: 0x06006CC6 RID: 27846 RVA: 0x00022E21 File Offset: 0x00021021
		// (set) Token: 0x06006CC7 RID: 27847 RVA: 0x00022E29 File Offset: 0x00021029
		public bool IsInterEnabled { get; set; }

		// Token: 0x17001447 RID: 5191
		// (get) Token: 0x06006CC8 RID: 27848 RVA: 0x00022E32 File Offset: 0x00021032
		// (set) Token: 0x06006CC9 RID: 27849 RVA: 0x00022E3A File Offset: 0x0002103A
		public int FirstLevelToShowInter { get; set; }

		// Token: 0x17001448 RID: 5192
		// (get) Token: 0x06006CCA RID: 27850 RVA: 0x00022E43 File Offset: 0x00021043
		// (set) Token: 0x06006CCB RID: 27851 RVA: 0x00022E4B File Offset: 0x0002104B
		public int FirstLevelToShowBanner { get; set; }

		// Token: 0x17001449 RID: 5193
		// (get) Token: 0x06006CCC RID: 27852 RVA: 0x00022E54 File Offset: 0x00021054
		// (set) Token: 0x06006CCD RID: 27853 RVA: 0x00022E5C File Offset: 0x0002105C
		public int InterShowFrequencyInSeconds { get; set; }

		// Token: 0x1700144A RID: 5194
		// (get) Token: 0x06006CCE RID: 27854 RVA: 0x00022E65 File Offset: 0x00021065
		// (set) Token: 0x06006CCF RID: 27855 RVA: 0x00022E6D File Offset: 0x0002106D
		public bool IsBannerEnabled { get; set; }

		// Token: 0x1700144B RID: 5195
		// (get) Token: 0x06006CD0 RID: 27856 RVA: 0x00022E76 File Offset: 0x00021076
		// (set) Token: 0x06006CD1 RID: 27857 RVA: 0x00022E7E File Offset: 0x0002107E
		public bool Is2xRewardedEnabled { get; set; }

		// Token: 0x1700144C RID: 5196
		// (get) Token: 0x06006CD2 RID: 27858 RVA: 0x00022E87 File Offset: 0x00021087
		// (set) Token: 0x06006CD3 RID: 27859 RVA: 0x00022E8F File Offset: 0x0002108F
		public int FirstLevelToShow2xRewarded { get; set; }

		// Token: 0x1700144D RID: 5197
		// (get) Token: 0x06006CD4 RID: 27860 RVA: 0x00022E98 File Offset: 0x00021098
		// (set) Token: 0x06006CD5 RID: 27861 RVA: 0x00022EA0 File Offset: 0x000210A0
		public bool Is2xEnabledForRegularLevels { get; set; }

		// Token: 0x1700144E RID: 5198
		// (get) Token: 0x06006CD6 RID: 27862 RVA: 0x00022EA9 File Offset: 0x000210A9
		// (set) Token: 0x06006CD7 RID: 27863 RVA: 0x00022EB1 File Offset: 0x000210B1
		public bool Is2xEnabledForHardLevels { get; set; }

		// Token: 0x1700144F RID: 5199
		// (get) Token: 0x06006CD8 RID: 27864 RVA: 0x00022EBA File Offset: 0x000210BA
		// (set) Token: 0x06006CD9 RID: 27865 RVA: 0x00022EC2 File Offset: 0x000210C2
		public bool IsNew2xRewardedEnabled { get; set; }

		// Token: 0x17001450 RID: 5200
		// (get) Token: 0x06006CDA RID: 27866 RVA: 0x00022ECB File Offset: 0x000210CB
		// (set) Token: 0x06006CDB RID: 27867 RVA: 0x00022ED3 File Offset: 0x000210D3
		public int FirstLevelToShowNew2xRewarded { get; set; }

		// Token: 0x17001451 RID: 5201
		// (get) Token: 0x06006CDC RID: 27868 RVA: 0x00022EDC File Offset: 0x000210DC
		// (set) Token: 0x06006CDD RID: 27869 RVA: 0x00022EE4 File Offset: 0x000210E4
		public int CoinAmountNew2xRewardedForRegular { get; set; }

		// Token: 0x17001452 RID: 5202
		// (get) Token: 0x06006CDE RID: 27870 RVA: 0x00022EED File Offset: 0x000210ED
		// (set) Token: 0x06006CDF RID: 27871 RVA: 0x00022EF5 File Offset: 0x000210F5
		public int CoinAmountNew2xRewardedForHard { get; set; }

		// Token: 0x17001453 RID: 5203
		// (get) Token: 0x06006CE0 RID: 27872 RVA: 0x00022EFE File Offset: 0x000210FE
		// (set) Token: 0x06006CE1 RID: 27873 RVA: 0x00022F06 File Offset: 0x00021106
		public int CoinAmountNew2xRewardedForSuperHard { get; set; }

		// Token: 0x17001454 RID: 5204
		// (get) Token: 0x06006CE2 RID: 27874 RVA: 0x00022F0F File Offset: 0x0002110F
		// (set) Token: 0x06006CE3 RID: 27875 RVA: 0x00022F17 File Offset: 0x00021117
		public bool IsLifeRewardedEnabled { get; set; }

		// Token: 0x17001455 RID: 5205
		// (get) Token: 0x06006CE4 RID: 27876 RVA: 0x00022F20 File Offset: 0x00021120
		// (set) Token: 0x06006CE5 RID: 27877 RVA: 0x00022F28 File Offset: 0x00021128
		public bool IsInterResetAfterRewardedActive { get; set; }

		// Token: 0x17001456 RID: 5206
		// (get) Token: 0x06006CE6 RID: 27878 RVA: 0x00022F31 File Offset: 0x00021131
		// (set) Token: 0x06006CE7 RID: 27879 RVA: 0x00022F39 File Offset: 0x00021139
		public string ApplicationVersion { get; set; }

		// Token: 0x17001457 RID: 5207
		// (get) Token: 0x06006CE8 RID: 27880 RVA: 0x00022F42 File Offset: 0x00021142
		// (set) Token: 0x06006CE9 RID: 27881 RVA: 0x00022F4A File Offset: 0x0002114A
		public bool IsWatchAndWinEnabled { get; set; }

		// Token: 0x17001458 RID: 5208
		// (get) Token: 0x06006CEA RID: 27882 RVA: 0x00022F53 File Offset: 0x00021153
		// (set) Token: 0x06006CEB RID: 27883 RVA: 0x00022F5B File Offset: 0x0002115B
		public int RegularLevelWinCoinReward { get; set; }

		// Token: 0x17001459 RID: 5209
		// (get) Token: 0x06006CEC RID: 27884 RVA: 0x00022F64 File Offset: 0x00021164
		// (set) Token: 0x06006CED RID: 27885 RVA: 0x00022F6C File Offset: 0x0002116C
		public int HardLevelWinCoinReward { get; set; }

		// Token: 0x1700145A RID: 5210
		// (get) Token: 0x06006CEE RID: 27886 RVA: 0x00022F75 File Offset: 0x00021175
		// (set) Token: 0x06006CEF RID: 27887 RVA: 0x00022F7D File Offset: 0x0002117D
		public int SuperHardLevelWinCoinReward { get; set; }

		// Token: 0x1700145B RID: 5211
		// (get) Token: 0x06006CF0 RID: 27888 RVA: 0x00022F86 File Offset: 0x00021186
		// (set) Token: 0x06006CF1 RID: 27889 RVA: 0x00022F8E File Offset: 0x0002118E
		public bool IsLaterInterEnabled { get; set; }

		// Token: 0x1700145C RID: 5212
		// (get) Token: 0x06006CF2 RID: 27890 RVA: 0x00022F97 File Offset: 0x00021197
		// (set) Token: 0x06006CF3 RID: 27891 RVA: 0x00022F9F File Offset: 0x0002119F
		public bool IsWheelOfFortuneEnabled { get; set; }

		// Token: 0x1700145D RID: 5213
		// (get) Token: 0x06006CF4 RID: 27892 RVA: 0x00022FA8 File Offset: 0x000211A8
		// (set) Token: 0x06006CF5 RID: 27893 RVA: 0x00022FB0 File Offset: 0x000211B0
		public int WheelOfFortuneConfigType { get; set; }

		// Token: 0x1700145E RID: 5214
		// (get) Token: 0x06006CF6 RID: 27894 RVA: 0x00022FB9 File Offset: 0x000211B9
		// (set) Token: 0x06006CF7 RID: 27895 RVA: 0x00022FC1 File Offset: 0x000211C1
		public bool IsEndlessEventDisabled { get; set; }

		// Token: 0x1700145F RID: 5215
		// (get) Token: 0x06006CF8 RID: 27896 RVA: 0x00022FCA File Offset: 0x000211CA
		// (set) Token: 0x06006CF9 RID: 27897 RVA: 0x00022FD2 File Offset: 0x000211D2
		public bool IsChooseOneOfferDisabled { get; set; }

		// Token: 0x17001460 RID: 5216
		// (get) Token: 0x06006CFA RID: 27898 RVA: 0x00022FDB File Offset: 0x000211DB
		// (set) Token: 0x06006CFB RID: 27899 RVA: 0x00022FE3 File Offset: 0x000211E3
		public bool PlayOnWithRewardedEnabled { get; set; }

		// Token: 0x17001461 RID: 5217
		// (get) Token: 0x06006CFC RID: 27900 RVA: 0x00022FEC File Offset: 0x000211EC
		// (set) Token: 0x06006CFD RID: 27901 RVA: 0x00022FF4 File Offset: 0x000211F4
		public int PlayOnWithRewardedDailyLimit { get; set; }

		// Token: 0x17001462 RID: 5218
		// (get) Token: 0x06006CFE RID: 27902 RVA: 0x00022FFD File Offset: 0x000211FD
		// (set) Token: 0x06006CFF RID: 27903 RVA: 0x00023005 File Offset: 0x00021205
		public int FirstLevelToShowPlayOnWithRewarded { get; set; }

		// Token: 0x17001463 RID: 5219
		// (get) Token: 0x06006D00 RID: 27904 RVA: 0x0002300E File Offset: 0x0002120E
		// (set) Token: 0x06006D01 RID: 27905 RVA: 0x00023016 File Offset: 0x00021216
		public PlayOnWithRewardedVariantType PlayOnWithRewardedVariantType { get; set; }

		// Token: 0x06006D02 RID: 27906 RVA: 0x0002301F File Offset: 0x0002121F
		public int GetLevelWinCoinRewardByDifficulty(LevelDifficultyType levelDifficultyType)
		{
			return 0;
		}
	}
}
