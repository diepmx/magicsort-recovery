using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle
{
	// Token: 0x020003F5 RID: 1013
	[CreateAssetMenu(fileName = "BottleFillAnimationConfig", menuName = "Configs/BottleFillAnimationConfig")]
	public class BottleFillAnimationConfig : ScriptableObject
	{
		// Token: 0x17000380 RID: 896
		// (get) Token: 0x060017E7 RID: 6119 RVA: 0x0000850B File Offset: 0x0000670B
		public float MoveUpOffset
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x060017E8 RID: 6120 RVA: 0x00008512 File Offset: 0x00006712
		public float MoveUpDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x060017E9 RID: 6121 RVA: 0x00008519 File Offset: 0x00006719
		public float MoveDownDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x060017EA RID: 6122 RVA: 0x00008520 File Offset: 0x00006720
		public AnimationCurve MoveUpCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x060017EB RID: 6123 RVA: 0x00008523 File Offset: 0x00006723
		public AnimationCurve MoveDownCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x060017EC RID: 6124 RVA: 0x00008526 File Offset: 0x00006726
		public float MoveUpDelay
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x060017ED RID: 6125 RVA: 0x0000852D File Offset: 0x0000672D
		public float ParticleDelay
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x060017EE RID: 6126 RVA: 0x00028954 File Offset: 0x00026B54
		public Vector3 Shrink
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x060017EF RID: 6127 RVA: 0x0002896C File Offset: 0x00026B6C
		public Vector3 Stretch
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x060017F0 RID: 6128 RVA: 0x00008534 File Offset: 0x00006734
		public float ShrinkDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x060017F1 RID: 6129 RVA: 0x0000853B File Offset: 0x0000673B
		public float StretchDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x060017F2 RID: 6130 RVA: 0x00008542 File Offset: 0x00006742
		public AnimationCurve StretchAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x060017F3 RID: 6131 RVA: 0x00008545 File Offset: 0x00006745
		public AnimationCurve ShrinkAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x060017F4 RID: 6132 RVA: 0x00008548 File Offset: 0x00006748
		public float ReturnToNormalScaleDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x060017F5 RID: 6133 RVA: 0x0000854F File Offset: 0x0000674F
		public AnimationCurve ReturnToNormalScaleAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x060017F6 RID: 6134 RVA: 0x00008552 File Offset: 0x00006752
		public float DelayBeforeShrink
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x060017F7 RID: 6135 RVA: 0x00008559 File Offset: 0x00006759
		public float AnimationDelay
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x060017F8 RID: 6136 RVA: 0x00008560 File Offset: 0x00006760
		public float OldAnimationDelay
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x060017F9 RID: 6137 RVA: 0x00008567 File Offset: 0x00006767
		public float DailyAnimationDelay
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x04000CEC RID: 3308
		[SerializeField]
		private float _delayBeforeShrink;

		// Token: 0x04000CED RID: 3309
		[SerializeField]
		private Vector3 _shrink;

		// Token: 0x04000CEE RID: 3310
		[SerializeField]
		private Vector3 _stretch;

		// Token: 0x04000CEF RID: 3311
		[SerializeField]
		private float _shrinkDuration;

		// Token: 0x04000CF0 RID: 3312
		[SerializeField]
		private float _stretchDuration;

		// Token: 0x04000CF1 RID: 3313
		[SerializeField]
		private AnimationCurve _stretchAnimationCurve;

		// Token: 0x04000CF2 RID: 3314
		[SerializeField]
		private AnimationCurve _shrinkAnimationCurve;

		// Token: 0x04000CF3 RID: 3315
		[SerializeField]
		private float _returnToNormalScaleDuration;

		// Token: 0x04000CF4 RID: 3316
		[SerializeField]
		private AnimationCurve _returnToNormalScaleAnimationCurve;

		// Token: 0x04000CF5 RID: 3317
		[SerializeField]
		private float _animationDelay;

		// Token: 0x04000CF6 RID: 3318
		[SerializeField]
		private float _oldAnimationDelay;

		// Token: 0x04000CF7 RID: 3319
		[SerializeField]
		private float _particleDelay;

		// Token: 0x04000CF8 RID: 3320
		[SerializeField]
		private float _moveUpDelay;

		// Token: 0x04000CF9 RID: 3321
		[SerializeField]
		private AnimationCurve _moveUpCurve;

		// Token: 0x04000CFA RID: 3322
		[SerializeField]
		private AnimationCurve _moveDownCurve;

		// Token: 0x04000CFB RID: 3323
		[SerializeField]
		private float _moveUpDuration;

		// Token: 0x04000CFC RID: 3324
		[SerializeField]
		private float _moveDownDuration;

		// Token: 0x04000CFD RID: 3325
		[SerializeField]
		private float _moveUpOffset;
	}
}
