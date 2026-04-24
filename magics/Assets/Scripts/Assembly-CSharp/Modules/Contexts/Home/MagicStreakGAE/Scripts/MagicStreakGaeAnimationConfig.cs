using System;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008BE RID: 2238
	[CreateAssetMenu(fileName = "MagicStreakGaeAnimationConfig", menuName = "Configs/MagicStreakGaeAnimationConfig")]
	public class MagicStreakGaeAnimationConfig : ScriptableObject
	{
		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x060048CC RID: 18636 RVA: 0x00017B9A File Offset: 0x00015D9A
		// (set) Token: 0x060048CD RID: 18637 RVA: 0x00017BA2 File Offset: 0x00015DA2
		public float ProgressBarFillDuration { get; private set; }

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x060048CE RID: 18638 RVA: 0x00017BAB File Offset: 0x00015DAB
		// (set) Token: 0x060048CF RID: 18639 RVA: 0x00017BB3 File Offset: 0x00015DB3
		public AnimationCurve ProgressFillCurve { get; private set; }

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x060048D0 RID: 18640 RVA: 0x00017BBC File Offset: 0x00015DBC
		// (set) Token: 0x060048D1 RID: 18641 RVA: 0x00017BC4 File Offset: 0x00015DC4
		public Vector2 ProgressBarMinMaxFillValue { get; private set; }

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x060048D2 RID: 18642 RVA: 0x00017BCD File Offset: 0x00015DCD
		// (set) Token: 0x060048D3 RID: 18643 RVA: 0x00017BD5 File Offset: 0x00015DD5
		public float ProgressBarMaxFillValueForFullFill { get; private set; }

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x060048D4 RID: 18644 RVA: 0x00017BDE File Offset: 0x00015DDE
		// (set) Token: 0x060048D5 RID: 18645 RVA: 0x00017BE6 File Offset: 0x00015DE6
		public float CurrencyViewScaleDuration { get; private set; }

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x060048D6 RID: 18646 RVA: 0x00017BEF File Offset: 0x00015DEF
		// (set) Token: 0x060048D7 RID: 18647 RVA: 0x00017BF7 File Offset: 0x00015DF7
		public AnimationCurve CurrencyViewInScaleCurve { get; private set; }

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x060048D8 RID: 18648 RVA: 0x00017C00 File Offset: 0x00015E00
		// (set) Token: 0x060048D9 RID: 18649 RVA: 0x00017C08 File Offset: 0x00015E08
		public AnimationCurve CurrencyViewOutScaleCurve { get; private set; }

		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x060048DA RID: 18650 RVA: 0x00017C11 File Offset: 0x00015E11
		// (set) Token: 0x060048DB RID: 18651 RVA: 0x00017C19 File Offset: 0x00015E19
		public float FloatingCurrencyViewTargetYOffset { get; private set; }

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x060048DC RID: 18652 RVA: 0x00017C22 File Offset: 0x00015E22
		// (set) Token: 0x060048DD RID: 18653 RVA: 0x00017C2A File Offset: 0x00015E2A
		public float FloatingCurrencyViewDuration { get; private set; }

		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x060048DE RID: 18654 RVA: 0x00017C33 File Offset: 0x00015E33
		// (set) Token: 0x060048DF RID: 18655 RVA: 0x00017C3B File Offset: 0x00015E3B
		public AnimationCurve FloatingCurrencyViewCurve { get; private set; }

		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x060048E0 RID: 18656 RVA: 0x00017C44 File Offset: 0x00015E44
		// (set) Token: 0x060048E1 RID: 18657 RVA: 0x00017C4C File Offset: 0x00015E4C
		public Vector3 FloatingCurrencyTargetScale { get; private set; }

		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x060048E2 RID: 18658 RVA: 0x00017C55 File Offset: 0x00015E55
		// (set) Token: 0x060048E3 RID: 18659 RVA: 0x00017C5D File Offset: 0x00015E5D
		public float FloatingCurrencyScaleDuration { get; private set; }

		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x060048E4 RID: 18660 RVA: 0x00017C66 File Offset: 0x00015E66
		// (set) Token: 0x060048E5 RID: 18661 RVA: 0x00017C6E File Offset: 0x00015E6E
		public AnimationCurve FloatingCurrencyScaleCurve { get; private set; }

		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x060048E6 RID: 18662 RVA: 0x00017C77 File Offset: 0x00015E77
		// (set) Token: 0x060048E7 RID: 18663 RVA: 0x00017C7F File Offset: 0x00015E7F
		public Vector3 CurrencyStartScale { get; private set; }

		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x060048E8 RID: 18664 RVA: 0x00017C88 File Offset: 0x00015E88
		// (set) Token: 0x060048E9 RID: 18665 RVA: 0x00017C90 File Offset: 0x00015E90
		public float FloatingCurrencyFadeDelay { get; private set; }

		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x060048EA RID: 18666 RVA: 0x00017C99 File Offset: 0x00015E99
		// (set) Token: 0x060048EB RID: 18667 RVA: 0x00017CA1 File Offset: 0x00015EA1
		public float FloatingCurrencyFadeDuration { get; private set; }

		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x060048EC RID: 18668 RVA: 0x00017CAA File Offset: 0x00015EAA
		// (set) Token: 0x060048ED RID: 18669 RVA: 0x00017CB2 File Offset: 0x00015EB2
		public float BackgroundFadeTarget { get; private set; }

		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x060048EE RID: 18670 RVA: 0x00017CBB File Offset: 0x00015EBB
		// (set) Token: 0x060048EF RID: 18671 RVA: 0x00017CC3 File Offset: 0x00015EC3
		public float BackgroundFadeDuration { get; private set; }

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x060048F0 RID: 18672 RVA: 0x00017CCC File Offset: 0x00015ECC
		// (set) Token: 0x060048F1 RID: 18673 RVA: 0x00017CD4 File Offset: 0x00015ED4
		public Vector3 BezierAOffset { get; private set; }

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x060048F2 RID: 18674 RVA: 0x00017CDD File Offset: 0x00015EDD
		// (set) Token: 0x060048F3 RID: 18675 RVA: 0x00017CE5 File Offset: 0x00015EE5
		public Vector3 BezierBOffset { get; private set; }

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x060048F4 RID: 18676 RVA: 0x00017CEE File Offset: 0x00015EEE
		// (set) Token: 0x060048F5 RID: 18677 RVA: 0x00017CF6 File Offset: 0x00015EF6
		public float CurrencyBezierPathDuration { get; private set; }

		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x060048F6 RID: 18678 RVA: 0x00017CFF File Offset: 0x00015EFF
		// (set) Token: 0x060048F7 RID: 18679 RVA: 0x00017D07 File Offset: 0x00015F07
		public AnimationCurve CurrencyBezierMoveCurve { get; private set; }

		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x060048F8 RID: 18680 RVA: 0x00017D10 File Offset: 0x00015F10
		// (set) Token: 0x060048F9 RID: 18681 RVA: 0x00017D18 File Offset: 0x00015F18
		public float CurrencyOnPlaceParticleTime { get; private set; }

		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x060048FA RID: 18682 RVA: 0x00017D21 File Offset: 0x00015F21
		// (set) Token: 0x060048FB RID: 18683 RVA: 0x00017D29 File Offset: 0x00015F29
		public float TapToClaimTextTime { get; private set; }

		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x060048FC RID: 18684 RVA: 0x00017D32 File Offset: 0x00015F32
		// (set) Token: 0x060048FD RID: 18685 RVA: 0x00017D3A File Offset: 0x00015F3A
		public float TapToClaimTextScaleDuration { get; private set; }

		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x060048FE RID: 18686 RVA: 0x00017D43 File Offset: 0x00015F43
		// (set) Token: 0x060048FF RID: 18687 RVA: 0x00017D4B File Offset: 0x00015F4B
		public AnimationCurve TapToClaimTextScaleCurve { get; private set; }

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x06004900 RID: 18688 RVA: 0x00017D54 File Offset: 0x00015F54
		// (set) Token: 0x06004901 RID: 18689 RVA: 0x00017D5C File Offset: 0x00015F5C
		public AnimationCurve TextScaleOutCurve { get; private set; }

		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x06004902 RID: 18690 RVA: 0x00017D65 File Offset: 0x00015F65
		// (set) Token: 0x06004903 RID: 18691 RVA: 0x00017D6D File Offset: 0x00015F6D
		public Vector2Int MinMaxCoinRewardAmount { get; private set; }

		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x06004904 RID: 18692 RVA: 0x00017D76 File Offset: 0x00015F76
		// (set) Token: 0x06004905 RID: 18693 RVA: 0x00017D7E File Offset: 0x00015F7E
		public Vector2Int MinMaxCoinViewAmount { get; private set; }

		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x06004906 RID: 18694 RVA: 0x00017D87 File Offset: 0x00015F87
		// (set) Token: 0x06004907 RID: 18695 RVA: 0x00017D8F File Offset: 0x00015F8F
		public float CoinSpawnDelayConsecutive { get; private set; }

		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x06004908 RID: 18696 RVA: 0x00017D98 File Offset: 0x00015F98
		// (set) Token: 0x06004909 RID: 18697 RVA: 0x00017DA0 File Offset: 0x00015FA0
		public Vector2 CoinSpawnRandomRange { get; private set; }

		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x0600490A RID: 18698 RVA: 0x00017DA9 File Offset: 0x00015FA9
		// (set) Token: 0x0600490B RID: 18699 RVA: 0x00017DB1 File Offset: 0x00015FB1
		public Vector3 CurrencyViewTargetScale { get; private set; }

		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x0600490C RID: 18700 RVA: 0x00017DBA File Offset: 0x00015FBA
		// (set) Token: 0x0600490D RID: 18701 RVA: 0x00017DC2 File Offset: 0x00015FC2
		public float CurrencyViewSoloScaleDuration { get; private set; }

		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x0600490E RID: 18702 RVA: 0x00017DCB File Offset: 0x00015FCB
		// (set) Token: 0x0600490F RID: 18703 RVA: 0x00017DD3 File Offset: 0x00015FD3
		public AnimationCurve CurrencyViewScaleCurve { get; private set; }

		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x06004910 RID: 18704 RVA: 0x00017DDC File Offset: 0x00015FDC
		// (set) Token: 0x06004911 RID: 18705 RVA: 0x00017DE4 File Offset: 0x00015FE4
		public float FullStepProgressBarFillDuration { get; private set; }

		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x06004912 RID: 18706 RVA: 0x00017DED File Offset: 0x00015FED
		// (set) Token: 0x06004913 RID: 18707 RVA: 0x00017DF5 File Offset: 0x00015FF5
		public AnimationCurve FullStepProgressBarFillCurve { get; private set; }

		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x06004914 RID: 18708 RVA: 0x00017DFE File Offset: 0x00015FFE
		// (set) Token: 0x06004915 RID: 18709 RVA: 0x00017E06 File Offset: 0x00016006
		public Vector3 WhiteOutlineCurrencyStartScale { get; private set; }

		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x06004916 RID: 18710 RVA: 0x00017E0F File Offset: 0x0001600F
		// (set) Token: 0x06004917 RID: 18711 RVA: 0x00017E17 File Offset: 0x00016017
		public float EventFinishedTextScaleInTime { get; private set; }

		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x06004918 RID: 18712 RVA: 0x00017E20 File Offset: 0x00016020
		// (set) Token: 0x06004919 RID: 18713 RVA: 0x00017E28 File Offset: 0x00016028
		public float EventFinishedTextScaleInDuration { get; private set; }

		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x0600491A RID: 18714 RVA: 0x00017E31 File Offset: 0x00016031
		// (set) Token: 0x0600491B RID: 18715 RVA: 0x00017E39 File Offset: 0x00016039
		public AnimationCurve EventFinishedTextScaleInCurve { get; private set; }

		// Token: 0x17000D6D RID: 3437
		// (get) Token: 0x0600491C RID: 18716 RVA: 0x00017E42 File Offset: 0x00016042
		// (set) Token: 0x0600491D RID: 18717 RVA: 0x00017E4A File Offset: 0x0001604A
		public AnimationCurve FirstShowPopupScrollCurve { get; private set; }

		// Token: 0x17000D6E RID: 3438
		// (get) Token: 0x0600491E RID: 18718 RVA: 0x00017E53 File Offset: 0x00016053
		// (set) Token: 0x0600491F RID: 18719 RVA: 0x00017E5B File Offset: 0x0001605B
		public float FirstShowPopupScrollTime { get; private set; }

		// Token: 0x17000D6F RID: 3439
		// (get) Token: 0x06004920 RID: 18720 RVA: 0x00017E64 File Offset: 0x00016064
		// (set) Token: 0x06004921 RID: 18721 RVA: 0x00017E6C File Offset: 0x0001606C
		public float FirstShowPopupScrollDuration { get; private set; }

		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x06004922 RID: 18722 RVA: 0x00017E75 File Offset: 0x00016075
		// (set) Token: 0x06004923 RID: 18723 RVA: 0x00017E7D File Offset: 0x0001607D
		public float FirstShowPopupInfoPopupTime { get; private set; }

		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x06004924 RID: 18724 RVA: 0x00017E86 File Offset: 0x00016086
		// (set) Token: 0x06004925 RID: 18725 RVA: 0x00017E8E File Offset: 0x0001608E
		public float FirstShowPopupEnableInputTime { get; private set; }

		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x06004926 RID: 18726 RVA: 0x00017E97 File Offset: 0x00016097
		// (set) Token: 0x06004927 RID: 18727 RVA: 0x00017E9F File Offset: 0x0001609F
		public Vector3 PopupShowFirstScale { get; private set; }

		// Token: 0x17000D73 RID: 3443
		// (get) Token: 0x06004928 RID: 18728 RVA: 0x00017EA8 File Offset: 0x000160A8
		// (set) Token: 0x06004929 RID: 18729 RVA: 0x00017EB0 File Offset: 0x000160B0
		public float PopupShowFirstScaleDuration { get; private set; }

		// Token: 0x17000D74 RID: 3444
		// (get) Token: 0x0600492A RID: 18730 RVA: 0x00017EB9 File Offset: 0x000160B9
		// (set) Token: 0x0600492B RID: 18731 RVA: 0x00017EC1 File Offset: 0x000160C1
		public AnimationCurve PopupShowFirstScaleCurve { get; private set; }

		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x0600492C RID: 18732 RVA: 0x00017ECA File Offset: 0x000160CA
		// (set) Token: 0x0600492D RID: 18733 RVA: 0x00017ED2 File Offset: 0x000160D2
		public float SoloRewardTextScaleTime { get; private set; }
	}
}
