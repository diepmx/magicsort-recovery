using System;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakTournament.Scripts.UI.LobbyButton
{
	// Token: 0x020008A4 RID: 2212
	[CreateAssetMenu(fileName = "MagicStreakTournamentLobbyButtonAnimationConfig", menuName = "Configs/MagicStreakTournamentLobbyButtonAnimationConfig", order = 1)]
	public class MagicStreakTournamentLobbyButtonAnimationConfig : ScriptableObject
	{
		// Token: 0x17000CFF RID: 3327
		// (get) Token: 0x0600477C RID: 18300 RVA: 0x000174E5 File Offset: 0x000156E5
		// (set) Token: 0x0600477D RID: 18301 RVA: 0x000174ED File Offset: 0x000156ED
		public float MaxBackBarLength { get; private set; }

		// Token: 0x17000D00 RID: 3328
		// (get) Token: 0x0600477E RID: 18302 RVA: 0x000174F6 File Offset: 0x000156F6
		// (set) Token: 0x0600477F RID: 18303 RVA: 0x000174FE File Offset: 0x000156FE
		public float MaxFrontBarLength { get; private set; }

		// Token: 0x17000D01 RID: 3329
		// (get) Token: 0x06004780 RID: 18304 RVA: 0x00017507 File Offset: 0x00015707
		// (set) Token: 0x06004781 RID: 18305 RVA: 0x0001750F File Offset: 0x0001570F
		public float BackBarOpeningDuration { get; private set; }

		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x06004782 RID: 18306 RVA: 0x00017518 File Offset: 0x00015718
		// (set) Token: 0x06004783 RID: 18307 RVA: 0x00017520 File Offset: 0x00015720
		public AnimationCurve BackBarOpeningCurve { get; private set; }

		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x06004784 RID: 18308 RVA: 0x00017529 File Offset: 0x00015729
		// (set) Token: 0x06004785 RID: 18309 RVA: 0x00017531 File Offset: 0x00015731
		public float FrontBarFillDuration { get; private set; }

		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x06004786 RID: 18310 RVA: 0x0001753A File Offset: 0x0001573A
		// (set) Token: 0x06004787 RID: 18311 RVA: 0x00017542 File Offset: 0x00015742
		public AnimationCurve FrontBarFillCurve { get; private set; }

		// Token: 0x17000D05 RID: 3333
		// (get) Token: 0x06004788 RID: 18312 RVA: 0x0001754B File Offset: 0x0001574B
		// (set) Token: 0x06004789 RID: 18313 RVA: 0x00017553 File Offset: 0x00015753
		public AnimationCurve FillCompleteCurrencyScaleCurve { get; private set; }

		// Token: 0x17000D06 RID: 3334
		// (get) Token: 0x0600478A RID: 18314 RVA: 0x0001755C File Offset: 0x0001575C
		// (set) Token: 0x0600478B RID: 18315 RVA: 0x00017564 File Offset: 0x00015764
		public float FillCompleteCurrencyScaleDuration { get; private set; }

		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x0600478C RID: 18316 RVA: 0x0001756D File Offset: 0x0001576D
		// (set) Token: 0x0600478D RID: 18317 RVA: 0x00017575 File Offset: 0x00015775
		public float ScaleInCurrencyDuration { get; private set; }

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x0600478E RID: 18318 RVA: 0x0001757E File Offset: 0x0001577E
		// (set) Token: 0x0600478F RID: 18319 RVA: 0x00017586 File Offset: 0x00015786
		public AnimationCurve ScaleInCurrencyCurve { get; private set; }

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x06004790 RID: 18320 RVA: 0x0001758F File Offset: 0x0001578F
		// (set) Token: 0x06004791 RID: 18321 RVA: 0x00017597 File Offset: 0x00015797
		public float ScaleOutCurrencyDuration { get; private set; }

		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x06004792 RID: 18322 RVA: 0x000175A0 File Offset: 0x000157A0
		// (set) Token: 0x06004793 RID: 18323 RVA: 0x000175A8 File Offset: 0x000157A8
		public AnimationCurve ScaleOutCurrencyCurve { get; private set; }

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x06004794 RID: 18324 RVA: 0x000175B1 File Offset: 0x000157B1
		// (set) Token: 0x06004795 RID: 18325 RVA: 0x000175B9 File Offset: 0x000157B9
		public Vector3 NewCurrencyViewEndScale { get; private set; }

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x06004796 RID: 18326 RVA: 0x000175C2 File Offset: 0x000157C2
		// (set) Token: 0x06004797 RID: 18327 RVA: 0x000175CA File Offset: 0x000157CA
		public int CurrencyViewSortOrder { get; private set; }

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x06004798 RID: 18328 RVA: 0x000175D3 File Offset: 0x000157D3
		// (set) Token: 0x06004799 RID: 18329 RVA: 0x000175DB File Offset: 0x000157DB
		public AnimationCurve BackBarCloseCurve { get; private set; }

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x0600479A RID: 18330 RVA: 0x000175E4 File Offset: 0x000157E4
		// (set) Token: 0x0600479B RID: 18331 RVA: 0x000175EC File Offset: 0x000157EC
		public AnimationCurve FrontBarCloseCurve { get; private set; }

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x0600479C RID: 18332 RVA: 0x000175F5 File Offset: 0x000157F5
		// (set) Token: 0x0600479D RID: 18333 RVA: 0x000175FD File Offset: 0x000157FD
		public float BackBarCloseDuration { get; private set; }

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x0600479E RID: 18334 RVA: 0x00017606 File Offset: 0x00015806
		// (set) Token: 0x0600479F RID: 18335 RVA: 0x0001760E File Offset: 0x0001580E
		public float FrontBarCloseDuration { get; private set; }

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x060047A0 RID: 18336 RVA: 0x00017617 File Offset: 0x00015817
		// (set) Token: 0x060047A1 RID: 18337 RVA: 0x0001761F File Offset: 0x0001581F
		public AnimationCurve CurrencyViewMoveInCurve { get; private set; }

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x060047A2 RID: 18338 RVA: 0x00017628 File Offset: 0x00015828
		// (set) Token: 0x060047A3 RID: 18339 RVA: 0x00017630 File Offset: 0x00015830
		public AnimationCurve CurrencyViewMoveOutCurve { get; private set; }

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x060047A4 RID: 18340 RVA: 0x00017639 File Offset: 0x00015839
		// (set) Token: 0x060047A5 RID: 18341 RVA: 0x00017641 File Offset: 0x00015841
		public float CurrencyViewMoveOutDuration { get; private set; }

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x060047A6 RID: 18342 RVA: 0x0001764A File Offset: 0x0001584A
		// (set) Token: 0x060047A7 RID: 18343 RVA: 0x00017652 File Offset: 0x00015852
		public float CurrencyViewMoveInDuration { get; private set; }

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x060047A8 RID: 18344 RVA: 0x0001765B File Offset: 0x0001585B
		// (set) Token: 0x060047A9 RID: 18345 RVA: 0x00017663 File Offset: 0x00015863
		public float HalfPercentageForLastCurrency { get; private set; }

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x060047AA RID: 18346 RVA: 0x0001766C File Offset: 0x0001586C
		// (set) Token: 0x060047AB RID: 18347 RVA: 0x00017674 File Offset: 0x00015874
		public float LastRewardWaitDurationBeforeClose { get; private set; }

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x060047AC RID: 18348 RVA: 0x0001767D File Offset: 0x0001587D
		// (set) Token: 0x060047AD RID: 18349 RVA: 0x00017685 File Offset: 0x00015885
		public float ParticleDelay { get; private set; }

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x060047AE RID: 18350 RVA: 0x0001768E File Offset: 0x0001588E
		// (set) Token: 0x060047AF RID: 18351 RVA: 0x00017696 File Offset: 0x00015896
		public float FrontBarFillLeftOverDuration { get; private set; }

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x060047B0 RID: 18352 RVA: 0x0001769F File Offset: 0x0001589F
		// (set) Token: 0x060047B1 RID: 18353 RVA: 0x000176A7 File Offset: 0x000158A7
		public AnimationCurve FrontBarFillLeftOverCurve { get; private set; }
	}
}
