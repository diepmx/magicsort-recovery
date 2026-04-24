using System;
using UnityEngine;

namespace Modules.Contexts.Application.Reward.Scripts
{
	// Token: 0x02000B8E RID: 2958
	[CreateAssetMenu(fileName = "RewardPopupAnimationConfig", menuName = "Configs/RewardPopupAnimationConfig", order = 1)]
	public class RewardPopupAnimationConfig : ScriptableObject
	{
		// Token: 0x04003AF4 RID: 15092
		[SerializeField]
		public float rewardMoveDuration;

		// Token: 0x04003AF5 RID: 15093
		[SerializeField]
		public Vector3 rewardScaleAmount;

		// Token: 0x04003AF6 RID: 15094
		[SerializeField]
		public Vector3 initialRewardScale;

		// Token: 0x04003AF7 RID: 15095
		[SerializeField]
		public float tapToClaimScaleDuration;

		// Token: 0x04003AF8 RID: 15096
		[SerializeField]
		public float hideDelayDuration;

		// Token: 0x04003AF9 RID: 15097
		[SerializeField]
		public AnimationCurve collectableMoveAnimationCurve;

		// Token: 0x04003AFA RID: 15098
		[SerializeField]
		public float scaleDelay;

		// Token: 0x04003AFB RID: 15099
		[SerializeField]
		public float backgroundFadeInDuration;

		// Token: 0x04003AFC RID: 15100
		[SerializeField]
		public float backgroundFadeInDelay;
	}
}
