using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Snitch.Scripts
{
	// Token: 0x0200033B RID: 827
	[CreateAssetMenu(fileName = "SnitchAnimationConfig", menuName = "Configs/SnitchAnimationConfig")]
	public class SnitchAnimationConfig : ScriptableObject
	{
		// Token: 0x06000FCF RID: 4047 RVA: 0x00005AC4 File Offset: 0x00003CC4
		public bool TryGetRedSnitchPerformInterval(ItemType itemType, out float interval)
		{
			interval = 0f;
			return false;
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000FD0 RID: 4048 RVA: 0x00005ACE File Offset: 0x00003CCE
		// (set) Token: 0x06000FD1 RID: 4049 RVA: 0x00005AD6 File Offset: 0x00003CD6
		public List<AnimationCurve> RiseXCurves { get; private set; }

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000FD2 RID: 4050 RVA: 0x00005ADF File Offset: 0x00003CDF
		// (set) Token: 0x06000FD3 RID: 4051 RVA: 0x00005AE7 File Offset: 0x00003CE7
		public List<AnimationCurve> RiseYCurves { get; private set; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000FD4 RID: 4052 RVA: 0x00005AF0 File Offset: 0x00003CF0
		// (set) Token: 0x06000FD5 RID: 4053 RVA: 0x00005AF8 File Offset: 0x00003CF8
		public List<float> RiseDurations { get; private set; }

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000FD6 RID: 4054 RVA: 0x00005B01 File Offset: 0x00003D01
		// (set) Token: 0x06000FD7 RID: 4055 RVA: 0x00005B09 File Offset: 0x00003D09
		public List<Vector2> SnitchRiseWorldTargetPositions { get; private set; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000FD8 RID: 4056 RVA: 0x00005B12 File Offset: 0x00003D12
		// (set) Token: 0x06000FD9 RID: 4057 RVA: 0x00005B1A File Offset: 0x00003D1A
		public float YellowRiseScaleTarget { get; private set; }

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000FDA RID: 4058 RVA: 0x00005B23 File Offset: 0x00003D23
		// (set) Token: 0x06000FDB RID: 4059 RVA: 0x00005B2B File Offset: 0x00003D2B
		public float GrayRiseScaleTarget { get; private set; }

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000FDC RID: 4060 RVA: 0x00005B34 File Offset: 0x00003D34
		// (set) Token: 0x06000FDD RID: 4061 RVA: 0x00005B3C File Offset: 0x00003D3C
		public float RiseScaleDuration { get; private set; }

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000FDE RID: 4062 RVA: 0x00005B45 File Offset: 0x00003D45
		// (set) Token: 0x06000FDF RID: 4063 RVA: 0x00005B4D File Offset: 0x00003D4D
		public AnimationCurve RiseScaleCurve { get; private set; }

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000FE0 RID: 4064 RVA: 0x00005B56 File Offset: 0x00003D56
		// (set) Token: 0x06000FE1 RID: 4065 RVA: 0x00005B5E File Offset: 0x00003D5E
		public float RiseStartTime { get; private set; }

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x00005B67 File Offset: 0x00003D67
		// (set) Token: 0x06000FE3 RID: 4067 RVA: 0x00005B6F File Offset: 0x00003D6F
		public float WingAnimationClipStartTime { get; private set; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000FE4 RID: 4068 RVA: 0x00005B78 File Offset: 0x00003D78
		// (set) Token: 0x06000FE5 RID: 4069 RVA: 0x00005B80 File Offset: 0x00003D80
		public Vector2 SnitchHitTargetMoveMinMaxDuration { get; private set; }

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000FE6 RID: 4070 RVA: 0x00005B89 File Offset: 0x00003D89
		// (set) Token: 0x06000FE7 RID: 4071 RVA: 0x00005B91 File Offset: 0x00003D91
		public float MaxDistanceCap { get; private set; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000FE8 RID: 4072 RVA: 0x00005B9A File Offset: 0x00003D9A
		// (set) Token: 0x06000FE9 RID: 4073 RVA: 0x00005BA2 File Offset: 0x00003DA2
		public float HitTargetEndScale { get; private set; }

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000FEA RID: 4074 RVA: 0x00005BAB File Offset: 0x00003DAB
		// (set) Token: 0x06000FEB RID: 4075 RVA: 0x00005BB3 File Offset: 0x00003DB3
		public AnimationCurve HitScaleCurve { get; private set; }

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000FEC RID: 4076 RVA: 0x00005BBC File Offset: 0x00003DBC
		// (set) Token: 0x06000FED RID: 4077 RVA: 0x00005BC4 File Offset: 0x00003DC4
		public AnimationCurve LeftSnitchHitMoveXCurve { get; private set; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000FEE RID: 4078 RVA: 0x00005BCD File Offset: 0x00003DCD
		// (set) Token: 0x06000FEF RID: 4079 RVA: 0x00005BD5 File Offset: 0x00003DD5
		public AnimationCurve LeftSnitchHitMoveYCurve { get; private set; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000FF0 RID: 4080 RVA: 0x00005BDE File Offset: 0x00003DDE
		// (set) Token: 0x06000FF1 RID: 4081 RVA: 0x00005BE6 File Offset: 0x00003DE6
		public Vector3 FirstSnitchSitRiseTargetPosition { get; private set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000FF2 RID: 4082 RVA: 0x00005BEF File Offset: 0x00003DEF
		// (set) Token: 0x06000FF3 RID: 4083 RVA: 0x00005BF7 File Offset: 0x00003DF7
		public Vector3 SecondSnitchSitRiseTargetPosition { get; private set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000FF4 RID: 4084 RVA: 0x00005C00 File Offset: 0x00003E00
		// (set) Token: 0x06000FF5 RID: 4085 RVA: 0x00005C08 File Offset: 0x00003E08
		public float SitRiseDuration { get; private set; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000FF6 RID: 4086 RVA: 0x00005C11 File Offset: 0x00003E11
		// (set) Token: 0x06000FF7 RID: 4087 RVA: 0x00005C19 File Offset: 0x00003E19
		public AnimationCurve SnitchSitRiseXCurve1 { get; private set; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000FF8 RID: 4088 RVA: 0x00005C22 File Offset: 0x00003E22
		// (set) Token: 0x06000FF9 RID: 4089 RVA: 0x00005C2A File Offset: 0x00003E2A
		public AnimationCurve SnitchSitRiseXCurve2 { get; private set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000FFA RID: 4090 RVA: 0x00005C33 File Offset: 0x00003E33
		// (set) Token: 0x06000FFB RID: 4091 RVA: 0x00005C3B File Offset: 0x00003E3B
		public AnimationCurve SnitchSitRiseYCurve1 { get; private set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000FFC RID: 4092 RVA: 0x00005C44 File Offset: 0x00003E44
		// (set) Token: 0x06000FFD RID: 4093 RVA: 0x00005C4C File Offset: 0x00003E4C
		public AnimationCurve SnitchSitRiseYCurve2 { get; private set; }

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000FFE RID: 4094 RVA: 0x00005C55 File Offset: 0x00003E55
		// (set) Token: 0x06000FFF RID: 4095 RVA: 0x00005C5D File Offset: 0x00003E5D
		public float SnitchSitRiseSwayStartTime { get; private set; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06001000 RID: 4096 RVA: 0x00005C66 File Offset: 0x00003E66
		// (set) Token: 0x06001001 RID: 4097 RVA: 0x00005C6E File Offset: 0x00003E6E
		public float SitRiseTargetScale { get; private set; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06001002 RID: 4098 RVA: 0x00005C77 File Offset: 0x00003E77
		// (set) Token: 0x06001003 RID: 4099 RVA: 0x00005C7F File Offset: 0x00003E7F
		public float SitRiseScaleDuration { get; private set; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06001004 RID: 4100 RVA: 0x00005C88 File Offset: 0x00003E88
		// (set) Token: 0x06001005 RID: 4101 RVA: 0x00005C90 File Offset: 0x00003E90
		public AnimationCurve SitRiseScaleCurve { get; private set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06001006 RID: 4102 RVA: 0x00005C99 File Offset: 0x00003E99
		// (set) Token: 0x06001007 RID: 4103 RVA: 0x00005CA1 File Offset: 0x00003EA1
		public float SitSwayDecreaseDuration { get; private set; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06001008 RID: 4104 RVA: 0x00005CAA File Offset: 0x00003EAA
		// (set) Token: 0x06001009 RID: 4105 RVA: 0x00005CB2 File Offset: 0x00003EB2
		public float SitOnBottleTargetScale { get; private set; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x0600100A RID: 4106 RVA: 0x00005CBB File Offset: 0x00003EBB
		// (set) Token: 0x0600100B RID: 4107 RVA: 0x00005CC3 File Offset: 0x00003EC3
		public float SitOnBottleScaleDuration { get; private set; }

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600100C RID: 4108 RVA: 0x00005CCC File Offset: 0x00003ECC
		// (set) Token: 0x0600100D RID: 4109 RVA: 0x00005CD4 File Offset: 0x00003ED4
		public AnimationCurve SitOnBottleScaleCurve { get; private set; }

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600100E RID: 4110 RVA: 0x00005CDD File Offset: 0x00003EDD
		// (set) Token: 0x0600100F RID: 4111 RVA: 0x00005CE5 File Offset: 0x00003EE5
		public float SitMoveDuration { get; private set; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06001010 RID: 4112 RVA: 0x00005CEE File Offset: 0x00003EEE
		// (set) Token: 0x06001011 RID: 4113 RVA: 0x00005CF6 File Offset: 0x00003EF6
		public AnimationCurve SitMoveXCurve { get; private set; }

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06001012 RID: 4114 RVA: 0x00005CFF File Offset: 0x00003EFF
		// (set) Token: 0x06001013 RID: 4115 RVA: 0x00005D07 File Offset: 0x00003F07
		public AnimationCurve SitMoveYCurve { get; private set; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06001014 RID: 4116 RVA: 0x00005D10 File Offset: 0x00003F10
		// (set) Token: 0x06001015 RID: 4117 RVA: 0x00005D18 File Offset: 0x00003F18
		public Vector3 SitMovePathControlA { get; private set; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06001016 RID: 4118 RVA: 0x00005D21 File Offset: 0x00003F21
		// (set) Token: 0x06001017 RID: 4119 RVA: 0x00005D29 File Offset: 0x00003F29
		public Vector3 SitMovePathControlB { get; private set; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06001018 RID: 4120 RVA: 0x00005D32 File Offset: 0x00003F32
		// (set) Token: 0x06001019 RID: 4121 RVA: 0x00005D3A File Offset: 0x00003F3A
		public AnimationCurve SitBezierPathMoveCurve { get; private set; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600101A RID: 4122 RVA: 0x00005D43 File Offset: 0x00003F43
		// (set) Token: 0x0600101B RID: 4123 RVA: 0x00005D4B File Offset: 0x00003F4B
		public float SitMoveSpeed { get; private set; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600101C RID: 4124 RVA: 0x00005D54 File Offset: 0x00003F54
		// (set) Token: 0x0600101D RID: 4125 RVA: 0x00005D5C File Offset: 0x00003F5C
		public float SitHideTime { get; private set; }

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600101E RID: 4126 RVA: 0x00005D65 File Offset: 0x00003F65
		// (set) Token: 0x0600101F RID: 4127 RVA: 0x00005D6D File Offset: 0x00003F6D
		public AnimationCurve BlockerFadeOutCurve { get; private set; }

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06001020 RID: 4128 RVA: 0x00005D76 File Offset: 0x00003F76
		// (set) Token: 0x06001021 RID: 4129 RVA: 0x00005D7E File Offset: 0x00003F7E
		public float GraySnitchEntryScale { get; private set; }

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06001022 RID: 4130 RVA: 0x00005D87 File Offset: 0x00003F87
		// (set) Token: 0x06001023 RID: 4131 RVA: 0x00005D8F File Offset: 0x00003F8F
		public float YellowSnitchEntryScale { get; private set; }

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06001024 RID: 4132 RVA: 0x00005D98 File Offset: 0x00003F98
		// (set) Token: 0x06001025 RID: 4133 RVA: 0x00005DA0 File Offset: 0x00003FA0
		public List<SnitchAnimationConfig.ItemTypeOffsetsForSnitch> ItemTypeOffsets { get; private set; }

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06001026 RID: 4134 RVA: 0x00005DA9 File Offset: 0x00003FA9
		// (set) Token: 0x06001027 RID: 4135 RVA: 0x00005DB1 File Offset: 0x00003FB1
		public float FirstGraySnitchHitDelay { get; private set; }

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06001028 RID: 4136 RVA: 0x00005DBA File Offset: 0x00003FBA
		// (set) Token: 0x06001029 RID: 4137 RVA: 0x00005DC2 File Offset: 0x00003FC2
		public float SecondGraySnitchHitDelay { get; private set; }

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600102A RID: 4138 RVA: 0x00005DCB File Offset: 0x00003FCB
		// (set) Token: 0x0600102B RID: 4139 RVA: 0x00005DD3 File Offset: 0x00003FD3
		public float ThirdGraySnitchHitDelay { get; private set; }

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x0600102C RID: 4140 RVA: 0x00005DDC File Offset: 0x00003FDC
		// (set) Token: 0x0600102D RID: 4141 RVA: 0x00005DE4 File Offset: 0x00003FE4
		public float FirstGraySnitchRiseDelay { get; private set; }

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600102E RID: 4142 RVA: 0x00005DED File Offset: 0x00003FED
		// (set) Token: 0x0600102F RID: 4143 RVA: 0x00005DF5 File Offset: 0x00003FF5
		public float SecondGraySnitchRiseDelay { get; private set; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06001030 RID: 4144 RVA: 0x00005DFE File Offset: 0x00003FFE
		// (set) Token: 0x06001031 RID: 4145 RVA: 0x00005E06 File Offset: 0x00004006
		public float ThirdGraySnitchRiseDelay { get; private set; }

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06001032 RID: 4146 RVA: 0x00005E0F File Offset: 0x0000400F
		// (set) Token: 0x06001033 RID: 4147 RVA: 0x00005E17 File Offset: 0x00004017
		public float FirstYellowSnitchRiseDelay { get; private set; }

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06001034 RID: 4148 RVA: 0x00005E20 File Offset: 0x00004020
		// (set) Token: 0x06001035 RID: 4149 RVA: 0x00005E28 File Offset: 0x00004028
		public float SecondYellowSnitchRiseDelay { get; private set; }

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06001036 RID: 4150 RVA: 0x00005E31 File Offset: 0x00004031
		// (set) Token: 0x06001037 RID: 4151 RVA: 0x00005E39 File Offset: 0x00004039
		public float FirstYellowSnitchSitRiseDelay { get; private set; }

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06001038 RID: 4152 RVA: 0x00005E42 File Offset: 0x00004042
		// (set) Token: 0x06001039 RID: 4153 RVA: 0x00005E4A File Offset: 0x0000404A
		public float SecondYellowSnitchSitRiseDelay { get; private set; }

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600103A RID: 4154 RVA: 0x00005E53 File Offset: 0x00004053
		// (set) Token: 0x0600103B RID: 4155 RVA: 0x00005E5B File Offset: 0x0000405B
		public List<int> SortOrdersByIndex { get; private set; }

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x0600103C RID: 4156 RVA: 0x00005E64 File Offset: 0x00004064
		// (set) Token: 0x0600103D RID: 4157 RVA: 0x00005E6C File Offset: 0x0000406C
		public Vector3 WarpTransformInitialPosition { get; private set; }

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600103E RID: 4158 RVA: 0x00005E75 File Offset: 0x00004075
		// (set) Token: 0x0600103F RID: 4159 RVA: 0x00005E7D File Offset: 0x0000407D
		public Vector3 WarpTransformInitialRotation { get; private set; }

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06001040 RID: 4160 RVA: 0x00005E86 File Offset: 0x00004086
		// (set) Token: 0x06001041 RID: 4161 RVA: 0x00005E8E File Offset: 0x0000408E
		public float MaxDistanceFromCenter { get; private set; }

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06001042 RID: 4162 RVA: 0x00005E97 File Offset: 0x00004097
		// (set) Token: 0x06001043 RID: 4163 RVA: 0x00005E9F File Offset: 0x0000409F
		public AnimationCurve WarpVerticalCurve { get; private set; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06001044 RID: 4164 RVA: 0x00005EA8 File Offset: 0x000040A8
		// (set) Token: 0x06001045 RID: 4165 RVA: 0x00005EB0 File Offset: 0x000040B0
		public float WarpVerticalDuration { get; private set; }

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06001046 RID: 4166 RVA: 0x00005EB9 File Offset: 0x000040B9
		// (set) Token: 0x06001047 RID: 4167 RVA: 0x00005EC1 File Offset: 0x000040C1
		public List<float> WaterHeightOffsetsForSnitch { get; private set; }

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06001048 RID: 4168 RVA: 0x00005ECA File Offset: 0x000040CA
		// (set) Token: 0x06001049 RID: 4169 RVA: 0x00005ED2 File Offset: 0x000040D2
		public float EntranceShakeRotationDuration { get; private set; }

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x0600104A RID: 4170 RVA: 0x00005EDB File Offset: 0x000040DB
		// (set) Token: 0x0600104B RID: 4171 RVA: 0x00005EE3 File Offset: 0x000040E3
		public float EntranceShakeRotationZValue { get; private set; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600104C RID: 4172 RVA: 0x00005EEC File Offset: 0x000040EC
		// (set) Token: 0x0600104D RID: 4173 RVA: 0x00005EF4 File Offset: 0x000040F4
		public int EntranceShakeVibrato { get; private set; }

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600104E RID: 4174 RVA: 0x00005EFD File Offset: 0x000040FD
		// (set) Token: 0x0600104F RID: 4175 RVA: 0x00005F05 File Offset: 0x00004105
		public float SnitchOnBottleTargetScale { get; private set; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06001050 RID: 4176 RVA: 0x00005F0E File Offset: 0x0000410E
		// (set) Token: 0x06001051 RID: 4177 RVA: 0x00005F16 File Offset: 0x00004116
		public float SnitchOnBottleScaleDuration { get; private set; }

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06001052 RID: 4178 RVA: 0x00005F1F File Offset: 0x0000411F
		// (set) Token: 0x06001053 RID: 4179 RVA: 0x00005F27 File Offset: 0x00004127
		public AnimationCurve SnitchOnBottleScaleCurve { get; private set; }

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06001054 RID: 4180 RVA: 0x00005F30 File Offset: 0x00004130
		// (set) Token: 0x06001055 RID: 4181 RVA: 0x00005F38 File Offset: 0x00004138
		public float NoiseSpeed { get; private set; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06001056 RID: 4182 RVA: 0x00005F41 File Offset: 0x00004141
		// (set) Token: 0x06001057 RID: 4183 RVA: 0x00005F49 File Offset: 0x00004149
		public float NoiseScale { get; private set; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06001058 RID: 4184 RVA: 0x00005F52 File Offset: 0x00004152
		// (set) Token: 0x06001059 RID: 4185 RVA: 0x00005F5A File Offset: 0x0000415A
		public float SwayFrequency { get; private set; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600105A RID: 4186 RVA: 0x00005F63 File Offset: 0x00004163
		// (set) Token: 0x0600105B RID: 4187 RVA: 0x00005F6B File Offset: 0x0000416B
		public float SwayAmplitude { get; private set; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600105C RID: 4188 RVA: 0x00005F74 File Offset: 0x00004174
		// (set) Token: 0x0600105D RID: 4189 RVA: 0x00005F7C File Offset: 0x0000417C
		public float RotationAmplitude { get; private set; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600105E RID: 4190 RVA: 0x00005F85 File Offset: 0x00004185
		// (set) Token: 0x0600105F RID: 4191 RVA: 0x00005F8D File Offset: 0x0000418D
		public float RotationFrequency { get; private set; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06001060 RID: 4192 RVA: 0x00005F96 File Offset: 0x00004196
		// (set) Token: 0x06001061 RID: 4193 RVA: 0x00005F9E File Offset: 0x0000419E
		public float SwayReturnSpeed { get; private set; }

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06001062 RID: 4194 RVA: 0x00005FA7 File Offset: 0x000041A7
		// (set) Token: 0x06001063 RID: 4195 RVA: 0x00005FAF File Offset: 0x000041AF
		public float SwayIntensityIncreaseDuration { get; private set; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06001064 RID: 4196 RVA: 0x00005FB8 File Offset: 0x000041B8
		// (set) Token: 0x06001065 RID: 4197 RVA: 0x00005FC0 File Offset: 0x000041C0
		public AnimationCurve SwayIntensityIncreaseCurve { get; private set; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06001066 RID: 4198 RVA: 0x00005FC9 File Offset: 0x000041C9
		// (set) Token: 0x06001067 RID: 4199 RVA: 0x00005FD1 File Offset: 0x000041D1
		public AnimationCurve SwayIntensityDecreaseCurve { get; private set; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06001068 RID: 4200 RVA: 0x00005FDA File Offset: 0x000041DA
		// (set) Token: 0x06001069 RID: 4201 RVA: 0x00005FE2 File Offset: 0x000041E2
		public float SwayEnableTime { get; private set; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x0600106A RID: 4202 RVA: 0x00005FEB File Offset: 0x000041EB
		// (set) Token: 0x0600106B RID: 4203 RVA: 0x00005FF3 File Offset: 0x000041F3
		public float WarpTowardsTargetSpeed { get; private set; }

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x0600106C RID: 4204 RVA: 0x00005FFC File Offset: 0x000041FC
		// (set) Token: 0x0600106D RID: 4205 RVA: 0x00006004 File Offset: 0x00004204
		public float WarpBackSpeed { get; private set; }

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600106E RID: 4206 RVA: 0x0000600D File Offset: 0x0000420D
		// (set) Token: 0x0600106F RID: 4207 RVA: 0x00006015 File Offset: 0x00004215
		public float WarpBackDuration { get; private set; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06001070 RID: 4208 RVA: 0x0000601E File Offset: 0x0000421E
		// (set) Token: 0x06001071 RID: 4209 RVA: 0x00006026 File Offset: 0x00004226
		public float MaxWarpDistanceFromCenter { get; private set; }

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06001072 RID: 4210 RVA: 0x0000602F File Offset: 0x0000422F
		// (set) Token: 0x06001073 RID: 4211 RVA: 0x00006037 File Offset: 0x00004237
		public float RotationSmoothSpeed { get; private set; }

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06001074 RID: 4212 RVA: 0x00006040 File Offset: 0x00004240
		// (set) Token: 0x06001075 RID: 4213 RVA: 0x00006048 File Offset: 0x00004248
		public float MaxDegreePerFrame { get; private set; }

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06001076 RID: 4214 RVA: 0x00006051 File Offset: 0x00004251
		// (set) Token: 0x06001077 RID: 4215 RVA: 0x00006059 File Offset: 0x00004259
		public float OutOfBottlePrepareMoveDuration { get; private set; }

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06001078 RID: 4216 RVA: 0x00006062 File Offset: 0x00004262
		// (set) Token: 0x06001079 RID: 4217 RVA: 0x0000606A File Offset: 0x0000426A
		public AnimationCurve OutOfBottleMoveYCurve { get; private set; }

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x0600107A RID: 4218 RVA: 0x00006073 File Offset: 0x00004273
		// (set) Token: 0x0600107B RID: 4219 RVA: 0x0000607B File Offset: 0x0000427B
		public float SnitchOutOfBottleOffset { get; private set; }

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x0600107C RID: 4220 RVA: 0x00006084 File Offset: 0x00004284
		// (set) Token: 0x0600107D RID: 4221 RVA: 0x0000608C File Offset: 0x0000428C
		public float OutOfBottleHitTargetDuration { get; private set; }

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x0600107E RID: 4222 RVA: 0x00006095 File Offset: 0x00004295
		// (set) Token: 0x0600107F RID: 4223 RVA: 0x0000609D File Offset: 0x0000429D
		public AnimationCurve OutOfBottleHitTargetXCurve { get; private set; }

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06001080 RID: 4224 RVA: 0x000060A6 File Offset: 0x000042A6
		// (set) Token: 0x06001081 RID: 4225 RVA: 0x000060AE File Offset: 0x000042AE
		public AnimationCurve OutOfBottleHitTargetYCurve { get; private set; }

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06001082 RID: 4226 RVA: 0x000060B7 File Offset: 0x000042B7
		// (set) Token: 0x06001083 RID: 4227 RVA: 0x000060BF File Offset: 0x000042BF
		public float OutOfBottleTargetScale { get; private set; }

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06001084 RID: 4228 RVA: 0x000060C8 File Offset: 0x000042C8
		// (set) Token: 0x06001085 RID: 4229 RVA: 0x000060D0 File Offset: 0x000042D0
		public float OutOfBottleScaleDuration { get; private set; }

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06001086 RID: 4230 RVA: 0x000060D9 File Offset: 0x000042D9
		// (set) Token: 0x06001087 RID: 4231 RVA: 0x000060E1 File Offset: 0x000042E1
		public AnimationCurve OutOfBottleScaleCurve { get; private set; }

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06001088 RID: 4232 RVA: 0x000060EA File Offset: 0x000042EA
		// (set) Token: 0x06001089 RID: 4233 RVA: 0x000060F2 File Offset: 0x000042F2
		public float OutOfBottleCompleteTime { get; private set; }

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x0600108A RID: 4234 RVA: 0x000060FB File Offset: 0x000042FB
		// (set) Token: 0x0600108B RID: 4235 RVA: 0x00006103 File Offset: 0x00004303
		public float OutOfBottleStartHitMoveTime { get; private set; }

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x0600108C RID: 4236 RVA: 0x0000610C File Offset: 0x0000430C
		// (set) Token: 0x0600108D RID: 4237 RVA: 0x00006114 File Offset: 0x00004314
		public float OutOfBottleHitTargetScale { get; private set; }

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x0600108E RID: 4238 RVA: 0x0000611D File Offset: 0x0000431D
		// (set) Token: 0x0600108F RID: 4239 RVA: 0x00006125 File Offset: 0x00004325
		public float OutOfBottleHitScaleDuration { get; private set; }

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06001090 RID: 4240 RVA: 0x0000612E File Offset: 0x0000432E
		// (set) Token: 0x06001091 RID: 4241 RVA: 0x00006136 File Offset: 0x00004336
		public AnimationCurve OutOfBottleHitScaleCurve { get; private set; }

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06001092 RID: 4242 RVA: 0x0000613F File Offset: 0x0000433F
		// (set) Token: 0x06001093 RID: 4243 RVA: 0x00006147 File Offset: 0x00004347
		public Vector3 OutOfBottleHitPathControlA { get; private set; }

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06001094 RID: 4244 RVA: 0x00006150 File Offset: 0x00004350
		// (set) Token: 0x06001095 RID: 4245 RVA: 0x00006158 File Offset: 0x00004358
		public Vector3 OutOfBottleHitPathControlB { get; private set; }

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06001096 RID: 4246 RVA: 0x00006161 File Offset: 0x00004361
		// (set) Token: 0x06001097 RID: 4247 RVA: 0x00006169 File Offset: 0x00004369
		public float OutOfBottleHitDuration { get; private set; }

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06001098 RID: 4248 RVA: 0x00006172 File Offset: 0x00004372
		// (set) Token: 0x06001099 RID: 4249 RVA: 0x0000617A File Offset: 0x0000437A
		public Vector2 OutOfBottleHitDurationMinMax { get; private set; }

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x0600109A RID: 4250 RVA: 0x00006183 File Offset: 0x00004383
		// (set) Token: 0x0600109B RID: 4251 RVA: 0x0000618B File Offset: 0x0000438B
		public Vector2 OutOfBottleHitLengthMinMax { get; private set; }

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x0600109C RID: 4252 RVA: 0x00006194 File Offset: 0x00004394
		// (set) Token: 0x0600109D RID: 4253 RVA: 0x0000619C File Offset: 0x0000439C
		public AnimationCurve OutOfBottleBezierPathMoveCurve { get; private set; }

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x0600109E RID: 4254 RVA: 0x000061A5 File Offset: 0x000043A5
		// (set) Token: 0x0600109F RID: 4255 RVA: 0x000061AD File Offset: 0x000043AD
		public float SnitchOutOfBottleArcHeight { get; private set; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060010A0 RID: 4256 RVA: 0x000061B6 File Offset: 0x000043B6
		// (set) Token: 0x060010A1 RID: 4257 RVA: 0x000061BE File Offset: 0x000043BE
		public Vector2 MinMaxPossibleXDistance { get; private set; }

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060010A2 RID: 4258 RVA: 0x000061C7 File Offset: 0x000043C7
		// (set) Token: 0x060010A3 RID: 4259 RVA: 0x000061CF File Offset: 0x000043CF
		public Vector2 MinMaxPossibleYDistance { get; private set; }

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060010A4 RID: 4260 RVA: 0x000061D8 File Offset: 0x000043D8
		// (set) Token: 0x060010A5 RID: 4261 RVA: 0x000061E0 File Offset: 0x000043E0
		public Vector2 MinMaxControlValue { get; private set; }

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060010A6 RID: 4262 RVA: 0x000061E9 File Offset: 0x000043E9
		// (set) Token: 0x060010A7 RID: 4263 RVA: 0x000061F1 File Offset: 0x000043F1
		public float OneRowAboveTargetAyOffset { get; private set; }

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060010A8 RID: 4264 RVA: 0x000061FA File Offset: 0x000043FA
		// (set) Token: 0x060010A9 RID: 4265 RVA: 0x00006202 File Offset: 0x00004402
		public float TwoRowAboveTargetByOffset { get; private set; }

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060010AA RID: 4266 RVA: 0x0000620B File Offset: 0x0000440B
		// (set) Token: 0x060010AB RID: 4267 RVA: 0x00006213 File Offset: 0x00004413
		public float InSameRowAyOffset { get; private set; }

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060010AC RID: 4268 RVA: 0x0000621C File Offset: 0x0000441C
		// (set) Token: 0x060010AD RID: 4269 RVA: 0x00006224 File Offset: 0x00004424
		public float CloseProximityThreshold { get; private set; }

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060010AE RID: 4270 RVA: 0x0000622D File Offset: 0x0000442D
		// (set) Token: 0x060010AF RID: 4271 RVA: 0x00006235 File Offset: 0x00004435
		public Vector3 CloseProximityControlA { get; private set; }

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060010B0 RID: 4272 RVA: 0x0000623E File Offset: 0x0000443E
		// (set) Token: 0x060010B1 RID: 4273 RVA: 0x00006246 File Offset: 0x00004446
		public Vector3 CloseProximityControlB { get; private set; }

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060010B2 RID: 4274 RVA: 0x0000624F File Offset: 0x0000444F
		// (set) Token: 0x060010B3 RID: 4275 RVA: 0x00006257 File Offset: 0x00004457
		public Vector2 MinMaxBezierDurationForSit { get; private set; }

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060010B4 RID: 4276 RVA: 0x00006260 File Offset: 0x00004460
		// (set) Token: 0x060010B5 RID: 4277 RVA: 0x00006268 File Offset: 0x00004468
		public Vector2 MinMaxBezierLengthForSit { get; private set; }

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060010B6 RID: 4278 RVA: 0x00006271 File Offset: 0x00004471
		// (set) Token: 0x060010B7 RID: 4279 RVA: 0x00006279 File Offset: 0x00004479
		public Vector2 MinMaxBezierDurationForHit { get; private set; }

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060010B8 RID: 4280 RVA: 0x00006282 File Offset: 0x00004482
		// (set) Token: 0x060010B9 RID: 4281 RVA: 0x0000628A File Offset: 0x0000448A
		public Vector2 MinMaxBezierLengthForHit { get; private set; }

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060010BA RID: 4282 RVA: 0x00006293 File Offset: 0x00004493
		// (set) Token: 0x060010BB RID: 4283 RVA: 0x0000629B File Offset: 0x0000449B
		public float CloseProximityHitDuration { get; private set; }

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060010BC RID: 4284 RVA: 0x000062A4 File Offset: 0x000044A4
		// (set) Token: 0x060010BD RID: 4285 RVA: 0x000062AC File Offset: 0x000044AC
		public AnimationCurve CloseProximityHitCurveX { get; private set; }

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060010BE RID: 4286 RVA: 0x000062B5 File Offset: 0x000044B5
		// (set) Token: 0x060010BF RID: 4287 RVA: 0x000062BD File Offset: 0x000044BD
		public AnimationCurve CloseProximityHitCurveY { get; private set; }

		// Token: 0x060010C0 RID: 4288 RVA: 0x0002830C File Offset: 0x0002650C
		public ValueTuple<AnimationCurve, AnimationCurve> GetSnitchRiseCurvesByIndex(int index)
		{
			return default(ValueTuple<AnimationCurve, AnimationCurve>);
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x000062C6 File Offset: 0x000044C6
		public float GetSnitchRiseDurationsByIndex(int index)
		{
			return 0f;
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x00028324 File Offset: 0x00026524
		public Vector2 GetSnitchRiseWorldTargetPositionsByIndex(int index)
		{
			return default(Vector2);
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x0002833C File Offset: 0x0002653C
		public Vector2 GetSnitchTargetOffsetForItemType(ItemType itemType)
		{
			return default(Vector2);
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x000062CD File Offset: 0x000044CD
		public int GetSortOrderForIndex(int index)
		{
			return 0;
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x000062D0 File Offset: 0x000044D0
		public float GetWaterHeightOffsetsForSnitch(int height)
		{
			return 0f;
		}

		// Token: 0x040008D0 RID: 2256
		[SerializeField]
		private List<SnitchAnimationConfig.ItemTypeInterval> redSnitchPerformIntervals;

		// Token: 0x040008D1 RID: 2257
		public float LevelStartDelay;

		// Token: 0x040008D2 RID: 2258
		public float SnitchCellRevealDelay;

		// Token: 0x040008D3 RID: 2259
		public float SnitchMoveSpeed;

		// Token: 0x040008D4 RID: 2260
		public float SnitchMoveSpeedBetweenBottles;

		// Token: 0x040008D5 RID: 2261
		public float SnitchesPerformDelay;

		// Token: 0x040008D6 RID: 2262
		[Header("Snitch Box Animation")]
		public AnimationCurve SnitchBoxEntryCurve;

		// Token: 0x040008D7 RID: 2263
		public AnimationCurve SnitchBoxEntryCurveX;

		// Token: 0x040008D8 RID: 2264
		public AnimationCurve SnitchBoxEntryCurveY;

		// Token: 0x040008D9 RID: 2265
		public Vector3 BoxRotationPivotStartRotation;

		// Token: 0x040008DA RID: 2266
		public float BoxRotationDuration;

		// Token: 0x040008DB RID: 2267
		public AnimationCurve BoxRotationCurve;

		// Token: 0x040008DC RID: 2268
		public float SnitchBoxEntryDuration;

		// Token: 0x040008DD RID: 2269
		public Vector3 SnitchBoxStartPosition;

		// Token: 0x040008DE RID: 2270
		public Vector3 SnitchBoxExitPosition;

		// Token: 0x040008DF RID: 2271
		public AnimationCurve BoxExitCurveX;

		// Token: 0x040008E0 RID: 2272
		public AnimationCurve BoxExitCurveY;

		// Token: 0x040008E1 RID: 2273
		public Vector3 BoxExitRotation;

		// Token: 0x040008E2 RID: 2274
		public AnimationCurve BoxExitRotationCurve;

		// Token: 0x040008E3 RID: 2275
		public Vector3 SnitchBoxTargetPosition;

		// Token: 0x040008E4 RID: 2276
		public float SnithBoxWaitDuration;

		// Token: 0x040008E5 RID: 2277
		public float SnitchBoxExitDuration;

		// Token: 0x040008E6 RID: 2278
		public AnimationCurve SnitchBoxExitCurve;

		// Token: 0x040008E7 RID: 2279
		public float MoveTime;

		// Token: 0x040008E8 RID: 2280
		public float RotateDuration;

		// Token: 0x040008E9 RID: 2281
		public AnimationCurve RotateCurve;

		// Token: 0x040008EA RID: 2282
		public float RotateTime;

		// Token: 0x040008EB RID: 2283
		public float ScaleDuration;

		// Token: 0x040008EC RID: 2284
		public AnimationCurve ScaleCurve;

		// Token: 0x040008ED RID: 2285
		public float ScaleTime;

		// Token: 0x02000DD9 RID: 3545
		[Serializable]
		public class ItemTypeInterval
		{
			// Token: 0x0400434D RID: 17229
			public ItemType ItemType;

			// Token: 0x0400434E RID: 17230
			public float Interval;
		}

		// Token: 0x02000DDA RID: 3546
		[Serializable]
		public class ItemTypeOffsetsForSnitch
		{
			// Token: 0x0400434F RID: 17231
			public ItemType ItemType;

			// Token: 0x04004350 RID: 17232
			public Vector2 Offset;
		}
	}
}
