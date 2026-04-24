using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Carpet
{
	// Token: 0x0200047C RID: 1148
	[CreateAssetMenu(fileName = "CarpetAnimationConfig", menuName = "Configs/CarpetAnimationConfig")]
	public class CarpetAnimationConfig : ScriptableObject
	{
		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06001F04 RID: 7940 RVA: 0x0000A8BD File Offset: 0x00008ABD
		// (set) Token: 0x06001F05 RID: 7941 RVA: 0x0000A8C5 File Offset: 0x00008AC5
		public List<float> CarpetRollXSizes { get; private set; }

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06001F06 RID: 7942 RVA: 0x0000A8CE File Offset: 0x00008ACE
		// (set) Token: 0x06001F07 RID: 7943 RVA: 0x0000A8D6 File Offset: 0x00008AD6
		public List<Vector3> RollXPositions { get; private set; }

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06001F08 RID: 7944 RVA: 0x0000A8DF File Offset: 0x00008ADF
		// (set) Token: 0x06001F09 RID: 7945 RVA: 0x0000A8E7 File Offset: 0x00008AE7
		public float CarpetRollScaleDuration { get; private set; }

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06001F0A RID: 7946 RVA: 0x0000A8F0 File Offset: 0x00008AF0
		// (set) Token: 0x06001F0B RID: 7947 RVA: 0x0000A8F8 File Offset: 0x00008AF8
		public AnimationCurve CarpetRollScaleCurve { get; private set; }

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06001F0C RID: 7948 RVA: 0x0000A901 File Offset: 0x00008B01
		// (set) Token: 0x06001F0D RID: 7949 RVA: 0x0000A909 File Offset: 0x00008B09
		public float CarpetMoveDuration { get; private set; }

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06001F0E RID: 7950 RVA: 0x0000A912 File Offset: 0x00008B12
		// (set) Token: 0x06001F0F RID: 7951 RVA: 0x0000A91A File Offset: 0x00008B1A
		public float CarpetLastStepMoveDuration { get; private set; }

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06001F10 RID: 7952 RVA: 0x0000A923 File Offset: 0x00008B23
		// (set) Token: 0x06001F11 RID: 7953 RVA: 0x0000A92B File Offset: 0x00008B2B
		public float SpiralLastStepDuration { get; private set; }

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06001F12 RID: 7954 RVA: 0x0000A934 File Offset: 0x00008B34
		// (set) Token: 0x06001F13 RID: 7955 RVA: 0x0000A93C File Offset: 0x00008B3C
		public AnimationCurve CarpetMoveCurve { get; private set; }

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06001F14 RID: 7956 RVA: 0x0000A945 File Offset: 0x00008B45
		// (set) Token: 0x06001F15 RID: 7957 RVA: 0x0000A94D File Offset: 0x00008B4D
		public float CarpetMoveYTarget { get; private set; }

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06001F16 RID: 7958 RVA: 0x0000A956 File Offset: 0x00008B56
		// (set) Token: 0x06001F17 RID: 7959 RVA: 0x0000A95E File Offset: 0x00008B5E
		public AnimationCurve CarpetMoveYCurve { get; private set; }

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06001F18 RID: 7960 RVA: 0x0000A967 File Offset: 0x00008B67
		// (set) Token: 0x06001F19 RID: 7961 RVA: 0x0000A96F File Offset: 0x00008B6F
		public AnimationCurve CarpetLastStepMoveCurve { get; private set; }

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06001F1A RID: 7962 RVA: 0x0000A978 File Offset: 0x00008B78
		// (set) Token: 0x06001F1B RID: 7963 RVA: 0x0000A980 File Offset: 0x00008B80
		public Vector3 CarpetRollLastStepOffset { get; private set; }

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06001F1C RID: 7964 RVA: 0x0000A989 File Offset: 0x00008B89
		// (set) Token: 0x06001F1D RID: 7965 RVA: 0x0000A991 File Offset: 0x00008B91
		public Vector3 MaskLastStepOffset { get; private set; }

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06001F1E RID: 7966 RVA: 0x0000A99A File Offset: 0x00008B9A
		// (set) Token: 0x06001F1F RID: 7967 RVA: 0x0000A9A2 File Offset: 0x00008BA2
		public List<float> MaskXScalesForSize { get; private set; }

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06001F20 RID: 7968 RVA: 0x0000A9AB File Offset: 0x00008BAB
		// (set) Token: 0x06001F21 RID: 7969 RVA: 0x0000A9B3 File Offset: 0x00008BB3
		public float MaskScaleDuration { get; private set; }

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06001F22 RID: 7970 RVA: 0x0000A9BC File Offset: 0x00008BBC
		// (set) Token: 0x06001F23 RID: 7971 RVA: 0x0000A9C4 File Offset: 0x00008BC4
		public float MaskLastStepScaleDuration { get; private set; }

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06001F24 RID: 7972 RVA: 0x0000A9CD File Offset: 0x00008BCD
		// (set) Token: 0x06001F25 RID: 7973 RVA: 0x0000A9D5 File Offset: 0x00008BD5
		public AnimationCurve MaskScaleCurve { get; private set; }

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06001F26 RID: 7974 RVA: 0x0000A9DE File Offset: 0x00008BDE
		// (set) Token: 0x06001F27 RID: 7975 RVA: 0x0000A9E6 File Offset: 0x00008BE6
		public Vector3 MetalTargetScale { get; private set; }

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06001F28 RID: 7976 RVA: 0x0000A9EF File Offset: 0x00008BEF
		// (set) Token: 0x06001F29 RID: 7977 RVA: 0x0000A9F7 File Offset: 0x00008BF7
		public float MetalScaleDuration { get; private set; }

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06001F2A RID: 7978 RVA: 0x0000AA00 File Offset: 0x00008C00
		// (set) Token: 0x06001F2B RID: 7979 RVA: 0x0000AA08 File Offset: 0x00008C08
		public AnimationCurve MetalScaleCurve { get; private set; }

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06001F2C RID: 7980 RVA: 0x0000AA11 File Offset: 0x00008C11
		// (set) Token: 0x06001F2D RID: 7981 RVA: 0x0000AA19 File Offset: 0x00008C19
		public float NonEvenBottleCountPivotOffset { get; private set; }

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06001F2E RID: 7982 RVA: 0x0000AA22 File Offset: 0x00008C22
		// (set) Token: 0x06001F2F RID: 7983 RVA: 0x0000AA2A File Offset: 0x00008C2A
		public List<float> PivotPointsForCarpetSize { get; private set; }

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06001F30 RID: 7984 RVA: 0x0000AA33 File Offset: 0x00008C33
		// (set) Token: 0x06001F31 RID: 7985 RVA: 0x0000AA3B File Offset: 0x00008C3B
		public AnimationCurve SpiralRotationCurve { get; private set; }

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06001F32 RID: 7986 RVA: 0x0000AA44 File Offset: 0x00008C44
		// (set) Token: 0x06001F33 RID: 7987 RVA: 0x0000AA4C File Offset: 0x00008C4C
		public AnimationCurve EndSpiralRotationCurve { get; private set; }

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06001F34 RID: 7988 RVA: 0x0000AA55 File Offset: 0x00008C55
		// (set) Token: 0x06001F35 RID: 7989 RVA: 0x0000AA5D File Offset: 0x00008C5D
		public int Revolution { get; private set; }

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06001F36 RID: 7990 RVA: 0x0000AA66 File Offset: 0x00008C66
		// (set) Token: 0x06001F37 RID: 7991 RVA: 0x0000AA6E File Offset: 0x00008C6E
		public int EndRevolution { get; private set; }

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06001F38 RID: 7992 RVA: 0x0000AA77 File Offset: 0x00008C77
		// (set) Token: 0x06001F39 RID: 7993 RVA: 0x0000AA7F File Offset: 0x00008C7F
		public Vector3 SliceScaleTarget { get; private set; }

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06001F3A RID: 7994 RVA: 0x0000AA88 File Offset: 0x00008C88
		// (set) Token: 0x06001F3B RID: 7995 RVA: 0x0000AA90 File Offset: 0x00008C90
		public float SliceScaleDuration { get; private set; }

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06001F3C RID: 7996 RVA: 0x0000AA99 File Offset: 0x00008C99
		// (set) Token: 0x06001F3D RID: 7997 RVA: 0x0000AAA1 File Offset: 0x00008CA1
		public AnimationCurve SliceScaleCurve { get; private set; }

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06001F3E RID: 7998 RVA: 0x0000AAAA File Offset: 0x00008CAA
		// (set) Token: 0x06001F3F RID: 7999 RVA: 0x0000AAB2 File Offset: 0x00008CB2
		public float LastSliceScaleDuration { get; private set; }

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06001F40 RID: 8000 RVA: 0x0000AABB File Offset: 0x00008CBB
		// (set) Token: 0x06001F41 RID: 8001 RVA: 0x0000AAC3 File Offset: 0x00008CC3
		public AnimationCurve LastSliceScaleCurve { get; private set; }

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06001F42 RID: 8002 RVA: 0x0000AACC File Offset: 0x00008CCC
		// (set) Token: 0x06001F43 RID: 8003 RVA: 0x0000AAD4 File Offset: 0x00008CD4
		public float FadeOutDuration { get; private set; }

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06001F44 RID: 8004 RVA: 0x0000AADD File Offset: 0x00008CDD
		// (set) Token: 0x06001F45 RID: 8005 RVA: 0x0000AAE5 File Offset: 0x00008CE5
		public AnimationCurve FadeOutCurve { get; private set; }

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06001F46 RID: 8006 RVA: 0x0000AAEE File Offset: 0x00008CEE
		// (set) Token: 0x06001F47 RID: 8007 RVA: 0x0000AAF6 File Offset: 0x00008CF6
		public float FadeDelay { get; private set; }

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06001F48 RID: 8008 RVA: 0x0000AAFF File Offset: 0x00008CFF
		// (set) Token: 0x06001F49 RID: 8009 RVA: 0x0000AB07 File Offset: 0x00008D07
		public Vector3 RollScaleOutTarget { get; private set; }

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06001F4A RID: 8010 RVA: 0x0000AB10 File Offset: 0x00008D10
		// (set) Token: 0x06001F4B RID: 8011 RVA: 0x0000AB18 File Offset: 0x00008D18
		public float RollScaleOutDuration { get; private set; }

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06001F4C RID: 8012 RVA: 0x0000AB21 File Offset: 0x00008D21
		// (set) Token: 0x06001F4D RID: 8013 RVA: 0x0000AB29 File Offset: 0x00008D29
		public AnimationCurve RollScaleOutCurve { get; private set; }

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06001F4E RID: 8014 RVA: 0x0000AB32 File Offset: 0x00008D32
		// (set) Token: 0x06001F4F RID: 8015 RVA: 0x0000AB3A File Offset: 0x00008D3A
		public float RollScaleOutDelay { get; private set; }

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06001F50 RID: 8016 RVA: 0x0000AB43 File Offset: 0x00008D43
		// (set) Token: 0x06001F51 RID: 8017 RVA: 0x0000AB4B File Offset: 0x00008D4B
		public Vector3 RollScaleInTarget { get; private set; }

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06001F52 RID: 8018 RVA: 0x0000AB54 File Offset: 0x00008D54
		// (set) Token: 0x06001F53 RID: 8019 RVA: 0x0000AB5C File Offset: 0x00008D5C
		public float RollScaleInDuration { get; private set; }

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06001F54 RID: 8020 RVA: 0x0000AB65 File Offset: 0x00008D65
		// (set) Token: 0x06001F55 RID: 8021 RVA: 0x0000AB6D File Offset: 0x00008D6D
		public AnimationCurve RollScaleInCurve { get; private set; }

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06001F56 RID: 8022 RVA: 0x0000AB76 File Offset: 0x00008D76
		// (set) Token: 0x06001F57 RID: 8023 RVA: 0x0000AB7E File Offset: 0x00008D7E
		public float CarpetMoveUpPosition { get; private set; }

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06001F58 RID: 8024 RVA: 0x0000AB87 File Offset: 0x00008D87
		// (set) Token: 0x06001F59 RID: 8025 RVA: 0x0000AB8F File Offset: 0x00008D8F
		public float CarpetMoveUpDuration { get; private set; }

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06001F5A RID: 8026 RVA: 0x0000AB98 File Offset: 0x00008D98
		// (set) Token: 0x06001F5B RID: 8027 RVA: 0x0000ABA0 File Offset: 0x00008DA0
		public AnimationCurve CarpetMoveUpCurve { get; private set; }

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06001F5C RID: 8028 RVA: 0x0000ABA9 File Offset: 0x00008DA9
		// (set) Token: 0x06001F5D RID: 8029 RVA: 0x0000ABB1 File Offset: 0x00008DB1
		public float CarpetFadeOutDuration { get; private set; }

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06001F5E RID: 8030 RVA: 0x0000ABBA File Offset: 0x00008DBA
		// (set) Token: 0x06001F5F RID: 8031 RVA: 0x0000ABC2 File Offset: 0x00008DC2
		public AnimationCurve CarpetFadeOutCurve { get; private set; }

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06001F60 RID: 8032 RVA: 0x0000ABCB File Offset: 0x00008DCB
		// (set) Token: 0x06001F61 RID: 8033 RVA: 0x0000ABD3 File Offset: 0x00008DD3
		public float CarpetRollSfxDelay { get; private set; }

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06001F62 RID: 8034 RVA: 0x0000ABDC File Offset: 0x00008DDC
		// (set) Token: 0x06001F63 RID: 8035 RVA: 0x0000ABE4 File Offset: 0x00008DE4
		public float CarpetEndSfxDelay { get; private set; }

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06001F64 RID: 8036 RVA: 0x0000ABED File Offset: 0x00008DED
		// (set) Token: 0x06001F65 RID: 8037 RVA: 0x0000ABF5 File Offset: 0x00008DF5
		public Vector3 CarpetRollShadowMiddleSliceSize { get; private set; }

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06001F66 RID: 8038 RVA: 0x0000ABFE File Offset: 0x00008DFE
		// (set) Token: 0x06001F67 RID: 8039 RVA: 0x0000AC06 File Offset: 0x00008E06
		public Vector3 CarpetRollShadowEndSliceSize { get; private set; }

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06001F68 RID: 8040 RVA: 0x0000AC0F File Offset: 0x00008E0F
		// (set) Token: 0x06001F69 RID: 8041 RVA: 0x0000AC17 File Offset: 0x00008E17
		public Vector3 CarpetRollShadowMiddleSliceYPosition { get; private set; }

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06001F6A RID: 8042 RVA: 0x0000AC20 File Offset: 0x00008E20
		// (set) Token: 0x06001F6B RID: 8043 RVA: 0x0000AC28 File Offset: 0x00008E28
		public Vector3 CarpetRollShadowEndSliceYPosition { get; private set; }

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06001F6C RID: 8044 RVA: 0x0000AC31 File Offset: 0x00008E31
		// (set) Token: 0x06001F6D RID: 8045 RVA: 0x0000AC39 File Offset: 0x00008E39
		public float BottleScaleDuration { get; private set; }

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06001F6E RID: 8046 RVA: 0x0000AC42 File Offset: 0x00008E42
		// (set) Token: 0x06001F6F RID: 8047 RVA: 0x0000AC4A File Offset: 0x00008E4A
		public AnimationCurve BottleScaleCurve { get; private set; }

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06001F70 RID: 8048 RVA: 0x0000AC53 File Offset: 0x00008E53
		// (set) Token: 0x06001F71 RID: 8049 RVA: 0x0000AC5B File Offset: 0x00008E5B
		public float ShakeRotationDuration { get; private set; }

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06001F72 RID: 8050 RVA: 0x0000AC64 File Offset: 0x00008E64
		// (set) Token: 0x06001F73 RID: 8051 RVA: 0x0000AC6C File Offset: 0x00008E6C
		public Vector3 ShakeRotationTarget { get; private set; }

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06001F74 RID: 8052 RVA: 0x0000AC75 File Offset: 0x00008E75
		// (set) Token: 0x06001F75 RID: 8053 RVA: 0x0000AC7D File Offset: 0x00008E7D
		public int ShakeRotationVibrato { get; private set; }

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06001F76 RID: 8054 RVA: 0x0000AC86 File Offset: 0x00008E86
		// (set) Token: 0x06001F77 RID: 8055 RVA: 0x0000AC8E File Offset: 0x00008E8E
		public float BottleMoveTargetY { get; private set; }

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06001F78 RID: 8056 RVA: 0x0000AC97 File Offset: 0x00008E97
		// (set) Token: 0x06001F79 RID: 8057 RVA: 0x0000AC9F File Offset: 0x00008E9F
		public float BottleMoveDuration { get; private set; }

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06001F7A RID: 8058 RVA: 0x0000ACA8 File Offset: 0x00008EA8
		// (set) Token: 0x06001F7B RID: 8059 RVA: 0x0000ACB0 File Offset: 0x00008EB0
		public AnimationCurve BottleMoveCurve { get; private set; }

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06001F7C RID: 8060 RVA: 0x0000ACB9 File Offset: 0x00008EB9
		// (set) Token: 0x06001F7D RID: 8061 RVA: 0x0000ACC1 File Offset: 0x00008EC1
		public float BottleAnimDelay { get; private set; }

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06001F7E RID: 8062 RVA: 0x0000ACCA File Offset: 0x00008ECA
		// (set) Token: 0x06001F7F RID: 8063 RVA: 0x0000ACD2 File Offset: 0x00008ED2
		public float LastSliceBottleAnimDelay { get; private set; }

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06001F80 RID: 8064 RVA: 0x0000ACDB File Offset: 0x00008EDB
		// (set) Token: 0x06001F81 RID: 8065 RVA: 0x0000ACE3 File Offset: 0x00008EE3
		public float CarpetAdditionalOffset { get; private set; }

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06001F82 RID: 8066 RVA: 0x0000ACEC File Offset: 0x00008EEC
		// (set) Token: 0x06001F83 RID: 8067 RVA: 0x0000ACF4 File Offset: 0x00008EF4
		public Vector3 EndSliceScale { get; private set; }

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06001F84 RID: 8068 RVA: 0x0000ACFD File Offset: 0x00008EFD
		// (set) Token: 0x06001F85 RID: 8069 RVA: 0x0000AD05 File Offset: 0x00008F05
		public Vector3 EndSlicePosition { get; private set; }

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06001F86 RID: 8070 RVA: 0x0000AD0E File Offset: 0x00008F0E
		// (set) Token: 0x06001F87 RID: 8071 RVA: 0x0000AD16 File Offset: 0x00008F16
		public Vector3 MiddleSlicePosition { get; private set; }
	}
}
