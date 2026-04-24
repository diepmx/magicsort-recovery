using System;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008CA RID: 2250
	[CreateAssetMenu(fileName = "MagicStreakGaeKeyAnimationConfig", menuName = "Configs/MagicStreakGaeKeyAnimationConfig")]
	public class MagicStreakGaeKeyAnimationConfig : ScriptableObject
	{
		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x060049C5 RID: 18885 RVA: 0x0001821F File Offset: 0x0001641F
		// (set) Token: 0x060049C6 RID: 18886 RVA: 0x00018227 File Offset: 0x00016427
		public float KeyScaleDuration { get; private set; }

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x060049C7 RID: 18887 RVA: 0x00018230 File Offset: 0x00016430
		// (set) Token: 0x060049C8 RID: 18888 RVA: 0x00018238 File Offset: 0x00016438
		public AnimationCurve KeyScaleCurve { get; private set; }

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x060049C9 RID: 18889 RVA: 0x00018241 File Offset: 0x00016441
		// (set) Token: 0x060049CA RID: 18890 RVA: 0x00018249 File Offset: 0x00016449
		public Vector3 KeyScaleTarget { get; private set; }

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x060049CB RID: 18891 RVA: 0x00018252 File Offset: 0x00016452
		// (set) Token: 0x060049CC RID: 18892 RVA: 0x0001825A File Offset: 0x0001645A
		public float KeyScaleParticleTime { get; private set; }

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x060049CD RID: 18893 RVA: 0x00018263 File Offset: 0x00016463
		// (set) Token: 0x060049CE RID: 18894 RVA: 0x0001826B File Offset: 0x0001646B
		public float TagScaleTime { get; private set; }

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x060049CF RID: 18895 RVA: 0x00018274 File Offset: 0x00016474
		// (set) Token: 0x060049D0 RID: 18896 RVA: 0x0001827C File Offset: 0x0001647C
		public float TagRevealDuration { get; private set; }

		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x060049D1 RID: 18897 RVA: 0x00018285 File Offset: 0x00016485
		// (set) Token: 0x060049D2 RID: 18898 RVA: 0x0001828D File Offset: 0x0001648D
		public Vector3 TagRevealUpScale { get; private set; }

		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x060049D3 RID: 18899 RVA: 0x00018296 File Offset: 0x00016496
		// (set) Token: 0x060049D4 RID: 18900 RVA: 0x0001829E File Offset: 0x0001649E
		public AnimationCurve TagRevealScaleCurve { get; private set; }

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x060049D5 RID: 18901 RVA: 0x000182A7 File Offset: 0x000164A7
		// (set) Token: 0x060049D6 RID: 18902 RVA: 0x000182AF File Offset: 0x000164AF
		public float TagJumpDuration { get; private set; }

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x060049D7 RID: 18903 RVA: 0x000182B8 File Offset: 0x000164B8
		// (set) Token: 0x060049D8 RID: 18904 RVA: 0x000182C0 File Offset: 0x000164C0
		public float TagJumpPower { get; private set; }

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x060049D9 RID: 18905 RVA: 0x000182C9 File Offset: 0x000164C9
		// (set) Token: 0x060049DA RID: 18906 RVA: 0x000182D1 File Offset: 0x000164D1
		public float TagJumpScaleDuration { get; private set; }

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x060049DB RID: 18907 RVA: 0x000182DA File Offset: 0x000164DA
		// (set) Token: 0x060049DC RID: 18908 RVA: 0x000182E2 File Offset: 0x000164E2
		public Vector3 TagJumpUpScale { get; private set; }

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x060049DD RID: 18909 RVA: 0x000182EB File Offset: 0x000164EB
		// (set) Token: 0x060049DE RID: 18910 RVA: 0x000182F3 File Offset: 0x000164F3
		public AnimationCurve TagJumpScaleCurve { get; private set; }

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x060049DF RID: 18911 RVA: 0x000182FC File Offset: 0x000164FC
		// (set) Token: 0x060049E0 RID: 18912 RVA: 0x00018304 File Offset: 0x00016504
		public Vector3 JumpOffset { get; private set; }

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x060049E1 RID: 18913 RVA: 0x0001830D File Offset: 0x0001650D
		// (set) Token: 0x060049E2 RID: 18914 RVA: 0x00018315 File Offset: 0x00016515
		public float KeyMoveToBarDuration { get; private set; }

		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x060049E3 RID: 18915 RVA: 0x0001831E File Offset: 0x0001651E
		// (set) Token: 0x060049E4 RID: 18916 RVA: 0x00018326 File Offset: 0x00016526
		public float BackgroundFadeTarget { get; private set; }

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x060049E5 RID: 18917 RVA: 0x0001832F File Offset: 0x0001652F
		// (set) Token: 0x060049E6 RID: 18918 RVA: 0x00018337 File Offset: 0x00016537
		public float BackgroundFadeDuration { get; private set; }

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x060049E7 RID: 18919 RVA: 0x00018340 File Offset: 0x00016540
		// (set) Token: 0x060049E8 RID: 18920 RVA: 0x00018348 File Offset: 0x00016548
		public Vector3 AOffset { get; private set; }

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x060049E9 RID: 18921 RVA: 0x00018351 File Offset: 0x00016551
		// (set) Token: 0x060049EA RID: 18922 RVA: 0x00018359 File Offset: 0x00016559
		public Vector3 BOffset { get; private set; }

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x060049EB RID: 18923 RVA: 0x00018362 File Offset: 0x00016562
		// (set) Token: 0x060049EC RID: 18924 RVA: 0x0001836A File Offset: 0x0001656A
		public AnimationCurve KeyMoveCurve { get; private set; }

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x060049ED RID: 18925 RVA: 0x00018373 File Offset: 0x00016573
		// (set) Token: 0x060049EE RID: 18926 RVA: 0x0001837B File Offset: 0x0001657B
		public float KeyScaleDownDuration { get; private set; }

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x060049EF RID: 18927 RVA: 0x00018384 File Offset: 0x00016584
		// (set) Token: 0x060049F0 RID: 18928 RVA: 0x0001838C File Offset: 0x0001658C
		public AnimationCurve KeyScaleDownCurve { get; private set; }

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x060049F1 RID: 18929 RVA: 0x00018395 File Offset: 0x00016595
		// (set) Token: 0x060049F2 RID: 18930 RVA: 0x0001839D File Offset: 0x0001659D
		public Vector3 KeyScaleDownTarget { get; private set; }

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x060049F3 RID: 18931 RVA: 0x000183A6 File Offset: 0x000165A6
		// (set) Token: 0x060049F4 RID: 18932 RVA: 0x000183AE File Offset: 0x000165AE
		public Sprite HardLevelTag { get; private set; }

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x060049F5 RID: 18933 RVA: 0x000183B7 File Offset: 0x000165B7
		// (set) Token: 0x060049F6 RID: 18934 RVA: 0x000183BF File Offset: 0x000165BF
		public Sprite SuperHardLevelTag { get; private set; }

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x060049F7 RID: 18935 RVA: 0x000183C8 File Offset: 0x000165C8
		// (set) Token: 0x060049F8 RID: 18936 RVA: 0x000183D0 File Offset: 0x000165D0
		public float KeyMoveDelayAfterMultiplierHit { get; private set; }

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x060049F9 RID: 18937 RVA: 0x000183D9 File Offset: 0x000165D9
		// (set) Token: 0x060049FA RID: 18938 RVA: 0x000183E1 File Offset: 0x000165E1
		public float DelayAfterFirstTagJump { get; private set; }

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x060049FB RID: 18939 RVA: 0x000183EA File Offset: 0x000165EA
		// (set) Token: 0x060049FC RID: 18940 RVA: 0x000183F2 File Offset: 0x000165F2
		public float EarlyTimeForSecondTag { get; private set; }

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x060049FD RID: 18941 RVA: 0x000183FB File Offset: 0x000165FB
		// (set) Token: 0x060049FE RID: 18942 RVA: 0x00018403 File Offset: 0x00016603
		public float SfxDelay { get; private set; }
	}
}
