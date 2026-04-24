using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x02000685 RID: 1669
	[CreateAssetMenu(fileName = "SkyJumpWithStageAnimationConfig", menuName = "Configs/SkyJumpWithStageAnimationConfig")]
	public class SkyJumpWithStageAnimationConfig : ScriptableObject
	{
		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06003265 RID: 12901 RVA: 0x00010982 File Offset: 0x0000EB82
		// (set) Token: 0x06003266 RID: 12902 RVA: 0x0001098A File Offset: 0x0000EB8A
		public int MostFrontUserSortOrder { get; private set; }

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06003267 RID: 12903 RVA: 0x00010993 File Offset: 0x0000EB93
		// (set) Token: 0x06003268 RID: 12904 RVA: 0x0001099B File Offset: 0x0000EB9B
		public int FallingUserSortOrderIncreaseAmount { get; private set; }

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06003269 RID: 12905 RVA: 0x000109A4 File Offset: 0x0000EBA4
		// (set) Token: 0x0600326A RID: 12906 RVA: 0x000109AC File Offset: 0x0000EBAC
		public List<Vector3> AnchorOffsets { get; private set; }

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x0600326B RID: 12907 RVA: 0x000109B5 File Offset: 0x0000EBB5
		// (set) Token: 0x0600326C RID: 12908 RVA: 0x000109BD File Offset: 0x0000EBBD
		public float JumpPower { get; private set; }

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x0600326D RID: 12909 RVA: 0x000109C6 File Offset: 0x0000EBC6
		// (set) Token: 0x0600326E RID: 12910 RVA: 0x000109CE File Offset: 0x0000EBCE
		public float JumpDuration { get; private set; }

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x0600326F RID: 12911 RVA: 0x000109D7 File Offset: 0x0000EBD7
		// (set) Token: 0x06003270 RID: 12912 RVA: 0x000109DF File Offset: 0x0000EBDF
		public int JumpCount { get; private set; }

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06003271 RID: 12913 RVA: 0x000109E8 File Offset: 0x0000EBE8
		// (set) Token: 0x06003272 RID: 12914 RVA: 0x000109F0 File Offset: 0x0000EBF0
		public float ShrinkScaleDuration { get; private set; }

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06003273 RID: 12915 RVA: 0x000109F9 File Offset: 0x0000EBF9
		// (set) Token: 0x06003274 RID: 12916 RVA: 0x00010A01 File Offset: 0x0000EC01
		public Vector3 ShrinkStartScale { get; private set; }

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06003275 RID: 12917 RVA: 0x00010A0A File Offset: 0x0000EC0A
		// (set) Token: 0x06003276 RID: 12918 RVA: 0x00010A12 File Offset: 0x0000EC12
		public AnimationCurve ShrinkScaleEase { get; private set; }

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06003277 RID: 12919 RVA: 0x00010A1B File Offset: 0x0000EC1B
		// (set) Token: 0x06003278 RID: 12920 RVA: 0x00010A23 File Offset: 0x0000EC23
		public float DelayAfterMyJump { get; private set; }

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06003279 RID: 12921 RVA: 0x00010A2C File Offset: 0x0000EC2C
		// (set) Token: 0x0600327A RID: 12922 RVA: 0x00010A34 File Offset: 0x0000EC34
		public float DelayAfterMyJumpFall { get; private set; }

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x0600327B RID: 12923 RVA: 0x00010A3D File Offset: 0x0000EC3D
		// (set) Token: 0x0600327C RID: 12924 RVA: 0x00010A45 File Offset: 0x0000EC45
		public float ConsecutiveDelay { get; private set; }

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x0600327D RID: 12925 RVA: 0x00010A4E File Offset: 0x0000EC4E
		// (set) Token: 0x0600327E RID: 12926 RVA: 0x00010A56 File Offset: 0x0000EC56
		public float ConsecutiveDelayForLosers { get; private set; }

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x0600327F RID: 12927 RVA: 0x00010A5F File Offset: 0x0000EC5F
		// (set) Token: 0x06003280 RID: 12928 RVA: 0x00010A67 File Offset: 0x0000EC67
		public float DelayForLoserAnimation { get; private set; }

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06003281 RID: 12929 RVA: 0x00010A70 File Offset: 0x0000EC70
		// (set) Token: 0x06003282 RID: 12930 RVA: 0x00010A78 File Offset: 0x0000EC78
		public float StartDelay { get; private set; }

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06003283 RID: 12931 RVA: 0x00010A81 File Offset: 0x0000EC81
		// (set) Token: 0x06003284 RID: 12932 RVA: 0x00010A89 File Offset: 0x0000EC89
		public float StepFallDelay { get; private set; }

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06003285 RID: 12933 RVA: 0x00010A92 File Offset: 0x0000EC92
		// (set) Token: 0x06003286 RID: 12934 RVA: 0x00010A9A File Offset: 0x0000EC9A
		public float UserCountTextAnimDelay { get; private set; }

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06003287 RID: 12935 RVA: 0x00010AA3 File Offset: 0x0000ECA3
		// (set) Token: 0x06003288 RID: 12936 RVA: 0x00010AAB File Offset: 0x0000ECAB
		public float FirstShowTooltipsConsecutiveDelay { get; private set; }

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06003289 RID: 12937 RVA: 0x00010AB4 File Offset: 0x0000ECB4
		// (set) Token: 0x0600328A RID: 12938 RVA: 0x00010ABC File Offset: 0x0000ECBC
		public float MidAirRotationDuration { get; private set; }

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x0600328B RID: 12939 RVA: 0x00010AC5 File Offset: 0x0000ECC5
		// (set) Token: 0x0600328C RID: 12940 RVA: 0x00010ACD File Offset: 0x0000ECCD
		public AnimationCurve MidAirRotationEase { get; private set; }

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x0600328D RID: 12941 RVA: 0x00010AD6 File Offset: 0x0000ECD6
		// (set) Token: 0x0600328E RID: 12942 RVA: 0x00010ADE File Offset: 0x0000ECDE
		public float RollSpinDuration { get; private set; }

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x0600328F RID: 12943 RVA: 0x00010AE7 File Offset: 0x0000ECE7
		// (set) Token: 0x06003290 RID: 12944 RVA: 0x00010AEF File Offset: 0x0000ECEF
		public AnimationCurve RollSpinCurve { get; private set; }

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06003291 RID: 12945 RVA: 0x00010AF8 File Offset: 0x0000ECF8
		// (set) Token: 0x06003292 RID: 12946 RVA: 0x00010B00 File Offset: 0x0000ED00
		public float FirstBounceDuration { get; private set; }

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06003293 RID: 12947 RVA: 0x00010B09 File Offset: 0x0000ED09
		// (set) Token: 0x06003294 RID: 12948 RVA: 0x00010B11 File Offset: 0x0000ED11
		public AnimationCurve FirstBounceRotationEase { get; private set; }

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06003295 RID: 12949 RVA: 0x00010B1A File Offset: 0x0000ED1A
		// (set) Token: 0x06003296 RID: 12950 RVA: 0x00010B22 File Offset: 0x0000ED22
		public float SecondBounceDuration { get; private set; }

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06003297 RID: 12951 RVA: 0x00010B2B File Offset: 0x0000ED2B
		// (set) Token: 0x06003298 RID: 12952 RVA: 0x00010B33 File Offset: 0x0000ED33
		public AnimationCurve SecondBounceRotationEase { get; private set; }

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06003299 RID: 12953 RVA: 0x00010B3C File Offset: 0x0000ED3C
		// (set) Token: 0x0600329A RID: 12954 RVA: 0x00010B44 File Offset: 0x0000ED44
		public float MidAirScaleDuration { get; private set; }

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x0600329B RID: 12955 RVA: 0x00010B4D File Offset: 0x0000ED4D
		// (set) Token: 0x0600329C RID: 12956 RVA: 0x00010B55 File Offset: 0x0000ED55
		public AnimationCurve XScaleCurve { get; private set; }

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x0600329D RID: 12957 RVA: 0x00010B5E File Offset: 0x0000ED5E
		// (set) Token: 0x0600329E RID: 12958 RVA: 0x00010B66 File Offset: 0x0000ED66
		public AnimationCurve YScaleCurve { get; private set; }

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x0600329F RID: 12959 RVA: 0x00010B6F File Offset: 0x0000ED6F
		// (set) Token: 0x060032A0 RID: 12960 RVA: 0x00010B77 File Offset: 0x0000ED77
		public float StepLoopedMoveSpeed { get; private set; }

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x060032A1 RID: 12961 RVA: 0x00010B80 File Offset: 0x0000ED80
		// (set) Token: 0x060032A2 RID: 12962 RVA: 0x00010B88 File Offset: 0x0000ED88
		public float StepMoveOffset { get; private set; }

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x060032A3 RID: 12963 RVA: 0x00010B91 File Offset: 0x0000ED91
		// (set) Token: 0x060032A4 RID: 12964 RVA: 0x00010B99 File Offset: 0x0000ED99
		public float StepApplyForceDuration { get; private set; }

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x060032A5 RID: 12965 RVA: 0x00010BA2 File Offset: 0x0000EDA2
		// (set) Token: 0x060032A6 RID: 12966 RVA: 0x00010BAA File Offset: 0x0000EDAA
		public float StepApplyForceAmountJump { get; private set; }

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x060032A7 RID: 12967 RVA: 0x00010BB3 File Offset: 0x0000EDB3
		// (set) Token: 0x060032A8 RID: 12968 RVA: 0x00010BBB File Offset: 0x0000EDBB
		public float StepApplyForceAmountSit { get; private set; }

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x060032A9 RID: 12969 RVA: 0x00010BC4 File Offset: 0x0000EDC4
		// (set) Token: 0x060032AA RID: 12970 RVA: 0x00010BCC File Offset: 0x0000EDCC
		public float StepDecreaseCumulativeForceAmount { get; private set; }

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x060032AB RID: 12971 RVA: 0x00010BD5 File Offset: 0x0000EDD5
		// (set) Token: 0x060032AC RID: 12972 RVA: 0x00010BDD File Offset: 0x0000EDDD
		public float StepForceCap { get; private set; }

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x060032AD RID: 12973 RVA: 0x00010BE6 File Offset: 0x0000EDE6
		// (set) Token: 0x060032AE RID: 12974 RVA: 0x00010BEE File Offset: 0x0000EDEE
		public float ForceRecoverySpeed { get; private set; }

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x060032AF RID: 12975 RVA: 0x00010BF7 File Offset: 0x0000EDF7
		// (set) Token: 0x060032B0 RID: 12976 RVA: 0x00010BFF File Offset: 0x0000EDFF
		public float StepFallDuration { get; private set; }

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x060032B1 RID: 12977 RVA: 0x00010C08 File Offset: 0x0000EE08
		// (set) Token: 0x060032B2 RID: 12978 RVA: 0x00010C10 File Offset: 0x0000EE10
		public AnimationCurve StepFallCurve { get; private set; }

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x060032B3 RID: 12979 RVA: 0x00010C19 File Offset: 0x0000EE19
		// (set) Token: 0x060032B4 RID: 12980 RVA: 0x00010C21 File Offset: 0x0000EE21
		public float StepFallHidePosition { get; private set; }

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x060032B5 RID: 12981 RVA: 0x00010C2A File Offset: 0x0000EE2A
		// (set) Token: 0x060032B6 RID: 12982 RVA: 0x00010C32 File Offset: 0x0000EE32
		public Vector2 StepFallRotationMinMax { get; private set; }

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x060032B7 RID: 12983 RVA: 0x00010C3B File Offset: 0x0000EE3B
		// (set) Token: 0x060032B8 RID: 12984 RVA: 0x00010C43 File Offset: 0x0000EE43
		public AnimationCurve StepFallRotationCurve { get; private set; }

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x060032B9 RID: 12985 RVA: 0x00010C4C File Offset: 0x0000EE4C
		// (set) Token: 0x060032BA RID: 12986 RVA: 0x00010C54 File Offset: 0x0000EE54
		public float StepFallRotationDuration { get; private set; }

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x060032BB RID: 12987 RVA: 0x00010C5D File Offset: 0x0000EE5D
		// (set) Token: 0x060032BC RID: 12988 RVA: 0x00010C65 File Offset: 0x0000EE65
		public float StepMaxPillowForce { get; private set; }

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x060032BD RID: 12989 RVA: 0x00010C6E File Offset: 0x0000EE6E
		// (set) Token: 0x060032BE RID: 12990 RVA: 0x00010C76 File Offset: 0x0000EE76
		public Vector3 StepPillowSquishedLocalPosition { get; private set; }

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x060032BF RID: 12991 RVA: 0x00010C7F File Offset: 0x0000EE7F
		// (set) Token: 0x060032C0 RID: 12992 RVA: 0x00010C87 File Offset: 0x0000EE87
		public Vector3 StepPillowSquishedScale { get; private set; }

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x060032C1 RID: 12993 RVA: 0x00010C90 File Offset: 0x0000EE90
		// (set) Token: 0x060032C2 RID: 12994 RVA: 0x00010C98 File Offset: 0x0000EE98
		public float StepPillowForceRecoverySpeed { get; private set; }

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x060032C3 RID: 12995 RVA: 0x00010CA1 File Offset: 0x0000EEA1
		// (set) Token: 0x060032C4 RID: 12996 RVA: 0x00010CA9 File Offset: 0x0000EEA9
		public float StepPillowApplyForceAmount { get; private set; }

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x060032C5 RID: 12997 RVA: 0x00010CB2 File Offset: 0x0000EEB2
		// (set) Token: 0x060032C6 RID: 12998 RVA: 0x00010CBA File Offset: 0x0000EEBA
		public float StepPositionSmoothTime { get; private set; }

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x060032C7 RID: 12999 RVA: 0x00010CC3 File Offset: 0x0000EEC3
		// (set) Token: 0x060032C8 RID: 13000 RVA: 0x00010CCB File Offset: 0x0000EECB
		public float StepScaleSmoothTime { get; private set; }

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x060032C9 RID: 13001 RVA: 0x00010CD4 File Offset: 0x0000EED4
		// (set) Token: 0x060032CA RID: 13002 RVA: 0x00010CDC File Offset: 0x0000EEDC
		public float RelocateDuration { get; private set; }

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x060032CB RID: 13003 RVA: 0x00010CE5 File Offset: 0x0000EEE5
		// (set) Token: 0x060032CC RID: 13004 RVA: 0x00010CED File Offset: 0x0000EEED
		public AnimationCurve RelocateCurve { get; private set; }

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x060032CD RID: 13005 RVA: 0x00010CF6 File Offset: 0x0000EEF6
		// (set) Token: 0x060032CE RID: 13006 RVA: 0x00010CFE File Offset: 0x0000EEFE
		public float JumpFallDuration { get; private set; }

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x060032CF RID: 13007 RVA: 0x00010D07 File Offset: 0x0000EF07
		// (set) Token: 0x060032D0 RID: 13008 RVA: 0x00010D0F File Offset: 0x0000EF0F
		public float MinJumpFallPower { get; private set; }

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x060032D1 RID: 13009 RVA: 0x00010D18 File Offset: 0x0000EF18
		// (set) Token: 0x060032D2 RID: 13010 RVA: 0x00010D20 File Offset: 0x0000EF20
		public float MaxJumpFallPower { get; private set; }

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x060032D3 RID: 13011 RVA: 0x00010D29 File Offset: 0x0000EF29
		// (set) Token: 0x060032D4 RID: 13012 RVA: 0x00010D31 File Offset: 0x0000EF31
		public float MinJumpYDifference { get; private set; }

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x060032D5 RID: 13013 RVA: 0x00010D3A File Offset: 0x0000EF3A
		// (set) Token: 0x060032D6 RID: 13014 RVA: 0x00010D42 File Offset: 0x0000EF42
		public float MaxJumpYDifference { get; private set; }

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x060032D7 RID: 13015 RVA: 0x00010D4B File Offset: 0x0000EF4B
		// (set) Token: 0x060032D8 RID: 13016 RVA: 0x00010D53 File Offset: 0x0000EF53
		public Vector2 RandomJumpFallOffsetX { get; private set; }

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x060032D9 RID: 13017 RVA: 0x00010D5C File Offset: 0x0000EF5C
		// (set) Token: 0x060032DA RID: 13018 RVA: 0x00010D64 File Offset: 0x0000EF64
		public float JumpFallYPositionOffset { get; private set; }

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x060032DB RID: 13019 RVA: 0x00010D6D File Offset: 0x0000EF6D
		// (set) Token: 0x060032DC RID: 13020 RVA: 0x00010D75 File Offset: 0x0000EF75
		public Vector2 JumpFallYPositionMinMaxOffset { get; private set; }

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x060032DD RID: 13021 RVA: 0x00010D7E File Offset: 0x0000EF7E
		// (set) Token: 0x060032DE RID: 13022 RVA: 0x00010D86 File Offset: 0x0000EF86
		public float FallScaleDuration { get; private set; }

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x060032DF RID: 13023 RVA: 0x00010D8F File Offset: 0x0000EF8F
		// (set) Token: 0x060032E0 RID: 13024 RVA: 0x00010D97 File Offset: 0x0000EF97
		public AnimationCurve FallScaleCurveX { get; private set; }

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x060032E1 RID: 13025 RVA: 0x00010DA0 File Offset: 0x0000EFA0
		// (set) Token: 0x060032E2 RID: 13026 RVA: 0x00010DA8 File Offset: 0x0000EFA8
		public AnimationCurve FallScaleCurveY { get; private set; }

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x060032E3 RID: 13027 RVA: 0x00010DB1 File Offset: 0x0000EFB1
		// (set) Token: 0x060032E4 RID: 13028 RVA: 0x00010DB9 File Offset: 0x0000EFB9
		public float UserFadeOutDuration { get; private set; }

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x060032E5 RID: 13029 RVA: 0x00010DC2 File Offset: 0x0000EFC2
		// (set) Token: 0x060032E6 RID: 13030 RVA: 0x00010DCA File Offset: 0x0000EFCA
		public AnimationCurve UserFadeOutCurve { get; private set; }

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x060032E7 RID: 13031 RVA: 0x00010DD3 File Offset: 0x0000EFD3
		// (set) Token: 0x060032E8 RID: 13032 RVA: 0x00010DDB File Offset: 0x0000EFDB
		public float UserFadeOutDelay { get; private set; }

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x060032E9 RID: 13033 RVA: 0x00010DE4 File Offset: 0x0000EFE4
		// (set) Token: 0x060032EA RID: 13034 RVA: 0x00010DEC File Offset: 0x0000EFEC
		public AnimationCurve SearchUserViewAnimationStartCurve { get; private set; }

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x060032EB RID: 13035 RVA: 0x00010DF5 File Offset: 0x0000EFF5
		// (set) Token: 0x060032EC RID: 13036 RVA: 0x00010DFD File Offset: 0x0000EFFD
		public float SearchUserViewAnimationStartDelay { get; private set; }

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x060032ED RID: 13037 RVA: 0x00010E06 File Offset: 0x0000F006
		// (set) Token: 0x060032EE RID: 13038 RVA: 0x00010E0E File Offset: 0x0000F00E
		public float SearchUserViewAnimationInitialScale { get; private set; }

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x060032EF RID: 13039 RVA: 0x00010E17 File Offset: 0x0000F017
		// (set) Token: 0x060032F0 RID: 13040 RVA: 0x00010E1F File Offset: 0x0000F01F
		public float SearchUserViewScaleAnimationDuration { get; private set; }

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x060032F1 RID: 13041 RVA: 0x00010E28 File Offset: 0x0000F028
		// (set) Token: 0x060032F2 RID: 13042 RVA: 0x00010E30 File Offset: 0x0000F030
		public Vector3 SearchUserViewAnimationInitialPositionOffset { get; private set; }

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x060032F3 RID: 13043 RVA: 0x00010E39 File Offset: 0x0000F039
		// (set) Token: 0x060032F4 RID: 13044 RVA: 0x00010E41 File Offset: 0x0000F041
		public AnimationCurve SearchUserViewAnimationScaleCurve { get; private set; }

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x060032F5 RID: 13045 RVA: 0x00010E4A File Offset: 0x0000F04A
		// (set) Token: 0x060032F6 RID: 13046 RVA: 0x00010E52 File Offset: 0x0000F052
		public float SearchUserViewPositionAnimationDuration { get; private set; }

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x060032F7 RID: 13047 RVA: 0x00010E5B File Offset: 0x0000F05B
		// (set) Token: 0x060032F8 RID: 13048 RVA: 0x00010E63 File Offset: 0x0000F063
		public AnimationCurve SearchUserViewAnimationPositionCurve { get; private set; }

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x060032F9 RID: 13049 RVA: 0x00010E6C File Offset: 0x0000F06C
		// (set) Token: 0x060032FA RID: 13050 RVA: 0x00010E74 File Offset: 0x0000F074
		public float SearchTextDuration { get; private set; }

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x060032FB RID: 13051 RVA: 0x00010E7D File Offset: 0x0000F07D
		// (set) Token: 0x060032FC RID: 13052 RVA: 0x00010E85 File Offset: 0x0000F085
		public float SearchTextScale { get; private set; }

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x060032FD RID: 13053 RVA: 0x00010E8E File Offset: 0x0000F08E
		// (set) Token: 0x060032FE RID: 13054 RVA: 0x00010E96 File Offset: 0x0000F096
		public AnimationCurve SearchTextAnimationCurve { get; private set; }

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x060032FF RID: 13055 RVA: 0x00010E9F File Offset: 0x0000F09F
		// (set) Token: 0x06003300 RID: 13056 RVA: 0x00010EA7 File Offset: 0x0000F0A7
		public Vector3 UserCountScaleInTarget { get; private set; }

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06003301 RID: 13057 RVA: 0x00010EB0 File Offset: 0x0000F0B0
		// (set) Token: 0x06003302 RID: 13058 RVA: 0x00010EB8 File Offset: 0x0000F0B8
		public float UserCountScaleInDuration { get; private set; }

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06003303 RID: 13059 RVA: 0x00010EC1 File Offset: 0x0000F0C1
		// (set) Token: 0x06003304 RID: 13060 RVA: 0x00010EC9 File Offset: 0x0000F0C9
		public AnimationCurve UserCountScaleInCurve { get; private set; }

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06003305 RID: 13061 RVA: 0x00010ED2 File Offset: 0x0000F0D2
		// (set) Token: 0x06003306 RID: 13062 RVA: 0x00010EDA File Offset: 0x0000F0DA
		public float UserCountScaleOutDuration { get; private set; }

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x06003307 RID: 13063 RVA: 0x00010EE3 File Offset: 0x0000F0E3
		// (set) Token: 0x06003308 RID: 13064 RVA: 0x00010EEB File Offset: 0x0000F0EB
		public AnimationCurve UserCountScaleOutCurve { get; private set; }

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x06003309 RID: 13065 RVA: 0x00010EF4 File Offset: 0x0000F0F4
		// (set) Token: 0x0600330A RID: 13066 RVA: 0x00010EFC File Offset: 0x0000F0FC
		public AnimationCurve UserCountTextChangeCurve { get; private set; }

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x0600330B RID: 13067 RVA: 0x00010F05 File Offset: 0x0000F105
		// (set) Token: 0x0600330C RID: 13068 RVA: 0x00010F0D File Offset: 0x0000F10D
		public float UserCountTextChangeDuration { get; private set; }

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x0600330D RID: 13069 RVA: 0x00010F16 File Offset: 0x0000F116
		// (set) Token: 0x0600330E RID: 13070 RVA: 0x00010F1E File Offset: 0x0000F11E
		public float UserCountTextHitParticleTime { get; private set; }

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x0600330F RID: 13071 RVA: 0x00010F27 File Offset: 0x0000F127
		// (set) Token: 0x06003310 RID: 13072 RVA: 0x00010F2F File Offset: 0x0000F12F
		public float StepCountTextHitParticleTime { get; private set; }

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06003311 RID: 13073 RVA: 0x00010F38 File Offset: 0x0000F138
		// (set) Token: 0x06003312 RID: 13074 RVA: 0x00010F40 File Offset: 0x0000F140
		public Vector3 UserStartScale { get; private set; }

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x06003313 RID: 13075 RVA: 0x00010F49 File Offset: 0x0000F149
		// (set) Token: 0x06003314 RID: 13076 RVA: 0x00010F51 File Offset: 0x0000F151
		public float JumpXPosCutIntervalLength { get; private set; }

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x06003315 RID: 13077 RVA: 0x00010F5A File Offset: 0x0000F15A
		// (set) Token: 0x06003316 RID: 13078 RVA: 0x00010F62 File Offset: 0x0000F162
		public List<UserJumpValues> UserJumpValues { get; private set; }

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06003317 RID: 13079 RVA: 0x00010F6B File Offset: 0x0000F16B
		// (set) Token: 0x06003318 RID: 13080 RVA: 0x00010F73 File Offset: 0x0000F173
		public float JumpSfxDelay { get; private set; }

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x06003319 RID: 13081 RVA: 0x00010F7C File Offset: 0x0000F17C
		// (set) Token: 0x0600331A RID: 13082 RVA: 0x00010F84 File Offset: 0x0000F184
		public float FallSfxDelay { get; private set; }
	}
}
