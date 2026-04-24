using System;

namespace Modules.Contexts.Application.RemoteConfig.Scripts
{
	// Token: 0x02000BEA RID: 3050
	[Serializable]
	public class RootLevelConfigModel
	{
		// Token: 0x1700140E RID: 5134
		// (get) Token: 0x06006990 RID: 27024 RVA: 0x000224A1 File Offset: 0x000206A1
		// (set) Token: 0x06006991 RID: 27025 RVA: 0x000224A9 File Offset: 0x000206A9
		public bool IsVibrationOn { get; set; }

		// Token: 0x1700140F RID: 5135
		// (get) Token: 0x06006992 RID: 27026 RVA: 0x000224B2 File Offset: 0x000206B2
		// (set) Token: 0x06006993 RID: 27027 RVA: 0x000224BA File Offset: 0x000206BA
		public bool IsOgPlayStyle { get; set; }

		// Token: 0x17001410 RID: 5136
		// (get) Token: 0x06006994 RID: 27028 RVA: 0x000224C3 File Offset: 0x000206C3
		// (set) Token: 0x06006995 RID: 27029 RVA: 0x000224CB File Offset: 0x000206CB
		public bool IsSmallBackgroundEnable { get; set; }

		// Token: 0x17001411 RID: 5137
		// (get) Token: 0x06006996 RID: 27030 RVA: 0x000224D4 File Offset: 0x000206D4
		// (set) Token: 0x06006997 RID: 27031 RVA: 0x000224DC File Offset: 0x000206DC
		public int ColorVariant { get; set; }

		// Token: 0x17001412 RID: 5138
		// (get) Token: 0x06006998 RID: 27032 RVA: 0x000224E5 File Offset: 0x000206E5
		// (set) Token: 0x06006999 RID: 27033 RVA: 0x000224ED File Offset: 0x000206ED
		public bool IsNewTryAgainFlowEnabled { get; set; }

		// Token: 0x17001413 RID: 5139
		// (get) Token: 0x0600699A RID: 27034 RVA: 0x000224F6 File Offset: 0x000206F6
		// (set) Token: 0x0600699B RID: 27035 RVA: 0x000224FE File Offset: 0x000206FE
		public bool IsRevealBoosterEnabled { get; set; }

		// Token: 0x17001414 RID: 5140
		// (get) Token: 0x0600699C RID: 27036 RVA: 0x00022507 File Offset: 0x00020707
		// (set) Token: 0x0600699D RID: 27037 RVA: 0x0002250F File Offset: 0x0002070F
		public int SessionStartPopUpShowLimit { get; set; }

		// Token: 0x17001415 RID: 5141
		// (get) Token: 0x0600699E RID: 27038 RVA: 0x00022518 File Offset: 0x00020718
		// (set) Token: 0x0600699F RID: 27039 RVA: 0x00022520 File Offset: 0x00020720
		public bool IsWelcomeBackEnabled { get; set; }

		// Token: 0x17001416 RID: 5142
		// (get) Token: 0x060069A0 RID: 27040 RVA: 0x00022529 File Offset: 0x00020729
		// (set) Token: 0x060069A1 RID: 27041 RVA: 0x00022531 File Offset: 0x00020731
		public bool IsSessionStartPopupShowLimitEnabled { get; set; }

		// Token: 0x17001417 RID: 5143
		// (get) Token: 0x060069A2 RID: 27042 RVA: 0x0002253A File Offset: 0x0002073A
		// (set) Token: 0x060069A3 RID: 27043 RVA: 0x00022542 File Offset: 0x00020742
		public int HomeReturnPopupShowLimit { get; set; }

		// Token: 0x17001418 RID: 5144
		// (get) Token: 0x060069A4 RID: 27044 RVA: 0x0002254B File Offset: 0x0002074B
		// (set) Token: 0x060069A5 RID: 27045 RVA: 0x00022553 File Offset: 0x00020753
		public bool IsHomeReturnPopupShowLimitEnabled { get; set; }

		// Token: 0x17001419 RID: 5145
		// (get) Token: 0x060069A6 RID: 27046 RVA: 0x0002255C File Offset: 0x0002075C
		// (set) Token: 0x060069A7 RID: 27047 RVA: 0x00022564 File Offset: 0x00020764
		public int LevelEndPopupsAbGroup { get; set; }

		// Token: 0x1700141A RID: 5146
		// (get) Token: 0x060069A8 RID: 27048 RVA: 0x0002256D File Offset: 0x0002076D
		// (set) Token: 0x060069A9 RID: 27049 RVA: 0x00022575 File Offset: 0x00020775
		public bool IsAndroidIapVerificationEnabled { get; set; }

		// Token: 0x1700141B RID: 5147
		// (get) Token: 0x060069AA RID: 27050 RVA: 0x0002257E File Offset: 0x0002077E
		// (set) Token: 0x060069AB RID: 27051 RVA: 0x00022586 File Offset: 0x00020786
		public bool IsForcedNamePopupEnabled { get; set; }

		// Token: 0x1700141C RID: 5148
		// (get) Token: 0x060069AC RID: 27052 RVA: 0x0002258F File Offset: 0x0002078F
		// (set) Token: 0x060069AD RID: 27053 RVA: 0x00022597 File Offset: 0x00020797
		public bool IsNoInternetPopupEnable { get; set; }

		// Token: 0x1700141D RID: 5149
		// (get) Token: 0x060069AE RID: 27054 RVA: 0x000225A0 File Offset: 0x000207A0
		// (set) Token: 0x060069AF RID: 27055 RVA: 0x000225A8 File Offset: 0x000207A8
		public bool IsMusicEnabled { get; set; }

		// Token: 0x1700141E RID: 5150
		// (get) Token: 0x060069B0 RID: 27056 RVA: 0x000225B1 File Offset: 0x000207B1
		// (set) Token: 0x060069B1 RID: 27057 RVA: 0x000225B9 File Offset: 0x000207B9
		public bool IsFlatBuffer { get; set; }

		// Token: 0x1700141F RID: 5151
		// (get) Token: 0x060069B2 RID: 27058 RVA: 0x000225C2 File Offset: 0x000207C2
		// (set) Token: 0x060069B3 RID: 27059 RVA: 0x000225CA File Offset: 0x000207CA
		public bool IsGameCenterEnabled { get; set; }

		// Token: 0x17001420 RID: 5152
		// (get) Token: 0x060069B4 RID: 27060 RVA: 0x000225D3 File Offset: 0x000207D3
		// (set) Token: 0x060069B5 RID: 27061 RVA: 0x000225DB File Offset: 0x000207DB
		public bool IsAppleSignInEnabled { get; set; }

		// Token: 0x17001421 RID: 5153
		// (get) Token: 0x060069B6 RID: 27062 RVA: 0x000225E4 File Offset: 0x000207E4
		// (set) Token: 0x060069B7 RID: 27063 RVA: 0x000225EC File Offset: 0x000207EC
		public bool IsNewBottleVisualsEnabled { get; set; }

		// Token: 0x17001422 RID: 5154
		// (get) Token: 0x060069B8 RID: 27064 RVA: 0x000225F5 File Offset: 0x000207F5
		// (set) Token: 0x060069B9 RID: 27065 RVA: 0x000225FD File Offset: 0x000207FD
		public bool IsNewBlockerVisualsEnabled { get; set; }

		// Token: 0x17001423 RID: 5155
		// (get) Token: 0x060069BA RID: 27066 RVA: 0x00022606 File Offset: 0x00020806
		// (set) Token: 0x060069BB RID: 27067 RVA: 0x0002260E File Offset: 0x0002080E
		public bool IsBackgroundAndShelvesEnabled { get; set; }

		// Token: 0x17001424 RID: 5156
		// (get) Token: 0x060069BC RID: 27068 RVA: 0x00022617 File Offset: 0x00020817
		// (set) Token: 0x060069BD RID: 27069 RVA: 0x0002261F File Offset: 0x0002081F
		public bool IsNewLobbyIconsEnabled { get; set; }

		// Token: 0x17001425 RID: 5157
		// (get) Token: 0x060069BE RID: 27070 RVA: 0x00022628 File Offset: 0x00020828
		// (set) Token: 0x060069BF RID: 27071 RVA: 0x00022630 File Offset: 0x00020830
		public bool IsNewBottleParticlesEnabled { get; set; }

		// Token: 0x17001426 RID: 5158
		// (get) Token: 0x060069C0 RID: 27072 RVA: 0x00022639 File Offset: 0x00020839
		// (set) Token: 0x060069C1 RID: 27073 RVA: 0x00022641 File Offset: 0x00020841
		public int InGameBoosterVariant { get; set; }

		// Token: 0x17001427 RID: 5159
		// (get) Token: 0x060069C2 RID: 27074 RVA: 0x0002264A File Offset: 0x0002084A
		// (set) Token: 0x060069C3 RID: 27075 RVA: 0x00022652 File Offset: 0x00020852
		public int MegaShuffleRetryCount { get; set; }

		// Token: 0x17001428 RID: 5160
		// (get) Token: 0x060069C4 RID: 27076 RVA: 0x0002265B File Offset: 0x0002085B
		// (set) Token: 0x060069C5 RID: 27077 RVA: 0x00022663 File Offset: 0x00020863
		public int MegaShuffleEmptyBottleProbability { get; set; }
	}
}
