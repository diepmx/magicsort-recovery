using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.config.ads
{
	// Token: 0x02000D0B RID: 3339
	public struct GetAdConfigResponse : IFlatbufferObject
	{
		// Token: 0x1700166B RID: 5739
		// (get) Token: 0x06007818 RID: 30744 RVA: 0x00024A98 File Offset: 0x00022C98
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007819 RID: 30745 RVA: 0x00024A9B File Offset: 0x00022C9B
		public static void ValidateVersion()
		{
		}

		// Token: 0x0600781A RID: 30746 RVA: 0x0002EEE4 File Offset: 0x0002D0E4
		public static GetAdConfigResponse GetRootAsGetAdConfigResponse(ByteBuffer _bb)
		{
			return default(GetAdConfigResponse);
		}

		// Token: 0x0600781B RID: 30747 RVA: 0x0002EEFC File Offset: 0x0002D0FC
		public static GetAdConfigResponse GetRootAsGetAdConfigResponse(ByteBuffer _bb, GetAdConfigResponse obj)
		{
			return default(GetAdConfigResponse);
		}

		// Token: 0x0600781C RID: 30748 RVA: 0x00024A9D File Offset: 0x00022C9D
		public static bool VerifyGetAdConfigResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x0600781D RID: 30749 RVA: 0x00024AA0 File Offset: 0x00022CA0
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x0600781E RID: 30750 RVA: 0x0002EF14 File Offset: 0x0002D114
		public GetAdConfigResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetAdConfigResponse);
		}

		// Token: 0x1700166C RID: 5740
		// (get) Token: 0x0600781F RID: 30751 RVA: 0x00024AA2 File Offset: 0x00022CA2
		public bool IsMaxSdkEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700166D RID: 5741
		// (get) Token: 0x06007820 RID: 30752 RVA: 0x00024AA5 File Offset: 0x00022CA5
		public bool IsInterEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700166E RID: 5742
		// (get) Token: 0x06007821 RID: 30753 RVA: 0x00024AA8 File Offset: 0x00022CA8
		public int FirstLevelToShowInter
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700166F RID: 5743
		// (get) Token: 0x06007822 RID: 30754 RVA: 0x00024AAB File Offset: 0x00022CAB
		public int InterShowFrequencyInSeconds
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17001670 RID: 5744
		// (get) Token: 0x06007823 RID: 30755 RVA: 0x00024AAE File Offset: 0x00022CAE
		public bool IsBannerEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001671 RID: 5745
		// (get) Token: 0x06007824 RID: 30756 RVA: 0x00024AB1 File Offset: 0x00022CB1
		public long FirstLevelToShowBanner
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001672 RID: 5746
		// (get) Token: 0x06007825 RID: 30757 RVA: 0x00024AB5 File Offset: 0x00022CB5
		public bool Is2xRewardedEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001673 RID: 5747
		// (get) Token: 0x06007826 RID: 30758 RVA: 0x00024AB8 File Offset: 0x00022CB8
		public long FirstLevelToShow2xRewarded
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001674 RID: 5748
		// (get) Token: 0x06007827 RID: 30759 RVA: 0x00024ABC File Offset: 0x00022CBC
		public bool IsLifeRewardedEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001675 RID: 5749
		// (get) Token: 0x06007828 RID: 30760 RVA: 0x00024ABF File Offset: 0x00022CBF
		public bool Is2xEnabledForRegularLevels
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001676 RID: 5750
		// (get) Token: 0x06007829 RID: 30761 RVA: 0x00024AC2 File Offset: 0x00022CC2
		public bool Is2xEnabledForHardLevels
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001677 RID: 5751
		// (get) Token: 0x0600782A RID: 30762 RVA: 0x00024AC5 File Offset: 0x00022CC5
		public bool IsNew2xRewardedEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001678 RID: 5752
		// (get) Token: 0x0600782B RID: 30763 RVA: 0x00024AC8 File Offset: 0x00022CC8
		public long FirstLevelToShowNew2xRewarded
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001679 RID: 5753
		// (get) Token: 0x0600782C RID: 30764 RVA: 0x00024ACC File Offset: 0x00022CCC
		public long CoinAmountNew2xRewardedForRegular
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700167A RID: 5754
		// (get) Token: 0x0600782D RID: 30765 RVA: 0x00024AD0 File Offset: 0x00022CD0
		public long CoinAmountNew2xRewardedForHard
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700167B RID: 5755
		// (get) Token: 0x0600782E RID: 30766 RVA: 0x00024AD4 File Offset: 0x00022CD4
		public long CoinAmountNew2xRewardedForSuperHard
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700167C RID: 5756
		// (get) Token: 0x0600782F RID: 30767 RVA: 0x00024AD8 File Offset: 0x00022CD8
		public bool IsWatchAndWinEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06007830 RID: 30768 RVA: 0x0002EF2C File Offset: 0x0002D12C
		public static Offset<GetAdConfigResponse> CreateGetAdConfigResponse(FlatBufferBuilder builder, bool IsMaxSdkEnabled = false, bool IsInterEnabled = false, int FirstLevelToShowInter = 0, int InterShowFrequencyInSeconds = 0, bool IsBannerEnabled = false, long FirstLevelToShowBanner = 0L, bool Is2xRewardedEnabled = false, long FirstLevelToShow2xRewarded = 0L, bool IsLifeRewardedEnabled = false, bool Is2xEnabledForRegularLevels = false, bool Is2xEnabledForHardLevels = false, bool IsNew2xRewardedEnabled = false, long FirstLevelToShowNew2xRewarded = 0L, long CoinAmountNew2xRewardedForRegular = 0L, long CoinAmountNew2xRewardedForHard = 0L, long CoinAmountNew2xRewardedForSuperHard = 0L, bool IsWatchAndWinEnabled = false)
		{
			return default(Offset<GetAdConfigResponse>);
		}

		// Token: 0x06007831 RID: 30769 RVA: 0x00024ADB File Offset: 0x00022CDB
		public static void StartGetAdConfigResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007832 RID: 30770 RVA: 0x00024ADD File Offset: 0x00022CDD
		public static void AddIsMaxSdkEnabled(FlatBufferBuilder builder, bool isMaxSdkEnabled)
		{
		}

		// Token: 0x06007833 RID: 30771 RVA: 0x00024ADF File Offset: 0x00022CDF
		public static void AddIsInterEnabled(FlatBufferBuilder builder, bool isInterEnabled)
		{
		}

		// Token: 0x06007834 RID: 30772 RVA: 0x00024AE1 File Offset: 0x00022CE1
		public static void AddFirstLevelToShowInter(FlatBufferBuilder builder, int firstLevelToShowInter)
		{
		}

		// Token: 0x06007835 RID: 30773 RVA: 0x00024AE3 File Offset: 0x00022CE3
		public static void AddInterShowFrequencyInSeconds(FlatBufferBuilder builder, int interShowFrequencyInSeconds)
		{
		}

		// Token: 0x06007836 RID: 30774 RVA: 0x00024AE5 File Offset: 0x00022CE5
		public static void AddIsBannerEnabled(FlatBufferBuilder builder, bool isBannerEnabled)
		{
		}

		// Token: 0x06007837 RID: 30775 RVA: 0x00024AE7 File Offset: 0x00022CE7
		public static void AddFirstLevelToShowBanner(FlatBufferBuilder builder, long firstLevelToShowBanner)
		{
		}

		// Token: 0x06007838 RID: 30776 RVA: 0x00024AE9 File Offset: 0x00022CE9
		public static void AddIs2xRewardedEnabled(FlatBufferBuilder builder, bool is2xRewardedEnabled)
		{
		}

		// Token: 0x06007839 RID: 30777 RVA: 0x00024AEB File Offset: 0x00022CEB
		public static void AddFirstLevelToShow2xRewarded(FlatBufferBuilder builder, long firstLevelToShow2xRewarded)
		{
		}

		// Token: 0x0600783A RID: 30778 RVA: 0x00024AED File Offset: 0x00022CED
		public static void AddIsLifeRewardedEnabled(FlatBufferBuilder builder, bool isLifeRewardedEnabled)
		{
		}

		// Token: 0x0600783B RID: 30779 RVA: 0x00024AEF File Offset: 0x00022CEF
		public static void AddIs2xEnabledForRegularLevels(FlatBufferBuilder builder, bool is2xEnabledForRegularLevels)
		{
		}

		// Token: 0x0600783C RID: 30780 RVA: 0x00024AF1 File Offset: 0x00022CF1
		public static void AddIs2xEnabledForHardLevels(FlatBufferBuilder builder, bool is2xEnabledForHardLevels)
		{
		}

		// Token: 0x0600783D RID: 30781 RVA: 0x00024AF3 File Offset: 0x00022CF3
		public static void AddIsNew2xRewardedEnabled(FlatBufferBuilder builder, bool isNew2xRewardedEnabled)
		{
		}

		// Token: 0x0600783E RID: 30782 RVA: 0x00024AF5 File Offset: 0x00022CF5
		public static void AddFirstLevelToShowNew2xRewarded(FlatBufferBuilder builder, long firstLevelToShowNew2xRewarded)
		{
		}

		// Token: 0x0600783F RID: 30783 RVA: 0x00024AF7 File Offset: 0x00022CF7
		public static void AddCoinAmountNew2xRewardedForRegular(FlatBufferBuilder builder, long coinAmountNew2xRewardedForRegular)
		{
		}

		// Token: 0x06007840 RID: 30784 RVA: 0x00024AF9 File Offset: 0x00022CF9
		public static void AddCoinAmountNew2xRewardedForHard(FlatBufferBuilder builder, long coinAmountNew2xRewardedForHard)
		{
		}

		// Token: 0x06007841 RID: 30785 RVA: 0x00024AFB File Offset: 0x00022CFB
		public static void AddCoinAmountNew2xRewardedForSuperHard(FlatBufferBuilder builder, long coinAmountNew2xRewardedForSuperHard)
		{
		}

		// Token: 0x06007842 RID: 30786 RVA: 0x00024AFD File Offset: 0x00022CFD
		public static void AddIsWatchAndWinEnabled(FlatBufferBuilder builder, bool isWatchAndWinEnabled)
		{
		}

		// Token: 0x06007843 RID: 30787 RVA: 0x0002EF44 File Offset: 0x0002D144
		public static Offset<GetAdConfigResponse> EndGetAdConfigResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetAdConfigResponse>);
		}

		// Token: 0x06007844 RID: 30788 RVA: 0x00024AFF File Offset: 0x00022CFF
		public static void FinishGetAdConfigResponseBuffer(FlatBufferBuilder builder, Offset<GetAdConfigResponse> offset)
		{
		}

		// Token: 0x06007845 RID: 30789 RVA: 0x00024B01 File Offset: 0x00022D01
		public static void FinishSizePrefixedGetAdConfigResponseBuffer(FlatBufferBuilder builder, Offset<GetAdConfigResponse> offset)
		{
		}

		// Token: 0x0400406D RID: 16493
		private Table __p;
	}
}
