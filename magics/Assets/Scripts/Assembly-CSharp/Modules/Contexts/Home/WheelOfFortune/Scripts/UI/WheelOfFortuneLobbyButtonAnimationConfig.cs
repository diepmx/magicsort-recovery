using System;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004B0 RID: 1200
	[CreateAssetMenu(fileName = "WheelOfFortuneLobbyButtonAnimationConfig", menuName = "Configs/WheelOfFortuneLobbyButtonAnimationConfig", order = 1)]
	public class WheelOfFortuneLobbyButtonAnimationConfig : ScriptableObject
	{
		// Token: 0x0400122D RID: 4653
		[SerializeField]
		public float _progressAnimationDelay;

		// Token: 0x0400122E RID: 4654
		[SerializeField]
		public float _progressAnimationDuration;

		// Token: 0x0400122F RID: 4655
		[SerializeField]
		public float _spinAlertAnimationDelay;

		// Token: 0x04001230 RID: 4656
		[SerializeField]
		public float _progressViewFadeOutAnimationDuration;

		// Token: 0x04001231 RID: 4657
		[SerializeField]
		public float _spinAlertFadeInAnimationDuration;
	}
}
