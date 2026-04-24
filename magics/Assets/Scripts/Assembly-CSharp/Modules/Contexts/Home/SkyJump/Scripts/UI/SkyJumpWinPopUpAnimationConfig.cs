using System;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006D7 RID: 1751
	[CreateAssetMenu(fileName = "SkyJumpWinPopUpAnimationConfig", menuName = "Configs/SkyJumpWinPopUpAnimationConfig", order = 1)]
	public class SkyJumpWinPopUpAnimationConfig : ScriptableObject
	{
		// Token: 0x04001EDD RID: 7901
		[SerializeField]
		public float animationStartDelay;

		// Token: 0x04001EDE RID: 7902
		[SerializeField]
		public float initialScale;

		// Token: 0x04001EDF RID: 7903
		[SerializeField]
		public float animationDuration;

		// Token: 0x04001EE0 RID: 7904
		[SerializeField]
		public float animationIntervalDuration;

		// Token: 0x04001EE1 RID: 7905
		[SerializeField]
		public AnimationCurve animationScaleCurve;
	}
}
