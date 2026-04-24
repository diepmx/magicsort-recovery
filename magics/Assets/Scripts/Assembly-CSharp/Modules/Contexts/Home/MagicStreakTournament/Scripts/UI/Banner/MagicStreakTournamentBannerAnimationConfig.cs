using System;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.Banner
{
	// Token: 0x020008B4 RID: 2228
	[CreateAssetMenu(fileName = "MagicStreakTournamentBannerAnimationConfig", menuName = "Configs/MagicStreakTournamentBannerAnimationConfig", order = 1)]
	public class MagicStreakTournamentBannerAnimationConfig : ScriptableObject
	{
		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x0600484C RID: 18508 RVA: 0x000178FA File Offset: 0x00015AFA
		// (set) Token: 0x0600484D RID: 18509 RVA: 0x00017902 File Offset: 0x00015B02
		public float HatJumpHeightOffset { get; private set; }

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x0600484E RID: 18510 RVA: 0x0001790B File Offset: 0x00015B0B
		// (set) Token: 0x0600484F RID: 18511 RVA: 0x00017913 File Offset: 0x00015B13
		public Vector3 MultiplierTextPunchScale { get; private set; }

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06004850 RID: 18512 RVA: 0x0001791C File Offset: 0x00015B1C
		// (set) Token: 0x06004851 RID: 18513 RVA: 0x00017924 File Offset: 0x00015B24
		public float MultiplierTextPunchDuration { get; private set; }

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06004852 RID: 18514 RVA: 0x0001792D File Offset: 0x00015B2D
		// (set) Token: 0x06004853 RID: 18515 RVA: 0x00017935 File Offset: 0x00015B35
		public int MultiplierTextPunchVibrato { get; private set; }

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06004854 RID: 18516 RVA: 0x0001793E File Offset: 0x00015B3E
		// (set) Token: 0x06004855 RID: 18517 RVA: 0x00017946 File Offset: 0x00015B46
		public AnimationCurve MultiplierTextPunchCurve { get; private set; }

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x06004856 RID: 18518 RVA: 0x0001794F File Offset: 0x00015B4F
		// (set) Token: 0x06004857 RID: 18519 RVA: 0x00017957 File Offset: 0x00015B57
		public Color PunchWinColor { get; private set; }

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x06004858 RID: 18520 RVA: 0x00017960 File Offset: 0x00015B60
		// (set) Token: 0x06004859 RID: 18521 RVA: 0x00017968 File Offset: 0x00015B68
		public Color PunchLoseColor { get; private set; }

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x0600485A RID: 18522 RVA: 0x00017971 File Offset: 0x00015B71
		// (set) Token: 0x0600485B RID: 18523 RVA: 0x00017979 File Offset: 0x00015B79
		public Color DefaultTargetMultiplierColor { get; private set; }

		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x0600485C RID: 18524 RVA: 0x00017982 File Offset: 0x00015B82
		// (set) Token: 0x0600485D RID: 18525 RVA: 0x0001798A File Offset: 0x00015B8A
		public float PunchColorDuration { get; private set; }

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x0600485E RID: 18526 RVA: 0x00017993 File Offset: 0x00015B93
		// (set) Token: 0x0600485F RID: 18527 RVA: 0x0001799B File Offset: 0x00015B9B
		public Sprite LoseSeparatorSprite { get; private set; }

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x06004860 RID: 18528 RVA: 0x000179A4 File Offset: 0x00015BA4
		// (set) Token: 0x06004861 RID: 18529 RVA: 0x000179AC File Offset: 0x00015BAC
		public Sprite DefaultSeparatorSprite { get; private set; }

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x06004862 RID: 18530 RVA: 0x000179B5 File Offset: 0x00015BB5
		// (set) Token: 0x06004863 RID: 18531 RVA: 0x000179BD File Offset: 0x00015BBD
		public float RedProgressBarFlashTime { get; private set; }

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x06004864 RID: 18532 RVA: 0x000179C6 File Offset: 0x00015BC6
		// (set) Token: 0x06004865 RID: 18533 RVA: 0x000179CE File Offset: 0x00015BCE
		public float RedProgressBarFlashCloseTime { get; private set; }

		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x06004866 RID: 18534 RVA: 0x000179D7 File Offset: 0x00015BD7
		// (set) Token: 0x06004867 RID: 18535 RVA: 0x000179DF File Offset: 0x00015BDF
		public float RedProgressBarFlashFinalTime { get; private set; }

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x06004868 RID: 18536 RVA: 0x000179E8 File Offset: 0x00015BE8
		// (set) Token: 0x06004869 RID: 18537 RVA: 0x000179F0 File Offset: 0x00015BF0
		public AnimationCurve RedProgressBarMoveCurve { get; private set; }

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x0600486A RID: 18538 RVA: 0x000179F9 File Offset: 0x00015BF9
		// (set) Token: 0x0600486B RID: 18539 RVA: 0x00017A01 File Offset: 0x00015C01
		public float AdditionalFollowDuration { get; private set; }

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x0600486C RID: 18540 RVA: 0x00017A0A File Offset: 0x00015C0A
		// (set) Token: 0x0600486D RID: 18541 RVA: 0x00017A12 File Offset: 0x00015C12
		public Color InsideRedBarTexColor { get; private set; }

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x0600486E RID: 18542 RVA: 0x00017A1B File Offset: 0x00015C1B
		// (set) Token: 0x0600486F RID: 18543 RVA: 0x00017A23 File Offset: 0x00015C23
		public Color OutsideRedBarTexColor { get; private set; }

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x06004870 RID: 18544 RVA: 0x00017A2C File Offset: 0x00015C2C
		// (set) Token: 0x06004871 RID: 18545 RVA: 0x00017A34 File Offset: 0x00015C34
		public float RestartLoopStartDelay { get; private set; }

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x06004872 RID: 18546 RVA: 0x00017A3D File Offset: 0x00015C3D
		// (set) Token: 0x06004873 RID: 18547 RVA: 0x00017A45 File Offset: 0x00015C45
		public float RestartLoopFinishDelay { get; private set; }

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06004874 RID: 18548 RVA: 0x00017A4E File Offset: 0x00015C4E
		// (set) Token: 0x06004875 RID: 18549 RVA: 0x00017A56 File Offset: 0x00015C56
		public float DelayAfterContainerEnd { get; private set; }

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06004876 RID: 18550 RVA: 0x00017A5F File Offset: 0x00015C5F
		// (set) Token: 0x06004877 RID: 18551 RVA: 0x00017A67 File Offset: 0x00015C67
		public float ShowContainerDuration { get; private set; }

		// Token: 0x04002970 RID: 10608
		[SerializeField]
		public AnimationCurve hatAnimationCurve;

		// Token: 0x04002971 RID: 10609
		[SerializeField]
		public float hatMoveDuration;

		// Token: 0x04002972 RID: 10610
		[SerializeField]
		public float hatGoBackDuration;

		// Token: 0x04002973 RID: 10611
		[SerializeField]
		public float progressBarTickDelay;

		// Token: 0x04002974 RID: 10612
		[SerializeField]
		public float progressBarTickGoBackDelay;

		// Token: 0x04002975 RID: 10613
		[SerializeField]
		public float progressBarMoveDuration;

		// Token: 0x04002976 RID: 10614
		[SerializeField]
		public float progressBarMoveLoseDelay;

		// Token: 0x04002977 RID: 10615
		[SerializeField]
		public float progressBarMoveWinDelay;

		// Token: 0x04002978 RID: 10616
		[SerializeField]
		public float progressBarMoveHideWinDelay;

		// Token: 0x04002979 RID: 10617
		[SerializeField]
		public float progressBarMoveHideLoseDelay;

		// Token: 0x0400297A RID: 10618
		[SerializeField]
		public float hatAnimationStartDelay;

		// Token: 0x0400297B RID: 10619
		[SerializeField]
		public float bannerHatJumpPrepareDuration;

		// Token: 0x0400297C RID: 10620
		[SerializeField]
		public Vector3 bannerHatJumpPrepareScale;

		// Token: 0x0400297D RID: 10621
		[SerializeField]
		public float bannerHatJumpDuration;

		// Token: 0x0400297E RID: 10622
		[SerializeField]
		public Vector3 bannerHatJumpScale;

		// Token: 0x0400297F RID: 10623
		[SerializeField]
		public float bannerHatLandingDuration;

		// Token: 0x04002980 RID: 10624
		[SerializeField]
		public Vector3 bannerHatLandingScale;

		// Token: 0x04002981 RID: 10625
		[SerializeField]
		public float bannerHatLandingToIdleDuration;

		// Token: 0x04002982 RID: 10626
		[SerializeField]
		public float bannerHatLandingNegativeDelayDuration;

		// Token: 0x04002983 RID: 10627
		[SerializeField]
		public float tickGoBackDuration;

		// Token: 0x04002984 RID: 10628
		[SerializeField]
		public float tickGoBackDelayDuration;

		// Token: 0x04002985 RID: 10629
		[SerializeField]
		public AnimationCurve progressBarMoveAnimationCurve;

		// Token: 0x04002986 RID: 10630
		[SerializeField]
		public float collectableMoveDuration;

		// Token: 0x04002987 RID: 10631
		[SerializeField]
		public AnimationCurve collectableMoveAnimationCurve;

		// Token: 0x04002988 RID: 10632
		[SerializeField]
		public float collectableInterval;

		// Token: 0x04002989 RID: 10633
		[SerializeField]
		public Vector3 lobbyIconScaleAmount;

		// Token: 0x0400298A RID: 10634
		[SerializeField]
		public float lobbyIconScaleUpDuration;

		// Token: 0x0400298B RID: 10635
		[SerializeField]
		public float lobbyIconScaleDownDuration;

		// Token: 0x0400298C RID: 10636
		[SerializeField]
		public float collectableIdleDuration;

		// Token: 0x0400298D RID: 10637
		[SerializeField]
		public Vector3 collectablePrepareJumpScale;

		// Token: 0x0400298E RID: 10638
		[SerializeField]
		public float collectablePrepareJumpDuration;

		// Token: 0x0400298F RID: 10639
		[SerializeField]
		public Vector3 collectableJumpScale;

		// Token: 0x04002990 RID: 10640
		[SerializeField]
		public float collectableJumpDuration;

		// Token: 0x04002991 RID: 10641
		[SerializeField]
		public float collectableFadeInDuration;

		// Token: 0x04002992 RID: 10642
		[SerializeField]
		public float progressBarRedFlashDuration;

		// Token: 0x04002993 RID: 10643
		[SerializeField]
		public float _2xStreakHatMoveAdditionalDuration;

		// Token: 0x04002994 RID: 10644
		[SerializeField]
		public float _3xStreakHatMoveAdditionalDuration;

		// Token: 0x04002995 RID: 10645
		[SerializeField]
		public float _4xStreakHatMoveAdditionalDuration;

		// Token: 0x04002996 RID: 10646
		[SerializeField]
		public float _5xStreakHatMoveAdditionalDuration;

		// Token: 0x04002997 RID: 10647
		[SerializeField]
		public float _2xtickGoBackDelayDuration;

		// Token: 0x04002998 RID: 10648
		[SerializeField]
		public float _3xtickGoBackDelayDuration;

		// Token: 0x04002999 RID: 10649
		[SerializeField]
		public float _4xtickGoBackDelayDuration;

		// Token: 0x0400299A RID: 10650
		[SerializeField]
		public float _5xtickGoBackDelayDuration;
	}
}
