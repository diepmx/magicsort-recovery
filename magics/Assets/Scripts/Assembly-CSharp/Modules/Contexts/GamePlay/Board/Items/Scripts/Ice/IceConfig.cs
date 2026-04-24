using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Ice
{
	// Token: 0x0200045C RID: 1116
	[CreateAssetMenu(fileName = "IceConfig", menuName = "Configs/IceConfig")]
	public class IceConfig : ScriptableObject
	{
		// Token: 0x04000FD8 RID: 4056
		[SerializeField]
		public Vector3 LeftMaskOffset;

		// Token: 0x04000FD9 RID: 4057
		[SerializeField]
		public Vector3 RightMaskOffset;

		// Token: 0x04000FDA RID: 4058
		[SerializeField]
		public Vector3 InnerLeftMaskOffset;

		// Token: 0x04000FDB RID: 4059
		[SerializeField]
		public Vector3 InnerRightMaskOffset;

		// Token: 0x04000FDC RID: 4060
		[SerializeField]
		public float IceBreakAnimationStartTime;

		// Token: 0x04000FDD RID: 4061
		[SerializeField]
		public float IceBreakAnimationEndTime;

		// Token: 0x04000FDE RID: 4062
		[SerializeField]
		public float RemoveBlockerTime;

		// Token: 0x04000FDF RID: 4063
		[SerializeField]
		public float MaskScaleIncrement;

		// Token: 0x04000FE0 RID: 4064
		[SerializeField]
		public float IceBreakConsecutiveDelay;

		// Token: 0x04000FE1 RID: 4065
		[SerializeField]
		public float InnerStartScale;

		// Token: 0x04000FE2 RID: 4066
		[SerializeField]
		public float InnerMaskScaleIncrement;
	}
}
