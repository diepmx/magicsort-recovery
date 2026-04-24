using System;
using System.Collections.Generic;
using UnityEngine;

namespace BakedFluid
{
	// Token: 0x02000038 RID: 56
	[CreateAssetMenu(fileName = "BottleAnimationConfig", menuName = "Configs/BottleAnimationConfig")]
	public class BottleAnimationConfig : ScriptableObject
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000114 RID: 276 RVA: 0x000024DD File Offset: 0x000006DD
		public AnimationCurve MoveToTargetAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000115 RID: 277 RVA: 0x000024E0 File Offset: 0x000006E0
		public float MoveToTargetSpeed
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000116 RID: 278 RVA: 0x000024E7 File Offset: 0x000006E7
		public float MoveToTargetMinDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000117 RID: 279 RVA: 0x000024EE File Offset: 0x000006EE
		public float MoveToInitialPositionSpeed
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000118 RID: 280 RVA: 0x000024F5 File Offset: 0x000006F5
		public float MoveToInitialPositionMinDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000119 RID: 281 RVA: 0x000024FC File Offset: 0x000006FC
		public AnimationCurve AnimationCurveBetweenStep1AndStep2
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600011A RID: 282 RVA: 0x000024FF File Offset: 0x000006FF
		public AnimationCurve MoveToInitialPositionAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600011B RID: 283 RVA: 0x00002502 File Offset: 0x00000702
		public AnimationCurve RotateWhenToMoveInitialPositionAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00002505 File Offset: 0x00000705
		public float ApplyResultForTargetAt
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600011D RID: 285 RVA: 0x0000250C File Offset: 0x0000070C
		public float WaterLineDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00002513 File Offset: 0x00000713
		public float RiseOffset
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600011F RID: 287 RVA: 0x0000251A File Offset: 0x0000071A
		public float RiseBottleDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00002521 File Offset: 0x00000721
		public float ExtraRiseBottleDurationByWaterDropHeight
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00002528 File Offset: 0x00000728
		public AnimationCurve RiseAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000122 RID: 290 RVA: 0x0000252B File Offset: 0x0000072B
		public float BottleSelectionAnimationDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00002532 File Offset: 0x00000732
		public AnimationCurve BottleSelectionAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00002535 File Offset: 0x00000735
		public float BottleSelectionAnimationHeight(int bottleRowCount)
		{
			return 0f;
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000125 RID: 293 RVA: 0x0000253C File Offset: 0x0000073C
		public float BottleDeselectionAnimationDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00002543 File Offset: 0x00000743
		public AnimationCurve BottleDeselectionAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000127 RID: 295 RVA: 0x000277E4 File Offset: 0x000259E4
		public Vector3 BottleStopperOffset
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00002546 File Offset: 0x00000746
		public float ClayViewPositionOffset
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000129 RID: 297 RVA: 0x0000254D File Offset: 0x0000074D
		public float PlasterViewPositionOffset
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00002554 File Offset: 0x00000754
		public float CurtainViewPositionOffset
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600012B RID: 299 RVA: 0x0000255B File Offset: 0x0000075B
		public float QuestionMarkPositionOffset
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00002562 File Offset: 0x00000762
		public float TagViewOffsetY
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00002569 File Offset: 0x00000769
		public float IceViewOffsetY
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00002570 File Offset: 0x00000770
		public float GeneratorViewOffsetY
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00002577 File Offset: 0x00000777
		public float WoodboxViewOffsetY
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000130 RID: 304 RVA: 0x0000257E File Offset: 0x0000077E
		public float WoodboxKeyViewOffsetY
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00002585 File Offset: 0x00000785
		public float CarpetViewOffsetY
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000132 RID: 306 RVA: 0x0000258C File Offset: 0x0000078C
		public float RiseHeight
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00002593 File Offset: 0x00000793
		public float DailyBottleDeselectStretchInDelay
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000134 RID: 308 RVA: 0x0000259A File Offset: 0x0000079A
		public float DailyBlobMinYPositionOffset
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000135 RID: 309 RVA: 0x000025A1 File Offset: 0x000007A1
		public float DailyDeselectRiseWaterTime
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000025A8 File Offset: 0x000007A8
		public RotationByEmptyCell GetRotationByEmptyCell(int bottleHeight, int emptyCell)
		{
			return null;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x000025AB File Offset: 0x000007AB
		public float GetDistanceToBottomOfTheBottleIfBottomWaterForKey(int selfHeight)
		{
			return 0f;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x000025B2 File Offset: 0x000007B2
		public float GetBottleStretchOutOnSelectTime(int index)
		{
			return 0f;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000025B9 File Offset: 0x000007B9
		public float GetDailyQuestionMarkOffset(int index)
		{
			return 0f;
		}

		// Token: 0x04000130 RID: 304
		[SerializeField]
		private float _riseHeight;

		// Token: 0x04000131 RID: 305
		[SerializeField]
		private AnimationCurve _moveToTargetAnimationCurve;

		// Token: 0x04000132 RID: 306
		[SerializeField]
		private float _moveToTargetSpeed;

		// Token: 0x04000133 RID: 307
		[SerializeField]
		private float _moveToTargetMinDuration;

		// Token: 0x04000134 RID: 308
		[SerializeField]
		private float _moveToInitialPositionSpeed;

		// Token: 0x04000135 RID: 309
		[SerializeField]
		private float _moveToInitialPositionMinDuration;

		// Token: 0x04000136 RID: 310
		[SerializeField]
		private AnimationCurve _animationCurveBetweenStep1AndStep2;

		// Token: 0x04000137 RID: 311
		[SerializeField]
		private AnimationCurve _moveToInitialPositionAnimationCurve;

		// Token: 0x04000138 RID: 312
		[SerializeField]
		private AnimationCurve _rotateWhenToMoveInitialPositionAnimationCurve;

		// Token: 0x04000139 RID: 313
		[SerializeField]
		private float _applyResultForTargetAt;

		// Token: 0x0400013A RID: 314
		[SerializeField]
		private float _waterLineDuration;

		// Token: 0x0400013B RID: 315
		[SerializeField]
		private float _riseOffset;

		// Token: 0x0400013C RID: 316
		[SerializeField]
		private float _riseBottleDuration;

		// Token: 0x0400013D RID: 317
		[SerializeField]
		private float _extraRiseBottleDurationByWaterDropHeight;

		// Token: 0x0400013E RID: 318
		[SerializeField]
		private AnimationCurve _riseAnimationCurve;

		// Token: 0x0400013F RID: 319
		[SerializeField]
		private float _bottleSelectionAnimationDuration;

		// Token: 0x04000140 RID: 320
		[SerializeField]
		private AnimationCurve _bottleSelectionAnimationCurve;

		// Token: 0x04000141 RID: 321
		[SerializeField]
		private float _bottleSelectionAnimationHeight;

		// Token: 0x04000142 RID: 322
		[SerializeField]
		private float _bottleSelectionAnimationHeightFor3Row;

		// Token: 0x04000143 RID: 323
		[SerializeField]
		private float _bottleDeselectionAnimationDuration;

		// Token: 0x04000144 RID: 324
		[SerializeField]
		private AnimationCurve _bottleDeselectionAnimationCurve;

		// Token: 0x04000145 RID: 325
		[SerializeField]
		private List<RotationByEmptyCell> _rotationsByHeights;

		// Token: 0x04000146 RID: 326
		[SerializeField]
		private List<RotationByEmptyCell> _rotationsByHeightsFor2UnitBottle;

		// Token: 0x04000147 RID: 327
		[SerializeField]
		private List<RotationByEmptyCell> _rotationsByHeightsFor1UnitBottle;

		// Token: 0x04000148 RID: 328
		[SerializeField]
		private Vector3 _bottleStopperOffset;

		// Token: 0x04000149 RID: 329
		[SerializeField]
		private float _clayViewPositionOffset;

		// Token: 0x0400014A RID: 330
		[SerializeField]
		private float _plasterViewPositionOffset;

		// Token: 0x0400014B RID: 331
		[SerializeField]
		private float _curtainViewPositionOffset;

		// Token: 0x0400014C RID: 332
		[SerializeField]
		private float _questionMarkPositionOffset;

		// Token: 0x0400014D RID: 333
		[SerializeField]
		private float _tagViewOffsetY;

		// Token: 0x0400014E RID: 334
		[SerializeField]
		private float _iceViewOffsetY;

		// Token: 0x0400014F RID: 335
		[SerializeField]
		private float _generatorViewOffsetY;

		// Token: 0x04000150 RID: 336
		[SerializeField]
		private float _woodboxViewOffsetY;

		// Token: 0x04000151 RID: 337
		[SerializeField]
		private float _woodboxKeyViewOffsetY;

		// Token: 0x04000152 RID: 338
		[SerializeField]
		private float _carpetViewOffsetY;

		// Token: 0x04000153 RID: 339
		[SerializeField]
		private List<DistanceBySelfHeight> _distanceToBottomOfTheBottleIfBottomWaterForKey;

		// Token: 0x04000154 RID: 340
		[SerializeField]
		private float _dailyBottleDeselectStretchInDelay;

		// Token: 0x04000155 RID: 341
		[SerializeField]
		private List<float> _bottleStretchOutOnSelectTimes;

		// Token: 0x04000156 RID: 342
		[SerializeField]
		private float _dailyBlobMinYPositionOffset;

		// Token: 0x04000157 RID: 343
		[SerializeField]
		private float _dailyDeselectRiseWaterTime;

		// Token: 0x04000158 RID: 344
		[SerializeField]
		private List<float> _dailyQuestionMarkPositions;
	}
}
