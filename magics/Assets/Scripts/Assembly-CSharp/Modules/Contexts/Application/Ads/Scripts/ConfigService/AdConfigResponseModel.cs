using System;

namespace Modules.Contexts.Application.Ads.Scripts.ConfigService
{
	// Token: 0x02000C27 RID: 3111
	[Serializable]
	public class AdConfigResponseModel
	{
		// Token: 0x17001469 RID: 5225
		// (get) Token: 0x06006D5F RID: 27999 RVA: 0x0002314C File Offset: 0x0002134C
		// (set) Token: 0x06006D60 RID: 28000 RVA: 0x00023154 File Offset: 0x00021354
		public bool IsMaxSdkEnabled { get; set; }

		// Token: 0x1700146A RID: 5226
		// (get) Token: 0x06006D61 RID: 28001 RVA: 0x0002315D File Offset: 0x0002135D
		// (set) Token: 0x06006D62 RID: 28002 RVA: 0x00023165 File Offset: 0x00021365
		public bool IsInterEnabled { get; set; }

		// Token: 0x1700146B RID: 5227
		// (get) Token: 0x06006D63 RID: 28003 RVA: 0x0002316E File Offset: 0x0002136E
		// (set) Token: 0x06006D64 RID: 28004 RVA: 0x00023176 File Offset: 0x00021376
		public int FirstLevelToShowInter { get; set; }

		// Token: 0x1700146C RID: 5228
		// (get) Token: 0x06006D65 RID: 28005 RVA: 0x0002317F File Offset: 0x0002137F
		// (set) Token: 0x06006D66 RID: 28006 RVA: 0x00023187 File Offset: 0x00021387
		public int FirstLevelToShowBanner { get; set; }

		// Token: 0x1700146D RID: 5229
		// (get) Token: 0x06006D67 RID: 28007 RVA: 0x00023190 File Offset: 0x00021390
		// (set) Token: 0x06006D68 RID: 28008 RVA: 0x00023198 File Offset: 0x00021398
		public int InterShowFrequencyInSeconds { get; set; }

		// Token: 0x1700146E RID: 5230
		// (get) Token: 0x06006D69 RID: 28009 RVA: 0x000231A1 File Offset: 0x000213A1
		// (set) Token: 0x06006D6A RID: 28010 RVA: 0x000231A9 File Offset: 0x000213A9
		public bool IsBannerEnabled { get; set; }

		// Token: 0x1700146F RID: 5231
		// (get) Token: 0x06006D6B RID: 28011 RVA: 0x000231B2 File Offset: 0x000213B2
		// (set) Token: 0x06006D6C RID: 28012 RVA: 0x000231BA File Offset: 0x000213BA
		public bool Is2xRewardedEnabled { get; set; }

		// Token: 0x17001470 RID: 5232
		// (get) Token: 0x06006D6D RID: 28013 RVA: 0x000231C3 File Offset: 0x000213C3
		// (set) Token: 0x06006D6E RID: 28014 RVA: 0x000231CB File Offset: 0x000213CB
		public int FirstLevelToShow2xRewarded { get; set; }

		// Token: 0x17001471 RID: 5233
		// (get) Token: 0x06006D6F RID: 28015 RVA: 0x000231D4 File Offset: 0x000213D4
		// (set) Token: 0x06006D70 RID: 28016 RVA: 0x000231DC File Offset: 0x000213DC
		public bool Is2xEnabledForRegularLevels { get; set; }

		// Token: 0x17001472 RID: 5234
		// (get) Token: 0x06006D71 RID: 28017 RVA: 0x000231E5 File Offset: 0x000213E5
		// (set) Token: 0x06006D72 RID: 28018 RVA: 0x000231ED File Offset: 0x000213ED
		public bool Is2xEnabledForHardLevels { get; set; }

		// Token: 0x17001473 RID: 5235
		// (get) Token: 0x06006D73 RID: 28019 RVA: 0x000231F6 File Offset: 0x000213F6
		// (set) Token: 0x06006D74 RID: 28020 RVA: 0x000231FE File Offset: 0x000213FE
		public bool IsNew2xRewardedEnabled { get; set; }

		// Token: 0x17001474 RID: 5236
		// (get) Token: 0x06006D75 RID: 28021 RVA: 0x00023207 File Offset: 0x00021407
		// (set) Token: 0x06006D76 RID: 28022 RVA: 0x0002320F File Offset: 0x0002140F
		public int FirstLevelToShowNew2xRewarded { get; set; }

		// Token: 0x17001475 RID: 5237
		// (get) Token: 0x06006D77 RID: 28023 RVA: 0x00023218 File Offset: 0x00021418
		// (set) Token: 0x06006D78 RID: 28024 RVA: 0x00023220 File Offset: 0x00021420
		public int CoinAmountNew2xRewardedForRegular { get; set; }

		// Token: 0x17001476 RID: 5238
		// (get) Token: 0x06006D79 RID: 28025 RVA: 0x00023229 File Offset: 0x00021429
		// (set) Token: 0x06006D7A RID: 28026 RVA: 0x00023231 File Offset: 0x00021431
		public int CoinAmountNew2xRewardedForHard { get; set; }

		// Token: 0x17001477 RID: 5239
		// (get) Token: 0x06006D7B RID: 28027 RVA: 0x0002323A File Offset: 0x0002143A
		// (set) Token: 0x06006D7C RID: 28028 RVA: 0x00023242 File Offset: 0x00021442
		public int CoinAmountNew2xRewardedForSuperHard { get; set; }

		// Token: 0x17001478 RID: 5240
		// (get) Token: 0x06006D7D RID: 28029 RVA: 0x0002324B File Offset: 0x0002144B
		// (set) Token: 0x06006D7E RID: 28030 RVA: 0x00023253 File Offset: 0x00021453
		public bool IsLifeRewardedEnabled { get; set; }

		// Token: 0x17001479 RID: 5241
		// (get) Token: 0x06006D7F RID: 28031 RVA: 0x0002325C File Offset: 0x0002145C
		// (set) Token: 0x06006D80 RID: 28032 RVA: 0x00023264 File Offset: 0x00021464
		public bool IsWatchAndWinEnabled { get; set; }

		// Token: 0x1700147A RID: 5242
		// (get) Token: 0x06006D81 RID: 28033 RVA: 0x0002326D File Offset: 0x0002146D
		// (set) Token: 0x06006D82 RID: 28034 RVA: 0x00023275 File Offset: 0x00021475
		public int RegularLevelWinCoinReward { get; set; }

		// Token: 0x1700147B RID: 5243
		// (get) Token: 0x06006D83 RID: 28035 RVA: 0x0002327E File Offset: 0x0002147E
		// (set) Token: 0x06006D84 RID: 28036 RVA: 0x00023286 File Offset: 0x00021486
		public int HardLevelWinCoinReward { get; set; }

		// Token: 0x1700147C RID: 5244
		// (get) Token: 0x06006D85 RID: 28037 RVA: 0x0002328F File Offset: 0x0002148F
		// (set) Token: 0x06006D86 RID: 28038 RVA: 0x00023297 File Offset: 0x00021497
		public int SuperHardLevelWinCoinReward { get; set; }

		// Token: 0x1700147D RID: 5245
		// (get) Token: 0x06006D87 RID: 28039 RVA: 0x000232A0 File Offset: 0x000214A0
		// (set) Token: 0x06006D88 RID: 28040 RVA: 0x000232A8 File Offset: 0x000214A8
		public bool IsLaterInterEnabled { get; set; }

		// Token: 0x1700147E RID: 5246
		// (get) Token: 0x06006D89 RID: 28041 RVA: 0x000232B1 File Offset: 0x000214B1
		// (set) Token: 0x06006D8A RID: 28042 RVA: 0x000232B9 File Offset: 0x000214B9
		public bool IsWheelOfFortuneEnabled { get; set; }

		// Token: 0x1700147F RID: 5247
		// (get) Token: 0x06006D8B RID: 28043 RVA: 0x000232C2 File Offset: 0x000214C2
		// (set) Token: 0x06006D8C RID: 28044 RVA: 0x000232CA File Offset: 0x000214CA
		public int WheelOfFortuneConfigType { get; set; }

		// Token: 0x17001480 RID: 5248
		// (get) Token: 0x06006D8D RID: 28045 RVA: 0x000232D3 File Offset: 0x000214D3
		// (set) Token: 0x06006D8E RID: 28046 RVA: 0x000232DB File Offset: 0x000214DB
		public bool IsEndlessEventDisabled { get; set; }

		// Token: 0x17001481 RID: 5249
		// (get) Token: 0x06006D8F RID: 28047 RVA: 0x000232E4 File Offset: 0x000214E4
		// (set) Token: 0x06006D90 RID: 28048 RVA: 0x000232EC File Offset: 0x000214EC
		public bool IsChooseOneOfferDisabled { get; set; }

		// Token: 0x17001482 RID: 5250
		// (get) Token: 0x06006D91 RID: 28049 RVA: 0x000232F5 File Offset: 0x000214F5
		// (set) Token: 0x06006D92 RID: 28050 RVA: 0x000232FD File Offset: 0x000214FD
		public bool PlayOnWithRewardedEnabled { get; set; }

		// Token: 0x17001483 RID: 5251
		// (get) Token: 0x06006D93 RID: 28051 RVA: 0x00023306 File Offset: 0x00021506
		// (set) Token: 0x06006D94 RID: 28052 RVA: 0x0002330E File Offset: 0x0002150E
		public int DailyPlayOnCount { get; set; }

		// Token: 0x17001484 RID: 5252
		// (get) Token: 0x06006D95 RID: 28053 RVA: 0x00023317 File Offset: 0x00021517
		// (set) Token: 0x06006D96 RID: 28054 RVA: 0x0002331F File Offset: 0x0002151F
		public int FirstLevelToShowPlayOnWithRewarded { get; set; }

		// Token: 0x17001485 RID: 5253
		// (get) Token: 0x06006D97 RID: 28055 RVA: 0x00023328 File Offset: 0x00021528
		// (set) Token: 0x06006D98 RID: 28056 RVA: 0x00023330 File Offset: 0x00021530
		public PlayOnWithRewardedVariantType PlayOnRewardedAdType { get; set; }
	}
}
