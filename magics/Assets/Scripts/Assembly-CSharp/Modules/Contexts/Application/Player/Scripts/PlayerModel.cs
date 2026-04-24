using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.Levels.Scripts.LevelModelService;

namespace Modules.Contexts.Application.Player.Scripts
{
	// Token: 0x02000B97 RID: 2967
	public class PlayerModel
	{
		// Token: 0x170012EC RID: 4844
		// (get) Token: 0x0600659F RID: 26015 RVA: 0x00020DD5 File Offset: 0x0001EFD5
		// (set) Token: 0x060065A0 RID: 26016 RVA: 0x00020DDD File Offset: 0x0001EFDD
		public int Level { get; set; }

		// Token: 0x170012ED RID: 4845
		// (get) Token: 0x060065A1 RID: 26017 RVA: 0x00020DE6 File Offset: 0x0001EFE6
		// (set) Token: 0x060065A2 RID: 26018 RVA: 0x00020DEE File Offset: 0x0001EFEE
		public bool IsLevelInProgress { get; set; }

		// Token: 0x170012EE RID: 4846
		// (get) Token: 0x060065A3 RID: 26019 RVA: 0x00020DF7 File Offset: 0x0001EFF7
		// (set) Token: 0x060065A4 RID: 26020 RVA: 0x00020DFF File Offset: 0x0001EFFF
		public int RetryCount { get; set; }

		// Token: 0x170012EF RID: 4847
		// (get) Token: 0x060065A5 RID: 26021 RVA: 0x00020E08 File Offset: 0x0001F008
		// (set) Token: 0x060065A6 RID: 26022 RVA: 0x00020E10 File Offset: 0x0001F010
		public int FirstTryLevelWinCount { get; set; }

		// Token: 0x170012F0 RID: 4848
		// (get) Token: 0x060065A7 RID: 26023 RVA: 0x00020E19 File Offset: 0x0001F019
		// (set) Token: 0x060065A8 RID: 26024 RVA: 0x00020E21 File Offset: 0x0001F021
		public string UserId { get; set; }

		// Token: 0x170012F1 RID: 4849
		// (get) Token: 0x060065A9 RID: 26025 RVA: 0x00020E2A File Offset: 0x0001F02A
		// (set) Token: 0x060065AA RID: 26026 RVA: 0x00020E32 File Offset: 0x0001F032
		public string LastSelectedSeedId { get; set; }

		// Token: 0x170012F2 RID: 4850
		// (get) Token: 0x060065AB RID: 26027 RVA: 0x00020E3B File Offset: 0x0001F03B
		// (set) Token: 0x060065AC RID: 26028 RVA: 0x00020E43 File Offset: 0x0001F043
		public LevelSeedCacheData LevelSeedsCache { get; set; }

		// Token: 0x170012F3 RID: 4851
		// (get) Token: 0x060065AD RID: 26029 RVA: 0x00020E4C File Offset: 0x0001F04C
		// (set) Token: 0x060065AE RID: 26030 RVA: 0x00020E54 File Offset: 0x0001F054
		public int SessionCount { get; set; }

		// Token: 0x170012F4 RID: 4852
		// (get) Token: 0x060065AF RID: 26031 RVA: 0x00020E5D File Offset: 0x0001F05D
		// (set) Token: 0x060065B0 RID: 26032 RVA: 0x00020E65 File Offset: 0x0001F065
		public int StreakCount { get; set; }

		// Token: 0x170012F5 RID: 4853
		// (get) Token: 0x060065B1 RID: 26033 RVA: 0x00020E6E File Offset: 0x0001F06E
		// (set) Token: 0x060065B2 RID: 26034 RVA: 0x00020E76 File Offset: 0x0001F076
		public int StreakCountStartsFrom20 { get; set; }

		// Token: 0x170012F6 RID: 4854
		// (get) Token: 0x060065B3 RID: 26035 RVA: 0x00020E7F File Offset: 0x0001F07F
		// (set) Token: 0x060065B4 RID: 26036 RVA: 0x00020E87 File Offset: 0x0001F087
		public double FirstCpmAsDollar { get; set; }

		// Token: 0x170012F7 RID: 4855
		// (get) Token: 0x060065B5 RID: 26037 RVA: 0x00020E90 File Offset: 0x0001F090
		// (set) Token: 0x060065B6 RID: 26038 RVA: 0x00020E98 File Offset: 0x0001F098
		public ProfileInfo ProfileInfo { get; set; }

		// Token: 0x170012F8 RID: 4856
		// (get) Token: 0x060065B7 RID: 26039 RVA: 0x00020EA1 File Offset: 0x0001F0A1
		// (set) Token: 0x060065B8 RID: 26040 RVA: 0x00020EA9 File Offset: 0x0001F0A9
		public int DailyRetryCount { get; set; }

		// Token: 0x170012F9 RID: 4857
		// (get) Token: 0x060065B9 RID: 26041 RVA: 0x00020EB2 File Offset: 0x0001F0B2
		// (set) Token: 0x060065BA RID: 26042 RVA: 0x00020EBA File Offset: 0x0001F0BA
		public DateTime LastEnteredDailyDate { get; set; }

		// Token: 0x170012FA RID: 4858
		// (get) Token: 0x060065BB RID: 26043 RVA: 0x00020EC3 File Offset: 0x0001F0C3
		// (set) Token: 0x060065BC RID: 26044 RVA: 0x00020ECB File Offset: 0x0001F0CB
		public string FirstInstallApplicationVersion { get; set; }

		// Token: 0x170012FB RID: 4859
		// (get) Token: 0x060065BD RID: 26045 RVA: 0x00020ED4 File Offset: 0x0001F0D4
		// (set) Token: 0x060065BE RID: 26046 RVA: 0x00020EDC File Offset: 0x0001F0DC
		public bool FirstInstallVersion753OrEarlier { get; set; }

		// Token: 0x170012FC RID: 4860
		// (get) Token: 0x060065BF RID: 26047 RVA: 0x00020EE5 File Offset: 0x0001F0E5
		// (set) Token: 0x060065C0 RID: 26048 RVA: 0x00020EED File Offset: 0x0001F0ED
		public List<int> IntroducedBlockers { get; set; }

		// Token: 0x170012FD RID: 4861
		// (get) Token: 0x060065C1 RID: 26049 RVA: 0x00020EF6 File Offset: 0x0001F0F6
		// (set) Token: 0x060065C2 RID: 26050 RVA: 0x00020EFE File Offset: 0x0001F0FE
		public AdjustAttributionModel AdjustAttributionModel { get; set; }

		// Token: 0x170012FE RID: 4862
		// (get) Token: 0x060065C3 RID: 26051 RVA: 0x00020F07 File Offset: 0x0001F107
		// (set) Token: 0x060065C4 RID: 26052 RVA: 0x00020F0F File Offset: 0x0001F10F
		public double LastCpmAsDollar { get; set; }

		// Token: 0x170012FF RID: 4863
		// (get) Token: 0x060065C5 RID: 26053 RVA: 0x00020F18 File Offset: 0x0001F118
		// (set) Token: 0x060065C6 RID: 26054 RVA: 0x00020F20 File Offset: 0x0001F120
		public DateTime FirstOpenTime { get; set; }

		// Token: 0x17001300 RID: 4864
		// (get) Token: 0x060065C7 RID: 26055 RVA: 0x00020F29 File Offset: 0x0001F129
		// (set) Token: 0x060065C8 RID: 26056 RVA: 0x00020F31 File Offset: 0x0001F131
		public int SnitchRetryCount { get; set; }

		// Token: 0x17001301 RID: 4865
		// (get) Token: 0x060065C9 RID: 26057 RVA: 0x00020F3A File Offset: 0x0001F13A
		// (set) Token: 0x060065CA RID: 26058 RVA: 0x00020F42 File Offset: 0x0001F142
		public List<string> Tokens { get; set; }

		// Token: 0x17001302 RID: 4866
		// (get) Token: 0x060065CB RID: 26059 RVA: 0x00020F4B File Offset: 0x0001F14B
		// (set) Token: 0x060065CC RID: 26060 RVA: 0x00020F53 File Offset: 0x0001F153
		public List<ProfileFrameInfo> FrameInfos { get; set; }

		// Token: 0x17001303 RID: 4867
		// (get) Token: 0x060065CD RID: 26061 RVA: 0x00020F5C File Offset: 0x0001F15C
		// (set) Token: 0x060065CE RID: 26062 RVA: 0x00020F64 File Offset: 0x0001F164
		public List<ProfileNameStyleInfo> NameStyleInfos { get; set; }

		// Token: 0x17001304 RID: 4868
		// (get) Token: 0x060065CF RID: 26063 RVA: 0x00020F6D File Offset: 0x0001F16D
		// (set) Token: 0x060065D0 RID: 26064 RVA: 0x00020F75 File Offset: 0x0001F175
		public bool MegaShuffleIntroduced { get; set; }

		// Token: 0x17001305 RID: 4869
		// (get) Token: 0x060065D1 RID: 26065 RVA: 0x00020F7E File Offset: 0x0001F17E
		// (set) Token: 0x060065D2 RID: 26066 RVA: 0x00020F86 File Offset: 0x0001F186
		public bool RevealIntroduced { get; set; }
	}
}
