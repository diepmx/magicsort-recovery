using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle
{
	// Token: 0x020003FA RID: 1018
	[CreateAssetMenu(fileName = "BottleShuffleAnimationConfig", menuName = "Configs/BottleShuffleAnimationConfig")]
	public class BottleShuffleAnimationConfig : ScriptableObject
	{
		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x060018BD RID: 6333 RVA: 0x00028A8C File Offset: 0x00026C8C
		public Vector3 Rotation
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x060018BE RID: 6334 RVA: 0x000087FE File Offset: 0x000069FE
		public float RotationDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x060018BF RID: 6335 RVA: 0x00008805 File Offset: 0x00006A05
		public AnimationCurve RotationAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x060018C0 RID: 6336 RVA: 0x00028AA4 File Offset: 0x00026CA4
		public Vector3 DecreaseRotation
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x060018C1 RID: 6337 RVA: 0x00008808 File Offset: 0x00006A08
		public int RotateLoopCount
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x060018C2 RID: 6338 RVA: 0x00028ABC File Offset: 0x00026CBC
		public Vector3 PositionOffset
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x060018C3 RID: 6339 RVA: 0x00028AD4 File Offset: 0x00026CD4
		public Vector3 DecreasePosition
		{
			get
			{
				return default(Vector3);
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x060018C4 RID: 6340 RVA: 0x0000880B File Offset: 0x00006A0B
		public float PositionDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x060018C5 RID: 6341 RVA: 0x00008812 File Offset: 0x00006A12
		public AnimationCurve PositionAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x060018C6 RID: 6342 RVA: 0x00008815 File Offset: 0x00006A15
		public int PositionLoopCount
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x060018C7 RID: 6343 RVA: 0x00008818 File Offset: 0x00006A18
		public float ReduceDurationPerLoop
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x060018C8 RID: 6344 RVA: 0x0000881F File Offset: 0x00006A1F
		public float WaterColorRevealDelay
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x04000D23 RID: 3363
		[SerializeField]
		private Vector3 _rotation;

		// Token: 0x04000D24 RID: 3364
		[SerializeField]
		private Vector3 _decreaseRotation;

		// Token: 0x04000D25 RID: 3365
		[SerializeField]
		private float _rotationDuration;

		// Token: 0x04000D26 RID: 3366
		[SerializeField]
		private AnimationCurve _rotationAnimationCurve;

		// Token: 0x04000D27 RID: 3367
		[SerializeField]
		private int _rotateLoopCount;

		// Token: 0x04000D28 RID: 3368
		[SerializeField]
		private Vector3 _positionOffset;

		// Token: 0x04000D29 RID: 3369
		[SerializeField]
		private Vector3 _decreasePosition;

		// Token: 0x04000D2A RID: 3370
		[SerializeField]
		private float _positionDuration;

		// Token: 0x04000D2B RID: 3371
		[SerializeField]
		private AnimationCurve _positionAnimationCurve;

		// Token: 0x04000D2C RID: 3372
		[SerializeField]
		private int _positionLoopCount;

		// Token: 0x04000D2D RID: 3373
		[SerializeField]
		private float _reduceDurationPerLoop;

		// Token: 0x04000D2E RID: 3374
		[SerializeField]
		private float _waterColorRevealDelay;
	}
}
