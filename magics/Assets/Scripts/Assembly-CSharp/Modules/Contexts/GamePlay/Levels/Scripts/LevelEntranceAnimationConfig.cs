using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Levels.Scripts
{
	// Token: 0x0200038F RID: 911
	[CreateAssetMenu(fileName = "LevelEntranceAnimationConfig", menuName = "Configs/LevelEntranceAnimationConfig")]
	public class LevelEntranceAnimationConfig : ScriptableObject
	{
		// Token: 0x17000298 RID: 664
		// (get) Token: 0x060013A9 RID: 5033 RVA: 0x00006F23 File Offset: 0x00005123
		public float MoveDuration
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x060013AA RID: 5034 RVA: 0x00006F2A File Offset: 0x0000512A
		public float MoveDelay
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x060013AB RID: 5035 RVA: 0x00006F31 File Offset: 0x00005131
		public float BoardMoveDelay
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x060013AC RID: 5036 RVA: 0x00006F38 File Offset: 0x00005138
		public AnimationCurve MoveAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x060013AD RID: 5037 RVA: 0x00006F3B File Offset: 0x0000513B
		public AnimationCurve ShelfAnimationCurve
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x060013AE RID: 5038 RVA: 0x00006F3E File Offset: 0x0000513E
		public float WaterShakeDelay
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x04000A65 RID: 2661
		[SerializeField]
		private float _moveDuration;

		// Token: 0x04000A66 RID: 2662
		[SerializeField]
		private float _moveDelay;

		// Token: 0x04000A67 RID: 2663
		[SerializeField]
		private float _boardMoveDelay;

		// Token: 0x04000A68 RID: 2664
		[SerializeField]
		private AnimationCurve _moveAnimationCurve;

		// Token: 0x04000A69 RID: 2665
		[SerializeField]
		private AnimationCurve _shelfAnimationCurve;

		// Token: 0x04000A6A RID: 2666
		[SerializeField]
		private float _waterShakeDelay;
	}
}
