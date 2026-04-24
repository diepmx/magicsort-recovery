using System;
using UnityEngine;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI
{
	// Token: 0x02000A2B RID: 2603
	public class DuckFestivalProgressAnimationConfig : ScriptableObject
	{
		// Token: 0x17001086 RID: 4230
		// (get) Token: 0x06005802 RID: 22530 RVA: 0x0001CC3D File Offset: 0x0001AE3D
		// (set) Token: 0x06005803 RID: 22531 RVA: 0x0001CC45 File Offset: 0x0001AE45
		public float ProgressBarFillDuration { get; private set; }

		// Token: 0x17001087 RID: 4231
		// (get) Token: 0x06005804 RID: 22532 RVA: 0x0001CC4E File Offset: 0x0001AE4E
		// (set) Token: 0x06005805 RID: 22533 RVA: 0x0001CC56 File Offset: 0x0001AE56
		public AnimationCurve ProgressFillCurve { get; private set; }

		// Token: 0x17001088 RID: 4232
		// (get) Token: 0x06005806 RID: 22534 RVA: 0x0001CC5F File Offset: 0x0001AE5F
		// (set) Token: 0x06005807 RID: 22535 RVA: 0x0001CC67 File Offset: 0x0001AE67
		public Vector2 ProgressBarMinMaxFillValue { get; private set; }

		// Token: 0x17001089 RID: 4233
		// (get) Token: 0x06005808 RID: 22536 RVA: 0x0001CC70 File Offset: 0x0001AE70
		// (set) Token: 0x06005809 RID: 22537 RVA: 0x0001CC78 File Offset: 0x0001AE78
		public float ProgressBarMaxFillValueForFullFill { get; private set; }

		// Token: 0x1700108A RID: 4234
		// (get) Token: 0x0600580A RID: 22538 RVA: 0x0001CC81 File Offset: 0x0001AE81
		// (set) Token: 0x0600580B RID: 22539 RVA: 0x0001CC89 File Offset: 0x0001AE89
		public float CurrencyViewScaleDuration { get; private set; }

		// Token: 0x1700108B RID: 4235
		// (get) Token: 0x0600580C RID: 22540 RVA: 0x0001CC92 File Offset: 0x0001AE92
		// (set) Token: 0x0600580D RID: 22541 RVA: 0x0001CC9A File Offset: 0x0001AE9A
		public AnimationCurve CurrencyViewInScaleCurve { get; private set; }

		// Token: 0x1700108C RID: 4236
		// (get) Token: 0x0600580E RID: 22542 RVA: 0x0001CCA3 File Offset: 0x0001AEA3
		// (set) Token: 0x0600580F RID: 22543 RVA: 0x0001CCAB File Offset: 0x0001AEAB
		public AnimationCurve CurrencyViewOutScaleCurve { get; private set; }

		// Token: 0x1700108D RID: 4237
		// (get) Token: 0x06005810 RID: 22544 RVA: 0x0001CCB4 File Offset: 0x0001AEB4
		// (set) Token: 0x06005811 RID: 22545 RVA: 0x0001CCBC File Offset: 0x0001AEBC
		public float FloatingCurrencyViewTargetYOffset { get; private set; }

		// Token: 0x1700108E RID: 4238
		// (get) Token: 0x06005812 RID: 22546 RVA: 0x0001CCC5 File Offset: 0x0001AEC5
		// (set) Token: 0x06005813 RID: 22547 RVA: 0x0001CCCD File Offset: 0x0001AECD
		public float FloatingCurrencyViewDuration { get; private set; }

		// Token: 0x1700108F RID: 4239
		// (get) Token: 0x06005814 RID: 22548 RVA: 0x0001CCD6 File Offset: 0x0001AED6
		// (set) Token: 0x06005815 RID: 22549 RVA: 0x0001CCDE File Offset: 0x0001AEDE
		public AnimationCurve FloatingCurrencyViewCurve { get; private set; }

		// Token: 0x17001090 RID: 4240
		// (get) Token: 0x06005816 RID: 22550 RVA: 0x0001CCE7 File Offset: 0x0001AEE7
		// (set) Token: 0x06005817 RID: 22551 RVA: 0x0001CCEF File Offset: 0x0001AEEF
		public Vector3 FloatingCurrencyTargetScale { get; private set; }

		// Token: 0x17001091 RID: 4241
		// (get) Token: 0x06005818 RID: 22552 RVA: 0x0001CCF8 File Offset: 0x0001AEF8
		// (set) Token: 0x06005819 RID: 22553 RVA: 0x0001CD00 File Offset: 0x0001AF00
		public float FloatingCurrencyScaleDuration { get; private set; }

		// Token: 0x17001092 RID: 4242
		// (get) Token: 0x0600581A RID: 22554 RVA: 0x0001CD09 File Offset: 0x0001AF09
		// (set) Token: 0x0600581B RID: 22555 RVA: 0x0001CD11 File Offset: 0x0001AF11
		public AnimationCurve FloatingCurrencyScaleCurve { get; private set; }

		// Token: 0x17001093 RID: 4243
		// (get) Token: 0x0600581C RID: 22556 RVA: 0x0001CD1A File Offset: 0x0001AF1A
		// (set) Token: 0x0600581D RID: 22557 RVA: 0x0001CD22 File Offset: 0x0001AF22
		public Vector3 CurrencyStartScale { get; private set; }

		// Token: 0x17001094 RID: 4244
		// (get) Token: 0x0600581E RID: 22558 RVA: 0x0001CD2B File Offset: 0x0001AF2B
		// (set) Token: 0x0600581F RID: 22559 RVA: 0x0001CD33 File Offset: 0x0001AF33
		public float FloatingCurrencyFadeDelay { get; private set; }

		// Token: 0x17001095 RID: 4245
		// (get) Token: 0x06005820 RID: 22560 RVA: 0x0001CD3C File Offset: 0x0001AF3C
		// (set) Token: 0x06005821 RID: 22561 RVA: 0x0001CD44 File Offset: 0x0001AF44
		public float FloatingCurrencyFadeDuration { get; private set; }

		// Token: 0x17001096 RID: 4246
		// (get) Token: 0x06005822 RID: 22562 RVA: 0x0001CD4D File Offset: 0x0001AF4D
		// (set) Token: 0x06005823 RID: 22563 RVA: 0x0001CD55 File Offset: 0x0001AF55
		public float BackgroundFadeTarget { get; private set; }

		// Token: 0x17001097 RID: 4247
		// (get) Token: 0x06005824 RID: 22564 RVA: 0x0001CD5E File Offset: 0x0001AF5E
		// (set) Token: 0x06005825 RID: 22565 RVA: 0x0001CD66 File Offset: 0x0001AF66
		public float BackgroundFadeDuration { get; private set; }

		// Token: 0x17001098 RID: 4248
		// (get) Token: 0x06005826 RID: 22566 RVA: 0x0001CD6F File Offset: 0x0001AF6F
		// (set) Token: 0x06005827 RID: 22567 RVA: 0x0001CD77 File Offset: 0x0001AF77
		public Vector3 BezierAOffset { get; private set; }

		// Token: 0x17001099 RID: 4249
		// (get) Token: 0x06005828 RID: 22568 RVA: 0x0001CD80 File Offset: 0x0001AF80
		// (set) Token: 0x06005829 RID: 22569 RVA: 0x0001CD88 File Offset: 0x0001AF88
		public Vector3 BezierBOffset { get; private set; }

		// Token: 0x1700109A RID: 4250
		// (get) Token: 0x0600582A RID: 22570 RVA: 0x0001CD91 File Offset: 0x0001AF91
		// (set) Token: 0x0600582B RID: 22571 RVA: 0x0001CD99 File Offset: 0x0001AF99
		public float CurrencyBezierPathDuration { get; private set; }

		// Token: 0x1700109B RID: 4251
		// (get) Token: 0x0600582C RID: 22572 RVA: 0x0001CDA2 File Offset: 0x0001AFA2
		// (set) Token: 0x0600582D RID: 22573 RVA: 0x0001CDAA File Offset: 0x0001AFAA
		public AnimationCurve CurrencyBezierMoveCurve { get; private set; }

		// Token: 0x1700109C RID: 4252
		// (get) Token: 0x0600582E RID: 22574 RVA: 0x0001CDB3 File Offset: 0x0001AFB3
		// (set) Token: 0x0600582F RID: 22575 RVA: 0x0001CDBB File Offset: 0x0001AFBB
		public float CurrencyOnPlaceParticleTime { get; private set; }

		// Token: 0x1700109D RID: 4253
		// (get) Token: 0x06005830 RID: 22576 RVA: 0x0001CDC4 File Offset: 0x0001AFC4
		// (set) Token: 0x06005831 RID: 22577 RVA: 0x0001CDCC File Offset: 0x0001AFCC
		public float TapToClaimTextTime { get; private set; }

		// Token: 0x1700109E RID: 4254
		// (get) Token: 0x06005832 RID: 22578 RVA: 0x0001CDD5 File Offset: 0x0001AFD5
		// (set) Token: 0x06005833 RID: 22579 RVA: 0x0001CDDD File Offset: 0x0001AFDD
		public float TapToClaimTextScaleDuration { get; private set; }

		// Token: 0x1700109F RID: 4255
		// (get) Token: 0x06005834 RID: 22580 RVA: 0x0001CDE6 File Offset: 0x0001AFE6
		// (set) Token: 0x06005835 RID: 22581 RVA: 0x0001CDEE File Offset: 0x0001AFEE
		public AnimationCurve TapToClaimTextScaleCurve { get; private set; }

		// Token: 0x170010A0 RID: 4256
		// (get) Token: 0x06005836 RID: 22582 RVA: 0x0001CDF7 File Offset: 0x0001AFF7
		// (set) Token: 0x06005837 RID: 22583 RVA: 0x0001CDFF File Offset: 0x0001AFFF
		public AnimationCurve TextScaleOutCurve { get; private set; }

		// Token: 0x170010A1 RID: 4257
		// (get) Token: 0x06005838 RID: 22584 RVA: 0x0001CE08 File Offset: 0x0001B008
		// (set) Token: 0x06005839 RID: 22585 RVA: 0x0001CE10 File Offset: 0x0001B010
		public Vector2Int MinMaxCoinRewardAmount { get; private set; }

		// Token: 0x170010A2 RID: 4258
		// (get) Token: 0x0600583A RID: 22586 RVA: 0x0001CE19 File Offset: 0x0001B019
		// (set) Token: 0x0600583B RID: 22587 RVA: 0x0001CE21 File Offset: 0x0001B021
		public Vector2Int MinMaxCoinViewAmount { get; private set; }

		// Token: 0x170010A3 RID: 4259
		// (get) Token: 0x0600583C RID: 22588 RVA: 0x0001CE2A File Offset: 0x0001B02A
		// (set) Token: 0x0600583D RID: 22589 RVA: 0x0001CE32 File Offset: 0x0001B032
		public float CoinSpawnDelayConsecutive { get; private set; }

		// Token: 0x170010A4 RID: 4260
		// (get) Token: 0x0600583E RID: 22590 RVA: 0x0001CE3B File Offset: 0x0001B03B
		// (set) Token: 0x0600583F RID: 22591 RVA: 0x0001CE43 File Offset: 0x0001B043
		public Vector2 CoinSpawnRandomRange { get; private set; }

		// Token: 0x170010A5 RID: 4261
		// (get) Token: 0x06005840 RID: 22592 RVA: 0x0001CE4C File Offset: 0x0001B04C
		// (set) Token: 0x06005841 RID: 22593 RVA: 0x0001CE54 File Offset: 0x0001B054
		public Vector3 CurrencyViewTargetScale { get; private set; }

		// Token: 0x170010A6 RID: 4262
		// (get) Token: 0x06005842 RID: 22594 RVA: 0x0001CE5D File Offset: 0x0001B05D
		// (set) Token: 0x06005843 RID: 22595 RVA: 0x0001CE65 File Offset: 0x0001B065
		public float CurrencyViewSoloScaleDuration { get; private set; }

		// Token: 0x170010A7 RID: 4263
		// (get) Token: 0x06005844 RID: 22596 RVA: 0x0001CE6E File Offset: 0x0001B06E
		// (set) Token: 0x06005845 RID: 22597 RVA: 0x0001CE76 File Offset: 0x0001B076
		public AnimationCurve CurrencyViewScaleCurve { get; private set; }

		// Token: 0x170010A8 RID: 4264
		// (get) Token: 0x06005846 RID: 22598 RVA: 0x0001CE7F File Offset: 0x0001B07F
		// (set) Token: 0x06005847 RID: 22599 RVA: 0x0001CE87 File Offset: 0x0001B087
		public float FullStepProgressBarFillDuration { get; private set; }

		// Token: 0x170010A9 RID: 4265
		// (get) Token: 0x06005848 RID: 22600 RVA: 0x0001CE90 File Offset: 0x0001B090
		// (set) Token: 0x06005849 RID: 22601 RVA: 0x0001CE98 File Offset: 0x0001B098
		public AnimationCurve FullStepProgressBarFillCurve { get; private set; }

		// Token: 0x170010AA RID: 4266
		// (get) Token: 0x0600584A RID: 22602 RVA: 0x0001CEA1 File Offset: 0x0001B0A1
		// (set) Token: 0x0600584B RID: 22603 RVA: 0x0001CEA9 File Offset: 0x0001B0A9
		public Vector3 WhiteOutlineCurrencyStartScale { get; private set; }

		// Token: 0x170010AB RID: 4267
		// (get) Token: 0x0600584C RID: 22604 RVA: 0x0001CEB2 File Offset: 0x0001B0B2
		// (set) Token: 0x0600584D RID: 22605 RVA: 0x0001CEBA File Offset: 0x0001B0BA
		public float EventFinishedTextScaleInTime { get; private set; }

		// Token: 0x170010AC RID: 4268
		// (get) Token: 0x0600584E RID: 22606 RVA: 0x0001CEC3 File Offset: 0x0001B0C3
		// (set) Token: 0x0600584F RID: 22607 RVA: 0x0001CECB File Offset: 0x0001B0CB
		public float EventFinishedTextScaleInDuration { get; private set; }

		// Token: 0x170010AD RID: 4269
		// (get) Token: 0x06005850 RID: 22608 RVA: 0x0001CED4 File Offset: 0x0001B0D4
		// (set) Token: 0x06005851 RID: 22609 RVA: 0x0001CEDC File Offset: 0x0001B0DC
		public AnimationCurve EventFinishedTextScaleInCurve { get; private set; }

		// Token: 0x170010AE RID: 4270
		// (get) Token: 0x06005852 RID: 22610 RVA: 0x0001CEE5 File Offset: 0x0001B0E5
		// (set) Token: 0x06005853 RID: 22611 RVA: 0x0001CEED File Offset: 0x0001B0ED
		public AnimationCurve FirstShowPopupScrollCurve { get; private set; }

		// Token: 0x170010AF RID: 4271
		// (get) Token: 0x06005854 RID: 22612 RVA: 0x0001CEF6 File Offset: 0x0001B0F6
		// (set) Token: 0x06005855 RID: 22613 RVA: 0x0001CEFE File Offset: 0x0001B0FE
		public float FirstShowPopupScrollTime { get; private set; }

		// Token: 0x170010B0 RID: 4272
		// (get) Token: 0x06005856 RID: 22614 RVA: 0x0001CF07 File Offset: 0x0001B107
		// (set) Token: 0x06005857 RID: 22615 RVA: 0x0001CF0F File Offset: 0x0001B10F
		public float FirstShowPopupScrollDuration { get; private set; }

		// Token: 0x170010B1 RID: 4273
		// (get) Token: 0x06005858 RID: 22616 RVA: 0x0001CF18 File Offset: 0x0001B118
		// (set) Token: 0x06005859 RID: 22617 RVA: 0x0001CF20 File Offset: 0x0001B120
		public float FirstShowPopupInfoPopupTime { get; private set; }

		// Token: 0x170010B2 RID: 4274
		// (get) Token: 0x0600585A RID: 22618 RVA: 0x0001CF29 File Offset: 0x0001B129
		// (set) Token: 0x0600585B RID: 22619 RVA: 0x0001CF31 File Offset: 0x0001B131
		public float FirstShowPopupEnableInputTime { get; private set; }

		// Token: 0x170010B3 RID: 4275
		// (get) Token: 0x0600585C RID: 22620 RVA: 0x0001CF3A File Offset: 0x0001B13A
		// (set) Token: 0x0600585D RID: 22621 RVA: 0x0001CF42 File Offset: 0x0001B142
		public Vector3 PopupShowFirstScale { get; private set; }

		// Token: 0x170010B4 RID: 4276
		// (get) Token: 0x0600585E RID: 22622 RVA: 0x0001CF4B File Offset: 0x0001B14B
		// (set) Token: 0x0600585F RID: 22623 RVA: 0x0001CF53 File Offset: 0x0001B153
		public float PopupShowFirstScaleDuration { get; private set; }

		// Token: 0x170010B5 RID: 4277
		// (get) Token: 0x06005860 RID: 22624 RVA: 0x0001CF5C File Offset: 0x0001B15C
		// (set) Token: 0x06005861 RID: 22625 RVA: 0x0001CF64 File Offset: 0x0001B164
		public AnimationCurve PopupShowFirstScaleCurve { get; private set; }

		// Token: 0x170010B6 RID: 4278
		// (get) Token: 0x06005862 RID: 22626 RVA: 0x0001CF6D File Offset: 0x0001B16D
		// (set) Token: 0x06005863 RID: 22627 RVA: 0x0001CF75 File Offset: 0x0001B175
		public float SoloRewardTextScaleTime { get; private set; }
	}
}
