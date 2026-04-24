using System;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200055D RID: 1373
	[CreateAssetMenu(fileName = "TeamChatTextMessageViewAnimationConfig", menuName = "Configs/TeamChatTextMessageViewAnimationConfig", order = 1)]
	public class TeamChatTextMessageViewAnimationConfig : ScriptableObject
	{
		// Token: 0x04001634 RID: 5684
		public float Delay;

		// Token: 0x04001635 RID: 5685
		public Vector3 From;

		// Token: 0x04001636 RID: 5686
		public AnimationCurve Curve;

		// Token: 0x04001637 RID: 5687
		public float Duration;
	}
}
